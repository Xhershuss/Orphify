using SpotifyEditor.Api.Models;
using SpotifyEditor.Helpers;
using SpotifyEditor.Model.Settings;
using SpotifyEditor.Properties;
using SpotifyEditor.View;
using SpotifyEditor.View.Settings;
using SpotifyEditor.View.UserGuide;
using SpotifyEditor.ViewModel.Nodes;
using System;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;



namespace SpotifyEditor
{

    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new BaseNodeViewModel(BoardControl.BoardForeground);

            if (SettingsModel.AppMode == ApplicationMode.UninitializedMode) { 
                this.ContentRendered += MainWindow_ContentRendered;
            }


        }
            
        private async void MainWindow_ContentRendered(object? sender, EventArgs e)
        {

            this.ContentRendered -= MainWindow_ContentRendered;

            await Task.Yield();


            var dlg = new SettingsView
            {
                Owner = this,
                ShowActivated = true
            };

            dlg.Closed += SettingsView_CloseMainWindow;

            dlg.ShowDialog();



        }

        public static void ExistWithButton(SettingsView w)
        {
            w.Closed -= ((MainWindow)Application.Current.MainWindow).SettingsView_CloseMainWindow;
            SettingsModel.ExistedByButton = false;
        }

        public void SettingsView_CloseMainWindow(object sender, EventArgs e)
        {
            if (!SettingsModel.ExistedByButton)
            {
                this.Close(); 
            }
        }

        public Board GetMainBoard()
        {
            return this.BoardControl;
        }

        private void Minimize_Click(object sender, RoutedEventArgs e)
        {
            WindowState = WindowState.Minimized;
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void Settings_Click(object sender, RoutedEventArgs e)
        {
            new SettingsView() { 
                Owner = this,
                ShowInTaskbar = false
            }.ShowDialog();
        }

        private void UserGuide_Click(object sender, RoutedEventArgs e)
        {
            new UserGuideView().ShowDialog();
        }
    }
}