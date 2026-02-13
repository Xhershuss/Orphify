using SpotifyEditor.Api.Models.Common;
using SpotifyEditor.Helpers;
using SpotifyEditor.Model;
using SpotifyEditor.Model.Nodes;
using SpotifyEditor.View.Nodes;
using SpotifyEditor.ViewModel.Nodes;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;

using System.IO;
using System.Linq;
using System.Net;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Xml.Linq;

namespace SpotifyEditor.ViewModel.Preview
{
    public class PreviewViewModel : BindableBase
    {
        public BaseNodeModel _nodeModel { get; set; }

        public RelayCommand<object> OpenPreviewList { get; set; }

        public ObservableCollection<SongItem> Songs { get; set; } = new ObservableCollection<SongItem>();

        private bool isLoading;

        public bool IsLoading
        {
            get { return isLoading; }
            set { isLoading = value; OnPropertyChange(); }
        }

        private ImageSource trackPreviewImage;

        public ImageSource TrackPreviewImage
        {
            get { return trackPreviewImage; }
            set { trackPreviewImage = value; OnPropertyChange(); }
        }

        private Brush trackAverageColorBrush;

        public Brush TrackAverageColorBrush
        {
            get { return trackAverageColorBrush; }
            set { trackAverageColorBrush = value; OnPropertyChange(); }
        }

        private string trackPreviewTotalTime;

        public string TrackPreviewTotalTime
        {
            get { return trackPreviewTotalTime; }
            set { trackPreviewTotalTime = value; OnPropertyChange(); }
        }

        private string trackPreviewName;

        public string TrackPreviewName
        {
            get { return trackPreviewName; }
            set { trackPreviewName = value; OnPropertyChange(); }
        }



        public PreviewViewModel()
        {


            OpenPreviewList = new RelayCommand<object>(async nodeModel =>
            {
                this.IsLoading = true;

                if (nodeModel is BaseNodeModel nm)
                {
                    _nodeModel = nm;
                }

                var wnd = new View.Preview.TrackPreviewListView();
                wnd.DataContext = this;
                wnd.ShowDialog();

            });
        }


        public ObservableCollection<SongItem> PrepareTracks()
        {

            var result = new ObservableCollection<SongItem>();

            if (_nodeModel?.CachedContext == null)
            {
                return result;

            }



            var tracks = DataExecutionContext.DataContextToTrackList(_nodeModel.CachedContext);

            for (int i = 0; i < tracks.Count; i++)
            {
                result.Add(new SongItem
                {
                    Number = i + 1,
                    Title = tracks[i].Name,
                    Artist = string.Join(" ", tracks[i].Artists.Select(a => a.Name)),
                    Thumbnail = tracks[i].Album.Images.First().Url.ToString(),
                    Duration = TimeSpan.FromMilliseconds(tracks[i].DurationMs).ToString(@"m\:ss")
                });
            }

            return result;
        }


        public async Task PreviewExecution()
        {
            var _nodeService = NodeService.Instance;
            _nodeService.DetermineStartAndEndNodes();
            await _nodeService.ExecutePreview(_nodeService._startNodes);
            BaseNodeModel.IsPreviewExecuting = false;


            Songs.Clear();
            foreach (var track in PrepareTracks())
            {
                Songs.Add(track);
            }
            OnPropertyChange(nameof(Songs));

            TrackPreviewName = _nodeModel?.Name;




            TrackPreviewTotalTime = CalculateTotalDuration();

            var mosaic = CreateMosaic(Songs.Take(4).Select(s => s.Thumbnail).ToList());

            TrackPreviewImage = mosaic;

            TrackAverageColorBrush = GetAvgGradientBursh(mosaic);

            IsLoading = false;
        }



