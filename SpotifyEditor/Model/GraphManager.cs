using SpotifyEditor.Api.Models.Responses;
using SpotifyEditor.Model.Nodes;
using SpotifyEditor.ViewModel.Nodes;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace SpotifyEditor.Model
{
    public static class GraphManager
    {
        public static int GraphVersion { get; set; } = 0;

        public static void AllNodes_OnCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            GraphVersion += 1;

            switch (e.Action)
            {
                case NotifyCollectionChangedAction.Add:

                    foreach (BaseNodeModel item in e.NewItems)
                    {
                        item.NodeModified += AllNodes_OnNodeChange;
                    }
                    break;

                case NotifyCollectionChangedAction.Remove:
              
                    foreach (BaseNodeModel item in e.OldItems)
                    {
                        item.NodeModified -= AllNodes_OnNodeChange;
                    }
                    break;
            }

            }

        public static void AllNodes_OnNodeChange(BaseNodeModel nodeModel, string propertyName)
        {
            
            ResetAllCacheDatas();
        }



        public static void ResetAllCacheDatas()
        {
            foreach (var node in NodeService.Instance.AllNodes) {
                node.CachedContext = null;
                node.CacheVersion = -1;
                node.IsExecuted = false;

                foreach (var port in node.InputPorts)
                {
                    port.InputPortData = null;
                }
                foreach (var port in node.OutputPorts)
                {
                    port.OutputPortData = null;
                }


            }
        }
    }
}
