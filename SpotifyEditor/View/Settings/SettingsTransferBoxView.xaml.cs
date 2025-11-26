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
using SpotifyEditor.Model.Settings;
using SpotifyEditor.ViewModel;


namespace SpotifyEditor.View.Settings
{
    
    public partial class SettingsTransferBoxView : Window
    {
        public SettingsTransferBoxView( SettingsView view)
        {
            InitializeComponent();
            this.Owner = view;
            this.DataContext = SettingsModel.Instance;
        }


        private void Grid_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
            {
                this.DragMove();
            }
        }

    }
}
