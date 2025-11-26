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
using SpotifyEditor.ViewModel.Preview;

namespace SpotifyEditor.View.Nodes.Common
{
    /// <summary>
    /// Interaction logic for CloseButtonView.xaml
    /// </summary>
    public partial class PreviewButtonView : UserControl
    {
        public PreviewButtonView()
        {
            InitializeComponent();
            this.DataContext = new PreviewViewModel();
        }

        public static readonly DependencyProperty ButtonContentProperty =
            DependencyProperty.Register("ButtonContent", typeof(object), typeof(PreviewButtonView), new PropertyMetadata("🔍"));

        public object ButtonContent
        {
            get { return GetValue(ButtonContentProperty); }
            set { SetValue(ButtonContentProperty, value); }
        }
        public static readonly DependencyProperty ButtonFontSizeProperty =
            DependencyProperty.Register("ButtonFontSize", typeof(double), typeof(PreviewButtonView), new PropertyMetadata(16.0));

        public double ButtonFontSize
        {
            get { return (double)GetValue(ButtonFontSizeProperty); }
            set { SetValue(ButtonFontSizeProperty, value); }
        }

    }
}
