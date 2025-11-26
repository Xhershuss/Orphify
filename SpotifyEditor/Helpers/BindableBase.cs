using SpotifyEditor.Model.Nodes;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;


namespace SpotifyEditor.Helpers
{
    public class BindableBase : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChange([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
         
        }

        public event Action<BaseNodeModel, string> NodeModified;
                                    
        protected void OnNodeModified(BaseNodeModel node, [CallerMemberName] string name = null)
        {

            NodeModified?.Invoke(node, name);
        }
    }
}
