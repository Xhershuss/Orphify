using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using SpotifyEditor.Model.Nodes;
using SpotifyEditor.ViewModel.Preview;

namespace SpotifyEditor.View.Preview
{
    /// <summary>
    /// Interaction logic for PreviewListView.xaml
    /// </summary>
    public partial class TrackPreviewListView : Window
    {
        public TrackPreviewListView()
        {
            InitializeComponent();
            Owner = Application.Current.MainWindow;

            for (int i = 0; i < 10; i++)
            {
                SkeletonItemsListView.Items.Add(new object());
            }

            this.Loaded += Window_Loaded;
        }

        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {

            if (TryFindResource("ShimmerBrush") is LinearGradientBrush globalBrush)
            {
           
                var localBrush = globalBrush.Clone();

                var tt = new TranslateTransform();
                localBrush.Transform = tt;

                var anim = new DoubleAnimation
                {
                    From = -300,
                    To = 600,
                    Duration = TimeSpan.FromSeconds(1.5),
                    RepeatBehavior = RepeatBehavior.Forever
                };

                tt.BeginAnimation(TranslateTransform.XProperty, anim);
                this.Resources["ShimmerBrush"] = localBrush;
            }

            if (this.DataContext is PreviewViewModel vm)
            {

                await vm.PreviewExecution();
            }

            

        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }



    }
}
