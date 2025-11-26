using SpotifyEditor.Api.Services;
using SpotifyEditor.Helpers;
using SpotifyEditor.Model.Nodes.Common;
using SpotifyEditor.Model.Nodes.GeneratorNodes.BatchGeneratorNodes;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SpotifyEditor.Model.Nodes.GeneratorNodes
{
    public class AlbumBatchGeneratorNodeModel : BaseNodeModel,IBatchNodes
    {

        public GenericListModel AlbumList { get; set; } = new GenericListModel
        {
            ItemType = "Album"
        };
        public GenericListModel ItemList => AlbumList;
      

        public AlbumBatchGeneratorNodeModel()
        {
            Name = "Get Album Batch Node";
            InputCount = 0;
            OutputCount = 1;
        }

        public override async Task<DataExecutionContext> ProcessCore(DataExecutionContext data)
        {

            

            var apiService = new AlbumService(SpotifyApiClient._apiClient);

            var ids = UrlParser.GetIdsFromBatch(this.AlbumList);
           
         
            var objects = await apiService.GetAlbums(ids);
            List<object> list = new List<object> { objects };
            var dataContext = new DataExecutionContext
            {
                Data = list,
                Metadata = new Dictionary<string, object>
                {
                    { "Type", objects.ToString() }
                },
                MultiplicityState = DataExecutionContext.DataMultiplicity.Multiple
            };

            return dataContext;

        }
    }
}
