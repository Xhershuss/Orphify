using SpotifyEditor.Api.Auth;
using SpotifyEditor.Helpers;
using SpotifyEditor.Model.Nodes;
using SpotifyEditor.Model.Settings;
using SpotifyEditor.View.Settings;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Windows;
using System.IO;
using System.Text.Json;
using System.Diagnostics.CodeAnalysis;
using SpotifyEditor.Api.Models.Common;


namespace SpotifyEditor
{
 
    public partial class App : Application
    {
        

        protected override async void OnStartup(StartupEventArgs e)
        {

            AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;
            DispatcherUnhandledException += App_DispatcherUnhandledException;
            base.OnStartup(e);


            SetApplicationMode();

            await GetSpotifyClient();

          

        }

        private void App_DispatcherUnhandledException(object sender, System.Windows.Threading.DispatcherUnhandledExceptionEventArgs e)
        {
            MessageBox.Show($"Beklenmeyen bir hata oluştu: {e.Exception.Message}");
            e.Handled = true; 
        }

        private void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            MessageBox.Show($"Unhandled exception: {(e.ExceptionObject as Exception)?.Message}");
        }

        private void SetApplicationMode()
        {
            bool isHost = CheckHostMode();
            bool isGuest = CheckGuestMode();

            if (isHost && isGuest)
                SettingsModel.AppMode = ApplicationMode.ConfiguredGuestMode;
            else if (isHost && !isGuest)
                SettingsModel.AppMode = ApplicationMode.HostMode;
            else if (!isHost && isGuest)
                SettingsModel.AppMode = ApplicationMode.GuestMode;
            else
                SettingsModel.AppMode = ApplicationMode.UninitializedMode;

        }


        private bool CheckGuestMode()
        {
            string projectDir = AppDomain.CurrentDomain.BaseDirectory;
            string filePath = Path.Combine(projectDir, "encrypted_credentials.json");

            if (File.Exists(filePath))
            {
                return true;
            }
            return false;
           
        }


        private bool CheckHostMode()
        {

            string? encryptedClientId = global::SpotifyEditor.Properties.Settings.Default.ClientId;
            string? encryptedClientSecret = global::SpotifyEditor.Properties.Settings.Default.ClientSecret;


            if (!string.IsNullOrEmpty(encryptedClientId) && !string.IsNullOrEmpty(encryptedClientSecret))
            {
                return true;
            }
            return false;
        } 


     

        private async Task GetCredsFromFile(Window owner)
        {
            string projectDir = AppDomain.CurrentDomain.BaseDirectory;
            string filePath = Path.Combine(projectDir, "encrypted_credentials.json");

            if (File.Exists(filePath)) {

                var verifyView =  new SettingsVerifyTransferBoxView() { Owner = owner};

                bool? result = verifyView.ShowDialog();

                if (result == true) {
                    var vm = (SettingsModel)verifyView.DataContext;
                    string password = vm.ImportPassword;

                    string encryptedJson = File.ReadAllText(filePath);
                    var encrypt_creds = JsonSerializer.Deserialize<TransferCrypt.EncryptedData>(encryptedJson);

                    var decrypted_creds = TransferCrypt.TransferDecryption(encrypt_creds, password);

                    var model =  SettingsModel.Instance;
                    await model.AddToLocalFromFile(decrypted_creds);

                }


            }
        }

        private async Task GetCredsFromConfig()
        {
            string? encryptedClientId = global::SpotifyEditor.Properties.Settings.Default.ClientId;
            string? encryptedClientSecret = global::SpotifyEditor.Properties.Settings.Default.ClientSecret;

            if (!string.IsNullOrEmpty(encryptedClientId) && !string.IsNullOrEmpty(encryptedClientSecret))
            {
                string clientId = LocalCrypt.LocalDecryption(encryptedClientId);
                string clientSecret = LocalCrypt.LocalDecryption(encryptedClientSecret);


                var SpotifyApiClient = SpotifyAuthApi.GetInstance;
                BaseNodeModel.SpotifyApiClient = SpotifyApiClient;

                await SpotifyApiClient.GetSpotifyClient(clientId, clientSecret);

                SettingsModel.IsSpotifyCredentialsValid = true;
            }
            else
            {
                SettingsModel.IsSpotifyCredentialsValid = false;
            }
        }


  

        private async Task GetSpotifyClient()
        {
            var main = new MainWindow();
            this.MainWindow = main;

            switch (SettingsModel.AppMode) { 
            
                case ApplicationMode.HostMode:
                case ApplicationMode.ConfiguredGuestMode:

                        await GetCredsFromConfig();
                        main.Show();
                    break;

                case ApplicationMode.GuestMode:
               
                        main.Show();
                        await GetCredsFromFile(main);
                    break;

                case ApplicationMode.UninitializedMode:
                        main.Show();
                    break;
            }
        }

   

    }

}
