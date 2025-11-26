using SpotifyEditor.Model.Settings;
using SpotifyEditor.View.UserGuide;
using SpotifyEditor.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace SpotifyEditor.View.Settings
{

    public partial class SettingsView : Window
    {
        public SettingsView()
        {
            InitializeComponent();

            this.DataContext = SettingsModel.Instance;
        }


        private void Grid_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
            {
                this.DragMove();
            }
        }

        private void HelpButton_Click(object sender, RoutedEventArgs e)
        {
            var guide = new UserGuideView();
            guide.ShowDialog();
        }
    }
}
