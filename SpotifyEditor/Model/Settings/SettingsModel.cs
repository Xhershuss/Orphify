using SpotifyEditor.Api.Auth;
using SpotifyEditor.Api.Models;
using SpotifyEditor.Api.Models.Common;
using SpotifyEditor.Api.Services;
using SpotifyEditor.Helpers;
using SpotifyEditor.Model.Nodes;
using SpotifyEditor.View.Settings;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;




namespace SpotifyEditor.Model.Settings
{
    public class SettingsModel : BindableBase
    {

        private static SettingsModel _instance;
        public static SettingsModel Instance => _instance ??= new SettingsModel();


        public static bool LocalHasKeys { get; private set; } 
        public static bool IsSpotifyCredentialsValid { get; set; }

        public static ApplicationMode AppMode { get; set; }

        public static bool ExistedByButton { get; set; }

        private string clientId;

		public string ClientId
        {
			get { return clientId; }
			set { clientId = value; OnPropertyChange(); }
		}


		private string clientSecret;

		public string ClientSecret
		{
			get { return clientSecret; }
			set { clientSecret = value; OnPropertyChange(); }
		}


		private bool exportButtonActiveState;

		public bool ExportButtonActiveState
		{
			get { return (AppMode == ApplicationMode.HostMode) ; }
			set { exportButtonActiveState = value; OnPropertyChange(); }
		}




		private bool activeState; // For password boxs

		public bool ActiveState
        {
			get { return activeState; }
			set { activeState = value; OnPropertyChange(); }
        }

		private string exportPassword;

		public string ExportPassword
		{
			get { return exportPassword; }
			set { exportPassword = value; OnPropertyChange(); }
		}

		private string importPassword;

		public string ImportPassword
		{
			get { return importPassword; }
			set { importPassword = value; OnPropertyChange(); }
		}


        
        public RelayCommand<SettingsView> AddToLocalFromSettings { get; set; }


        public RelayCommand<SettingsView> Export { get; set; }

		public RelayCommand<SettingsTransferBoxView> ClosePage {  get; set; }

		public RelayCommand<SettingsTransferBoxView> CreateTransfer { get; set; }

        private SettingsModel() {

			ActiveState = LoadFromLocal();

			AddToLocalFromSettings = new RelayCommand<SettingsView>(async w =>
            {
   
                if (AppMode == ApplicationMode.UninitializedMode)
                {
                    await ValidateCredentials(ClientId, ClientSecret);
                    var encryptedClientId = LocalCrypt.LocalEncription(ClientId);
                    var encryptedClientSecret = LocalCrypt.LocalEncription(ClientSecret);

                    Properties.Settings.Default.ClientId = encryptedClientId;
                    Properties.Settings.Default.ClientSecret = encryptedClientSecret;
                    Properties.Settings.Default.Save();
                    ActiveState = false;

					AppMode = ApplicationMode.HostMode;
                }


                ExistedByButton = true;
                if (ExistedByButton)
                {
                    MainWindow.ExistWithButton(w);
                }

                if (w is Window window)
                    window.Close();


            });

		


			Export = new RelayCommand<SettingsView>(w => { 
				new SettingsTransferBoxView(w).ShowDialog();

			});


			ClosePage = new RelayCommand<SettingsTransferBoxView>(b => { 
				b.Close();
			});

			CreateTransfer = new RelayCommand<SettingsTransferBoxView>(w => {

                var creds = new { ClientId = ClientId, ClientSecret = ClientSecret};
                string plainJson = JsonSerializer.Serialize(creds);	

				var encCreds = TransferCrypt.TransferEncryption(plainJson,ExportPassword);
				string encJson = JsonSerializer.Serialize(encCreds);

                string projectDir = AppDomain.CurrentDomain.BaseDirectory;
                string filePath = Path.Combine(projectDir, "encrypted_credentials.json");
                File.WriteAllText(filePath, encJson);

				AppMode = ApplicationMode.ConfiguredGuestMode;
				ExportButtonActiveState = false;

				if (File.Exists(filePath))
				{
					w.Close();
				}
				else
				{
					throw new Exception("Failed to create the encrypted credentials file.");
				}

            });

		}

		



        public async Task AddToLocalFromFile(Dictionary<string, string> map)
		{
			ClientId = map["ClientId"];
			ClientSecret = map["ClientSecret"];

            await ValidateCredentials(clientId, clientSecret);
            var encryptedClientId = LocalCrypt.LocalEncription(ClientId);
            var encryptedClientSecret = LocalCrypt.LocalEncription(ClientSecret);

            Properties.Settings.Default.ClientId = encryptedClientId;
            Properties.Settings.Default.ClientSecret = encryptedClientSecret;
            Properties.Settings.Default.Save();

			AppMode = ApplicationMode.ConfiguredGuestMode;

            ActiveState = LoadFromLocal();
        }

		
        public bool LoadFromLocal()
        {
            var encryptedClientId = Properties.Settings.Default.ClientId;
            var encryptedClientSecret = Properties.Settings.Default.ClientSecret;

            if (!string.IsNullOrEmpty(encryptedClientId))
                ClientId = LocalCrypt.LocalDecryption(encryptedClientId);

            if (!string.IsNullOrEmpty(encryptedClientSecret))
                ClientSecret = LocalCrypt.LocalDecryption(encryptedClientSecret);

			if(!string.IsNullOrEmpty(ClientId) && !string.IsNullOrEmpty(ClientSecret))
			{
				LocalHasKeys = true;
				return false;
			}
			LocalHasKeys = false;
			return true;
        }

		public async Task<bool> ValidateCredentials(string id,string secret)
		{

			var clientId = id;
			var clientSecret = secret;

            var SpotifyApiClient = SpotifyAuthApi.GetInstance;
			BaseNodeModel.SpotifyApiClient = SpotifyApiClient;

            await SpotifyApiClient.GetSpotifyClient(clientId, clientSecret);
			return true;
		}



    }


    public enum ApplicationMode
    {
        HostMode,
        GuestMode,
        ConfiguredGuestMode, 
        UninitializedMode
    }

}