        public BitmapSource CreateMosaic(List<string> imagePaths)
        {
            int width = 160;
            int height = 160;
            int halfW = width / 2;
            int halfH = height / 2;

            DrawingVisual drawingVisual = new DrawingVisual();

            using (DrawingContext context = drawingVisual.RenderOpen())
            {
                context.DrawRectangle(Brushes.Black, null, new Rect(0, 0, width, height));

                if (imagePaths.Count > 0) DrawImageTile(context, imagePaths[0], 0, 0, halfW, halfH);
                if (imagePaths.Count > 1) DrawImageTile(context, imagePaths[1], halfW, 0, halfW, halfH);
                if (imagePaths.Count > 2) DrawImageTile(context, imagePaths[2], 0, halfH, halfW, halfH);
                if (imagePaths.Count > 3) DrawImageTile(context, imagePaths[3], halfW, halfH, halfW, halfH);
            }

            RenderTargetBitmap rtb = new RenderTargetBitmap(width, height, 96, 96, PixelFormats.Pbgra32);
            rtb.Render(drawingVisual);

            rtb.Freeze();

            return rtb;
        }

        private void DrawImageTile(DrawingContext context, string path, double x, double y, double w, double h)
        {
            try
            {
                BitmapImage bitmap = new BitmapImage();

                using (var client = new WebClient())
                {
                    byte[] imageBytes = client.DownloadData(path);

                    using (var stream = new MemoryStream(imageBytes))
                    {
                        bitmap.BeginInit();
                        bitmap.StreamSource = stream;
                        bitmap.CacheOption = BitmapCacheOption.OnLoad;
                        bitmap.EndInit();
                        bitmap.Freeze();
                    }
                }


                context.DrawImage(bitmap, new Rect(x, y, w, h));
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Failed To Create TrackPreviewImage: " + ex.Message);
            }
        }

        public Color GetAverageColor(BitmapSource bitmapSource)
        {
            if (bitmapSource == null) return Colors.Black;

            int width = bitmapSource.PixelWidth;
            int height = bitmapSource.PixelHeight;


            int bytesPerPixel = 4;


            int stride = width * bytesPerPixel;

            byte[] pixelData = new byte[height * stride];


            bitmapSource.CopyPixels(pixelData, stride, 0);

            long sumR = 0;
            long sumG = 0;
            long sumB = 0;
            long totalPixels = (long)width * height;


            for (int i = 0; i < pixelData.Length; i += bytesPerPixel)
            {

                sumB += pixelData[i];
                sumG += pixelData[i + 1];
                sumR += pixelData[i + 2];
            }

            byte avgR = (byte)(sumR / totalPixels);
            byte avgG = (byte)(sumG / totalPixels);
            byte avgB = (byte)(sumB / totalPixels);

            return Color.FromArgb(255, avgR, avgG, avgB);
        }

        public Brush GetAvgGradientBursh(BitmapSource bitmapSource)
        {
            Color averageColor = GetAverageColor(bitmapSource);
            var gradientBrush = new LinearGradientBrush();
            gradientBrush.StartPoint = new Point(0, 0);
            gradientBrush.EndPoint = new Point(0, 1);
            gradientBrush.GradientStops.Add(new GradientStop(averageColor, 0.0));
            gradientBrush.GradientStops.Add(new GradientStop(Color.FromArgb(255, 18, 18, 18), 0.9));
            return gradientBrush;
        }

        public string CalculateTotalDuration()
        {
            long totalSeconds = 0; 

            foreach (var song in Songs)
            {
                if (string.IsNullOrEmpty(song.Duration)) continue;

                var parts = song.Duration.Split(':');
                int length = parts.Length;

                int s = 0, m = 0, h = 0;
                if (length >= 1)
                    int.TryParse(parts[length - 1], out s);

           
                if (length >= 2)
                    int.TryParse(parts[length - 2], out m);

                if (length >= 3)
                    int.TryParse(parts[length - 3], out h);

                totalSeconds += s + (m * 60) + (h * 3600);
            }

            var timeSpan = TimeSpan.FromSeconds(totalSeconds);

            if (timeSpan.TotalHours >= 1) 
            {
                return timeSpan.ToString(@"h\h\ mm\m");
            }
            else
            {
                return timeSpan.ToString(@"m\m");
            }
        }

    }
    public class SongItem
    {
        public int Number { get; set; }
        public string Title { get; set; }
        public string Artist { get; set; }
        public string Duration { get; set; }
        public string Thumbnail { get; set; }
    }
}
