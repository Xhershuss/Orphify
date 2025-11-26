using SpotifyEditor.Api.Services;
using SpotifyEditor.Helpers;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SpotifyEditor.Model.Nodes.GeneratorNodes
{
    public class UsersPlaylistsGeneratorNodeModel : BaseNodeModel
    {

        public UsersPlaylistsGeneratorNodeModel()
        {
            Name = "Get Users Playlists Node";
            InputCount = 0;
            OutputCount = 1;
        }

        public override async Task<DataExecutionContext> ProcessCore(DataExecutionContext data)
        {


            var apiService = new PlaylistService(SpotifyApiClient._apiClient);

            var id = UrlParser.GetIdFromUrl(this.UserInputText);
            var objects = await apiService.GetUsersPlaylists(id);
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
