using SpotifyEditor.ViewModel;
using SpotifyEditor.ViewModel.UserGuide;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace SpotifyEditor.View.UserGuide
{
    public partial class UserGuideView : Window
    {
        public UserGuideView()
        {
            InitializeComponent();
            Owner = Application.Current.MainWindow;
        }

        private void TreeView_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
        {
            if (DataContext is UserGuideViewModel vm && e.NewValue is NavigationItem selectedItem)
            {
       
                vm.SelectItem(selectedItem);

                
                PageScrollViewer.ScrollToTop();
            }
        }


        
        private void OnTreeViewItemMouseUp(object sender, MouseButtonEventArgs e)
        {

            var clickedItem = sender as TreeViewItem;
            if (clickedItem == null) return;

            if (e.OriginalSource is System.Windows.Controls.Primitives.ToggleButton ||
               (e.OriginalSource is FrameworkElement fe && fe.TemplatedParent is System.Windows.Controls.Primitives.ToggleButton))
                return;

            if (clickedItem.HasItems && !clickedItem.IsExpanded)
            {
                clickedItem.IsExpanded = true;
            }

            clickedItem.IsSelected = true;
            e.Handled = true;
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}