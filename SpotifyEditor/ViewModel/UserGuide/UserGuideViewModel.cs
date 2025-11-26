using SpotifyEditor.Api.Models;
using SpotifyEditor.Api.Models.Responses;
using SpotifyEditor.Model.Settings;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Documents;
using static System.Net.Mime.MediaTypeNames;

namespace SpotifyEditor.ViewModel.UserGuide
{
 
    public abstract class ContentBlock { }

    public class TextBlockItem : ContentBlock
    {
        public string Text { get; set; }
        public bool IsBold { get; set; } = false;
        public bool IsItalic { get; set; } = false;
        public double FontSize { get; set; } = 16;
        public string Color { get; set; } = "#B3B3B3";
    }


    public class ImageBlockItem : ContentBlock
    {
        public string ImagePath { get; set; }
        public string Caption { get; set; }
        public double ImageWidth { get; set; } = double.NaN;
    }
    public class InlineTextGroup : ContentBlock
    {
        public ObservableCollection<TextBlockItem> Inlines { get; set; }

        public InlineTextGroup()
        {
            Inlines = new ObservableCollection<TextBlockItem>();
        }
    }

 
    public class HelpPageViewModel
    {
        public string Title { get; set; }
        public ObservableCollection<ContentBlock> Blocks { get; set; }

        public HelpPageViewModel()
        {
            Blocks = new ObservableCollection<ContentBlock>();
        }
    }


    public class NavigationItem : INotifyPropertyChanged
    {

       

        public string Title { get; set; }
        public object Content { get; set; }
        public ObservableCollection<NavigationItem> Children { get; set; }

        private bool _isExpanded;
        public bool IsExpanded
        {
            get => _isExpanded;
            set { _isExpanded = value; OnPropertyChanged(); }
        }

        private bool _isSelected;
        public bool IsSelected
        {
            get => _isSelected;
            set { _isSelected = value; OnPropertyChanged(); }
        }

        public NavigationItem()
        {
            Children = new ObservableCollection<NavigationItem>();
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

    public class UserGuideViewModel : INotifyPropertyChanged
    {
        private string textUserMode;
        public ApplicationMode UserMode
        {
            get => _userMode;
            set
            {
                _userMode = value;
                switch (_userMode)
                {
                    case ApplicationMode.UninitializedMode:
                    case ApplicationMode.HostMode:
                        textUserMode = "Host Setup Mode";
                        break;
                    case ApplicationMode.GuestMode:
                        textUserMode = "Guest Setup Mode";
                        break;
                    case ApplicationMode.ConfiguredGuestMode:
                        textUserMode = "Active Mode";
                        break;
                }
            }
        } 
        private ApplicationMode _userMode;

        public ObservableCollection<NavigationItem> Items { get; set; }

        private object _currentView;
        public object CurrentView
        {
            get => _currentView;
            set { _currentView = value; OnPropertyChanged(); }
        }

        private string _pageTitle;
        public string PageTitle
        {
            get => _pageTitle;
            set { _pageTitle = value; OnPropertyChanged(); }
        }

        public UserGuideViewModel()
        {
            UserMode = SettingsModel.AppMode; 
           
            Items = new ObservableCollection<NavigationItem>();
            LoadData();
        }

        private void LoadData()
        {

            #region StartingPage

            var startingPage = new HelpPageViewModel { Title = "Welcome To Orphify" };

            AddText(startingPage, "Purpose of the Application", true, 24, "White");
            AddText(startingPage, "This app lets you get creative with your Spotify experience using a node-based system. You can build custom workflows to manage playlists, queue songs, save or remove tracks, filter music by artist, album, popularity, or release date, and inspect or organize your library in flexible ways.\r\n\r\nIt also gives you access to your past Spotify data, like previously played tracks or top songs, similar to Spotify Wrapped — all in one place and fully connected to your account.\n");

            AddText(startingPage, "Current Mode", true, 24, "White");

            if (textUserMode == "Active Mode")
            {

                AddMixedText(startingPage,
                    new TextBlockItem { Text = "You are currently in " },
                    new TextBlockItem { Text = "Active Mode", IsBold = true, Color = "#FFD700" }, 
                    new TextBlockItem { Text = ".\n" },
                    new TextBlockItem { Text = "Everything is set up correctly! You are ready to create amazing flows. 🚀", IsBold = true, Color = "#98C379" } // Yeşil ve Gaz verici
                );
            }
            else
            {

                string targetSection = textUserMode.Contains("Host") ? "Host Mode" : "Guest Mode";

                AddMixedText(startingPage,
                    new TextBlockItem { Text = "You are currently in " },
                    new TextBlockItem { Text = textUserMode, IsBold = true, Color = "#FFD700" },
                    new TextBlockItem { Text = " mode. To complete the configuration, " },
                    new TextBlockItem { Text = "please go to the " },
                    new TextBlockItem { Text = targetSection, IsBold = true, Color = "#3399FF" }, 
                    new TextBlockItem { Text = " section." }
                );
            }
   

            AddText(startingPage, "\n");

            AddMixedText(startingPage,
                new TextBlockItem { Text = "💡 Pro Tip: ", IsBold = true, Color = "#E5C07B" },
                new TextBlockItem { Text = "You can easily use " },
                new TextBlockItem { Text = "Alt + Tab ", IsBold = true, Color = "White" },
                new TextBlockItem { Text = "on your keyboard to switch back and forth between this guide and the main application window while working." }
            );

            var startingPageItem = new NavigationItem
            {
                Title = "Getting Started",
                Content = startingPage
            };
            Items.Add(startingPageItem);

            #endregion

            #region UserModesPage

            var userModesPage = new HelpPageViewModel { Title = "User Modes" };

        
            AddMixedText(userModesPage,
                new TextBlockItem { Text = "The application adapts to your role. There are two distinct modes: " },
                new TextBlockItem { Text = "Host ", IsBold = true, Color = "White" },
                new TextBlockItem { Text = "and " },
                new TextBlockItem { Text = "Guest.", IsBold = true, Color = "White" },
                new TextBlockItem { Text = "\nCheck the detailed sections for setup instructions.\n" }
            );


            AddText(userModesPage, "Host Mode", true, 24, "White");
            AddText(userModesPage, "Designed for the main user who handles the API configuration. The Host manages the technical setup and can share access with up to 25 Guests.\n");


            AddText(userModesPage, "Guest Mode", true, 24, "White");
            AddText(userModesPage, "Designed for friends who want instant access. Guests use the Host's shared configuration to skip the technical setup entirely.\n");

            var userModesItem = new NavigationItem
            {
                Title = "User Modes",
                Content = userModesPage
            };
            Items.Add(userModesItem);

            #endregion

            #region GuestModeDetailPage

            var guestModeDetailPage = new HelpPageViewModel { Title = "Guest Mode Details" };


            AddText(guestModeDetailPage, "How it works", true, 20, "White");
            AddText(guestModeDetailPage, "As a Guest, you use a version of the app pre-configured by a Host. This skips all technical API setup steps for you.\n");


            AddText(guestModeDetailPage, "Getting Started", true, 20, "White");

            AddText(guestModeDetailPage, "1. Get the App: Receive the complete application folder from your Host friend.\n");
            AddText(guestModeDetailPage, "2. Launch & Password: Run the application. It will immediately ask for an access password. You must enter the specific password that the Host created when they exported the settings.\n");

            AddText(guestModeDetailPage, "⚠️ CRITICAL REQUIREMENT", true, 18, "#FF5555");
            AddText(guestModeDetailPage, "The application will NOT WORK until the Host manually adds your Spotify email address to their developer system.");


            AddText(guestModeDetailPage, "Provide your email to the Host and wait for their confirmation before trying to log in via Spotify.", true);

            userModesItem.Children.Add(new NavigationItem
            {
                Title = "Guest Mode", 
                Content = guestModeDetailPage 
            });

            #endregion

            #region HostModeDetailPage

            var hostModeDetailPage = new HelpPageViewModel { Title = "Host Mode Details" };

            AddText(hostModeDetailPage, "Setup Overview", true, 20, "White");
            AddText(hostModeDetailPage, "⏱ Duration: 5 Mins  •  3 Steps\n", false, 14, "#AAAAAA");
            AddText(hostModeDetailPage, "As a Host, you need to create a bridge between Spotify and this app. This is a one-time setup done on the Spotify Developer Dashboard.\n");

            AddText(hostModeDetailPage, "Phase 1: Create the App", true, 20, "White");
            AddMixedText(hostModeDetailPage,
                new TextBlockItem { Text = "1. Log in to the Spotify Developer website\n" },
                new TextBlockItem { Text = "\n" },
                new TextBlockItem { Text = "https://developer.spotify.com/ \n", Color = "#3399FF" },
                new TextBlockItem { Text = "2. Click to your profile and go to your Dashboard and click the 'Create app' button.\n" }
            );

            AddImage(hostModeDetailPage, "pack://application:,,,/Assets/UserGuide/ApiSettings/CreateAppButton.png");

            AddText(hostModeDetailPage, "3. Fill in the required App Name and Description fields with any names you prefer.\n");

            AddText(hostModeDetailPage, "Phase 2: Critical Configuration", true, 20, "White");
            AddText(hostModeDetailPage, "This is the most important step. The app will not connect if these are incorrect.\n");

            AddMixedText(hostModeDetailPage,
                new TextBlockItem { Text = "👉 Set Redirect URI: ", IsBold = true, FontSize = 18 },
                new TextBlockItem { Text = "In the settings form, find the 'Redirect URIs' field and enter exactly this address:\n" },
                new TextBlockItem { Text = "http://127.0.0.1:8888/callback", IsBold = true, Color = "#00FF00", FontSize = 18 }
            );

            AddText(hostModeDetailPage, "\n👉 Select API Type: ", true);

            AddMixedText(hostModeDetailPage,
                    new TextBlockItem { Text = "Ensure that " },
                    new TextBlockItem { Text = "Web API ", IsBold = true },
                    new TextBlockItem { Text = "is selected as the integration type.\n" }
                );

            AddImage(hostModeDetailPage, "pack://application:,,,/Assets/UserGuide/ApiSettings/CreateAppSettings.png", "Important: After entering the Redirect URI, don't forget to click the 'Add' button next to it.");

            AddText(hostModeDetailPage, "Phase 3: Finish & Get Keys", true, 20, "White");
            AddText(hostModeDetailPage, "Save the application. You will land on the app overview page. From there, you can copy your Client ID and Client Secret to paste into this application.\n");

            AddText(hostModeDetailPage, "🎉 You are done!", true, 24, "#98C379");
            AddText(hostModeDetailPage, "You have successfully configured the application. You can now start using all features.\n");
            AddMixedText(hostModeDetailPage,
                new TextBlockItem { Text = "👉 Note: " },
                new TextBlockItem { Text = "If you want to invite friends, check the " },
                new TextBlockItem { Text = "Sharing Access ", IsBold = true, Color = "White" },
                new TextBlockItem { Text = "section below." }
            );

    
            var hostModeItem = new NavigationItem
            {
                Title = "Host Mode",
                Content = hostModeDetailPage
            };
            userModesItem.Children.Add(hostModeItem);

            #endregion

            #region HostSharingPage

            var hostSharingPage = new HelpPageViewModel { Title = "Sharing Access (Host)" };

            AddText(hostSharingPage, "Inviting Guests & Sharing Access", true, 22, "#FFD700");
            AddText(hostSharingPage, "You can share your setup with friends securely. This requires two steps: Whitelisting them on Spotify and sharing a credential file.\n");

            AddText(hostSharingPage, "Step 1: Whitelist Guest on Spotify", true, 18, "White");
            AddMixedText(hostSharingPage,
                new TextBlockItem { Text = "Before sharing any files, go back to your Spotify Developer Dashboard enter to your App and find the " },
                new TextBlockItem { Text = "User Management ", Color = "White", IsBold = true },
                new TextBlockItem { Text = "section.\n" }
            );

            AddMixedText(hostSharingPage,
                new TextBlockItem { Text = "• Enter a " },
                new TextBlockItem { Text = "Name ", IsBold = true },
                new TextBlockItem { Text = "(just an alias) and their " },
                new TextBlockItem { Text = "Spotify Email Address", IsBold = true, Color = "#3399FF" },
                new TextBlockItem { Text = ".\n" }
            );
            AddMixedText(hostSharingPage,
                new TextBlockItem { Text = "• Finally, click the " },
                new TextBlockItem { Text = "'Add User' ", IsBold = true },
                new TextBlockItem { Text = "button to save." }
            );

            AddImage(hostSharingPage, "pack://application:,,,/Assets/UserGuide/ApiSettings/UserManagement.png");

            AddText(hostSharingPage, "Step 2: Generate & Share Key", true, 18, "White");

            AddMixedText(hostSharingPage,
                new TextBlockItem { Text = "1. In this app, click the " },
                new TextBlockItem { Text = "Settings (⚙️) ", IsBold = true },
                new TextBlockItem { Text = "button at the top right.\n" }
            );
            AddMixedText(hostSharingPage,
                new TextBlockItem { Text = "2. Select the " },
                new TextBlockItem { Text = "Export ", IsBold = true },
                new TextBlockItem { Text = "option.\n" }
            );

            AddText(hostSharingPage, "3. A box will appear asking you to set a password. Choose a password and confirm.\n");

            AddMixedText(hostSharingPage,
                new TextBlockItem { Text = "4. A file named " },
                new TextBlockItem { Text = "encrypted_credentials.json ", IsBold = true },
                new TextBlockItem { Text = "will be created in the app folder.\n" }
            );

            AddText(hostSharingPage, "Step 3: Guest Login", true, 18, "White");
            AddText(hostSharingPage, "Send the entire application folder (including the generated file) to your friend. When they run the app as a Guest from this folder, the system will automatically detect the file.\n");

            AddMixedText(hostSharingPage,
                new TextBlockItem { Text = "The app will ask for the " },
                new TextBlockItem { Text = "password ", IsBold = true, Color = "#FF6666" },
                new TextBlockItem { Text = "you set. Once entered, they will have full access!" }
            );


            hostModeItem.Children.Add(new NavigationItem
            {
                Title = "Inviting Guests",
                Content = hostSharingPage
            });

            #endregion

            #region Nodes&FlowPage
            var nodesNFlowPage = new HelpPageViewModel { Title = "Nodes & Flow Logic" };

            AddText(nodesNFlowPage, "Understanding the Flow", true, 20, "White");
            AddText(nodesNFlowPage, "This app works on a 'Pipeline' logic. You connect blocks (Nodes) together to create a chain of actions. Data always flows from Left to Right.\n");

            AddMixedText(nodesNFlowPage,
                new TextBlockItem { Text = "The Golden Rule: ", IsBold = true, Color = "#FFD700" }, // Altın kural
                new TextBlockItem { Text = "Connect the " },
                new TextBlockItem { Text = "Output (Right) ", IsBold = true, Color = "#C678DD" }, // Port rengi (Mor/Pembe ton)
                new TextBlockItem { Text = "of one node to the " },
                new TextBlockItem { Text = "Input (Left) ", IsBold = true, Color = "#E06C75" },   // Port rengi (Kırmızı ton)
                new TextBlockItem { Text = "of another." }
            );

            AddText(nodesNFlowPage, "\n----------------------------------------\n", false, 14, "#444444");


  
            AddText(nodesNFlowPage, "1. Generator Nodes (The Source)", true, 18, "White");
            AddText(nodesNFlowPage, "These nodes are where everything begins. They fetch data from Spotify (like Artists, Tracks, or your Library).\n");

            AddMixedText(nodesNFlowPage,
                new TextBlockItem { Text = "• Characteristics: ", IsBold = true },
                new TextBlockItem { Text = "They have ONLY Output ports (Right side).\n" }
            );
            AddMixedText(nodesNFlowPage,
               new TextBlockItem { Text = "• Role: ", IsBold = true },
               new TextBlockItem { Text = "They produce data but don't accept any." }
           );


            AddImage(nodesNFlowPage, "pack://application:,,,/Assets/UserGuide/Nodes/GeneratorNodes/Basic/GetArtistNode.png", "Example: 'Get Artist' produces artist data to be used.", 250);


  
            AddText(nodesNFlowPage, "2. Filter Nodes (The Processor)", true, 18, "White"); 
            AddText(nodesNFlowPage, "These nodes refine your data. You can filter music by popularity, date, duration and so on.\n");

            AddMixedText(nodesNFlowPage,
                new TextBlockItem { Text = "• Characteristics: ", IsBold = true },
                new TextBlockItem { Text = "They have BOTH Input (Left) and Output (Right) ports.\n" }
            );
            AddMixedText(nodesNFlowPage,
                new TextBlockItem { Text = "• Role: ", IsBold = true },
                new TextBlockItem { Text = "They take a list, remove unwanted items, and pass the cleaned list forward." }
            );


            AddImage(nodesNFlowPage, "pack://application:,,,/Assets/UserGuide/Nodes/FilterNodes/PopularityFilterNode.png", "Example: 'Popularity Filter' keeps only popular tracks.", 250);



            AddText(nodesNFlowPage, "3. Utility Nodes (The Helpers)", true, 18, "White"); 
            AddText(nodesNFlowPage, "These are tools for inspecting data before creation, removing individual duplicates.\n");

            AddMixedText(nodesNFlowPage,
                new TextBlockItem { Text = "• Characteristics: ", IsBold = true },
                new TextBlockItem { Text = "Variable ports. Some let you see what's happening inside the data stream.\n" }
            );
           


            AddImage(nodesNFlowPage, "pack://application:,,,/Assets/UserGuide/Nodes/UtilityNodes/InspectorNode.png", "Example: 'Inspector' lets you view the current data.", 250);


            AddText(nodesNFlowPage, "4. Creator Nodes (The Destination)", true, 18, "White");
            AddText(nodesNFlowPage, "This is the final stop. These nodes take your processed data and do something real on Spotify, like creating a playlist.\n");

            AddMixedText(nodesNFlowPage,
                new TextBlockItem { Text = "• Characteristics: ", IsBold = true },
                new TextBlockItem { Text = "They have ONLY Input ports (Left side).\n" }
            );
            AddMixedText(nodesNFlowPage,
                new TextBlockItem { Text = "• Role: ", IsBold = true },
                new TextBlockItem { Text = "They consume data to perform an action. The flow ends here." }
            );

            AddImage(nodesNFlowPage, "pack://application:,,,/Assets/UserGuide/Nodes/CreatorNodes/PlaylistCreatorNode.png", "Example: 'Playlist Creator' saves the final list to your account.", 250);


            var nodesNFlowItem = new NavigationItem
            {
                Title = "Nodes & Flow",
                Content = nodesNFlowPage
            };
            Items.Add(nodesNFlowItem);


            #endregion

            #region CreatingFlow

            var flowSetupPage = new HelpPageViewModel { Title = "Building a Flow" };

            AddText(flowSetupPage, "Step 1: Adding Nodes", true, 20, "White");
            AddText(flowSetupPage, "The workspace is your canvas. To add a new node, simply follow these steps:\n");

            AddMixedText(flowSetupPage,
                new TextBlockItem { Text = "1. " },
                new TextBlockItem { Text = "Right-Click ", IsBold = true, Color = "#FFD700" },
                new TextBlockItem { Text = "anywhere on the empty board to open the menu.\n" }
            );
            AddMixedText(flowSetupPage,
                new TextBlockItem { Text = "2. Hover over a category: " },
                new TextBlockItem { Text = "Generator, Filter, Creator, ", IsBold = true },
                new TextBlockItem { Text = "or " },
                new TextBlockItem { Text = "Utility", IsBold = true },
                new TextBlockItem { Text = ".\n" }
            );
            AddMixedText(flowSetupPage,
                new TextBlockItem { Text = "3. Click on the specific node you want to create.\n" }
            );
         

            AddText(flowSetupPage, "Step 2: Connecting Nodes", true, 20, "White");
            AddText(flowSetupPage, "To make the data flow, you need to connect the nodes together using wires.\n");

            AddMixedText(flowSetupPage,
                new TextBlockItem { Text = "👉 Start: ", IsBold = true },
                new TextBlockItem { Text = "Click and hold the " },
                new TextBlockItem { Text = "Output Port (Right) ", IsBold = true, Color = "#C678DD" },
                new TextBlockItem { Text = "of the first node.\n" }
            );

            AddMixedText(flowSetupPage,
                new TextBlockItem { Text = "👉 End: ", IsBold = true },
                new TextBlockItem { Text = "Drag the wire to the " },
                new TextBlockItem { Text = "Input Port (Left) ", IsBold = true, Color = "#E06C75" },
                new TextBlockItem { Text = "of the target node and release." }
            );

            AddImage(flowSetupPage, "pack://application:,,,/Assets/UserGuide/Flow/ConnectingNodes.png", "A solid green wire indicates a successful connection.", 550);

            nodesNFlowItem.Children.Add(new NavigationItem
            {
                Title = "Creating a Flow",
                Content = flowSetupPage
            });

            #endregion

            #region FlowRules
            var rulesPage = new HelpPageViewModel { Title = "Rules of Flow" };

            AddText(rulesPage, "To ensure a smooth experience, the system enforces specific logic rules before running any automation.\n");

            AddText(rulesPage, "1. Single End Node Rule", true, 18, "#98C379");

            AddMixedText(rulesPage,
                new TextBlockItem { Text = "A flow effectively needs a " },
                new TextBlockItem { Text = "Single Termination Point", IsBold = true, Color = "White" },
                new TextBlockItem { Text = ".\n" }
            );
            AddMixedText(rulesPage,
                new TextBlockItem { Text = "While this is usually a " },
                new TextBlockItem { Text = "Creator Node ", IsBold = true, Color = "White" },
                new TextBlockItem { Text = "(like Playlist Creator), an " },
                new TextBlockItem { Text = "Inspector Node ", IsBold = true, Color = "White" },
                new TextBlockItem { Text = "can also act as the final destination if it's the last step." }
            );

            AddText(rulesPage, "\n");

            AddText(rulesPage, "2. Execution Requirements", true, 18, "#98C379");

            AddMixedText(rulesPage,
                new TextBlockItem { Text = "You cannot start the execution without a " },
                new TextBlockItem { Text = "Valid Flow", IsBold = true, Color = "White" },
                new TextBlockItem { Text = ".\n" },
                new TextBlockItem { Text = "There must be a continuous path (unbroken wire) from a Generator to a Final Node." }
            );


            AddText(rulesPage, "\n----------------------------------------\n", false, 14, "#444444");

            AddText(rulesPage, "\n❌ Common Mistakes (Invalid Flows)", true, 20, "#FF6666");


            AddImage(rulesPage, "pack://application:,,,/Assets/UserGuide/Flow/InvalidFlow1.png",
                "Error 1: Multiple End Nodes. The system is confused because there are two separate destinations.", 520);


            AddImage(rulesPage, "pack://application:,,,/Assets/UserGuide/Flow/InvalidFlow2.png",
                "Error 2: Broken Chain. The connection between the Filter and Creator is missing.", 520);


            AddImage(rulesPage, "pack://application:,,,/Assets/UserGuide/Flow/InvalidFlow3.png",
                "Error 3: 'Remove Duplicates' node has no ports. It acts as an isolated End Node, causing a conflict with the main flow.", 520);


  
            AddText(rulesPage, "\n✅ Correct Flow Examples", true, 20, "#98C379");

  
            AddImage(rulesPage, "pack://application:,,,/Assets/UserGuide/Flow/ValidFlow1.png",
                "Valid: A complete flow with proper filtering and connection.", 520);

        
            AddImage(rulesPage, "pack://application:,,,/Assets/UserGuide/Flow/ValidFlow2.png",
                "Valid: A flow ending with an Inspector Node to check data.", 520);

       
            AddImage(rulesPage, "pack://application:,,,/Assets/UserGuide/Flow/ValidFlow3.png",
                "Valid: A standard linear flow to limit duration of your Saved Tracks", 520);


            nodesNFlowItem.Children.Add(new NavigationItem
            {
                Title = "Rules of Flow",
                Content = rulesPage
            });
            #endregion

            #region Controls

            var controlsPage = new HelpPageViewModel { Title = "Workspace Controls" };

            AddText(controlsPage, "Mastering the Interface", true, 20, "White");
            AddText(controlsPage, "Once you have built your flow, use the control panel to execute, save, or manage your workspace.\n");

            AddImage(controlsPage, "pack://application:,,,/Assets/UserGuide/Flow/Workspace.png", "The main workspace interface.", 600); 


    
            AddText(controlsPage, "1. Execution", true, 22, "White");

            AddText(controlsPage, "• Execute Button: ", true, 16, "White");

            AddMixedText(controlsPage,
                new TextBlockItem { Text = "The large green button on the left starts the automation process. " },
                new TextBlockItem { Text = "It will only work if your flow is Valid (see Rules of Flow)." }
            );

            AddText(controlsPage, "\n");


            AddText(controlsPage, "2. Save & Load", true, 22, "White");

            AddMixedText(controlsPage,
                new TextBlockItem { Text = "• " },
                new TextBlockItem { Text = "Save : ", IsBold = true },
                new TextBlockItem { Text = "Saves your current node arrangement to a file so you can use it later.\n" }
            );

            AddMixedText(controlsPage,
                new TextBlockItem { Text = "• " },
                new TextBlockItem { Text = "Load : ", IsBold = true },
                new TextBlockItem { Text = "Opens a previously saved flow file." }
            );

            AddText(controlsPage, "\n");


            AddText(controlsPage, "3. Canvas Actions", true, 22, "White");

            AddMixedText(controlsPage,
                new TextBlockItem { Text = "• " },
                new TextBlockItem { Text = "Reset (Refresh Icon): ", IsBold = true},
                new TextBlockItem { Text = "Refreshes the workspace state, clearing any cached data from the previous run without deleting your nodes.\n" }
            );

            AddMixedText(controlsPage,
                new TextBlockItem { Text = "• " },
                new TextBlockItem { Text = "Clear (Trash Can): ", IsBold = true },
                new TextBlockItem { Text = "Danger Zone! ", IsBold = true, Color = "#E06C75" },
                new TextBlockItem { Text = "This deletes ALL nodes and connections from the board instantly." }
            );
            // Navigation'a ekleme
            nodesNFlowItem.Children.Add(new NavigationItem
            {
                Title = "Workspace Controls",
                Content = controlsPage
            });
            #endregion

            #region NodesInDetail

            var nodesDetailRootPage = new HelpPageViewModel { Title = "Requirements & Tips" };

            AddText(nodesDetailRootPage, "Before diving into specific nodes, please pay attention to these technical requirements.\n");

            AddText(nodesDetailRootPage, "1. Spotify Premium", true, 22, "#E06C75");
            AddMixedText(nodesDetailRootPage,
                new TextBlockItem { Text = "Required for full functionality.\n" }
            );


            AddText(nodesDetailRootPage, "2. Public Playlists Only", true, 22, "#E06C75");
            AddMixedText(nodesDetailRootPage,
                new TextBlockItem { Text = "Private playlists cannot be accessed. Ensure they are Public.\n" }
            );

         
            AddText(nodesDetailRootPage, "3. Spotify Links", true, 22, "#E06C75");
            AddMixedText(nodesDetailRootPage,
                new TextBlockItem { Text = "Always use the full URL (Right Click > Share > Copy Link).\n" }
            );


            AddText(nodesDetailRootPage, "4. Latency & Refreshing", true, 22, "#E06C75");
            AddMixedText(nodesDetailRootPage,
                new TextBlockItem { Text = "Changes (like creating a playlist) happen on the server instantly, but your phone/desktop app might lag.\n" },
                new TextBlockItem { Text = "👉 Tip: ", IsBold = true , Color="White"},
                new TextBlockItem { Text = "If you don't see the results immediately, restart your Spotify Desktop or Mobile app." }
            );

      
            var nodesDetailItem = new NavigationItem
            {
                Title = "Nodes in Detail",
                Content = nodesDetailRootPage 
            };

            Items.Add(nodesDetailItem);
            #endregion

            #region GeneratorNodes

            var genNodesPage = new HelpPageViewModel { Title = "Generator Nodes" };

           
            AddText(genNodesPage, "Available Categories", true, 24, "White");
            AddText(genNodesPage, "There are many generators, so we organized them into three sub-menus:\n");

            AddText(genNodesPage, "1. Basic Generators", true, 20, "White");
            AddText(genNodesPage, "Fetch a single item (like one Artist or Album) using a generic Spotify Link.\n");

      
            AddText(genNodesPage, "2. Batch Generators", true, 20, "White");
            AddText(genNodesPage, "Designed for bulk processing. Fetch multiple items at once using lists of links.\n");

            AddText(genNodesPage, "3. User Specific Generators", true, 20, "White");
            AddText(genNodesPage, "Interact with YOUR personal library. Fetch your Liked Songs, History, or Top Tracks.\n");

            AddText(genNodesPage, "\nSelect a sub-category from the menu to see details.", false, 14, "#AAAAAA");

            var genNodesItem = new NavigationItem { Title = "Generator Nodes", Content= genNodesPage };
            nodesDetailItem.Children.Add(genNodesItem);
            #endregion

            #region BasicGeneratorNodes

            var basicGenPage = new HelpPageViewModel { Title = "Basic Generators" };
   
            AddText(basicGenPage, "These nodes fetch a single item using a specific Spotify URL.\n");

            AddText(basicGenPage, "1. Get Artist Node", true, 22, "White");
            AddImage(basicGenPage, "pack://application:,,,/Assets/UserGuide/Nodes/GeneratorNodes/Basic/GetArtistNode.png", "", 250);
            AddMixedText(basicGenPage,
                new TextBlockItem { Text = "👉 User Inputs: ", IsBold = true, Color = "#98C379" },
                new TextBlockItem { Text = "Artist URL such as: " },
                new TextBlockItem { Text = "https://open.spotify.com/intl-tr/artist/1dfeR4HaWDbWqFHLkxsg1d", IsItalic = true, Color = "#3399FF" }
            );
            AddMixedText(basicGenPage,
                new TextBlockItem { Text = "👉 Output: ", IsBold = true, Color = "#C678DD" },
                new TextBlockItem { Text = "Artist provided by URL" }
            );

            AddText(basicGenPage, "\n");

            AddText(basicGenPage, "2. Get Album Node", true, 22, "White");
            AddImage(basicGenPage, "pack://application:,,,/Assets/UserGuide/Nodes/GeneratorNodes/Basic/GetAlbumNode.png", "", 250);
            AddMixedText(basicGenPage,
                new TextBlockItem { Text = "👉 User Inputs: ", IsBold = true, Color = "#98C379" },
                new TextBlockItem { Text = "Album URL such as: " },
                new TextBlockItem { Text = "https://open.spotify.com/intl-tr/album/75eP8LZolyNBpqIRyB5pvB", IsItalic = true, Color = "#3399FF" }
            );
            AddMixedText(basicGenPage,
                new TextBlockItem { Text = "👉 Output: ", IsBold = true, Color = "#C678DD" },
                new TextBlockItem { Text = "Album provided by URL" }
            );

            AddText(basicGenPage, "\n");
         
            AddText(basicGenPage, "3. Get Track Node", true, 22, "White");
            AddImage(basicGenPage, "pack://application:,,,/Assets/UserGuide/Nodes/GeneratorNodes/Basic/GetTrackNode.png", "", 250);
            AddMixedText(basicGenPage,
                new TextBlockItem { Text = "👉 User Inputs: ", IsBold = true, Color = "#98C379" },
                new TextBlockItem { Text = "Track URL such as: " },
                new TextBlockItem { Text = "https://open.spotify.com/intl-tr/track/47QCcoUKxDP1vuli0LwT8G", IsItalic = true, Color = "#3399FF" }
            );
            AddMixedText(basicGenPage,
                new TextBlockItem { Text = "👉 Output: ", IsBold = true, Color = "#C678DD" },
                new TextBlockItem { Text = "Track provided by URL" }
            );

            AddText(basicGenPage, "\n");

            AddText(basicGenPage, "4. Get Playlist Node", true, 22, "White");
            AddImage(basicGenPage, "pack://application:,,,/Assets/UserGuide/Nodes/GeneratorNodes/Basic/GetPlaylistNode.png", "", 250);
            AddMixedText(basicGenPage,
                new TextBlockItem { Text = "👉 User Inputs: ", IsBold = true, Color = "#98C379" },
                new TextBlockItem { Text = "Playlist URL such as: " },
                new TextBlockItem { Text = "https://open.spotify.com/playlist/2ID29H3KFyrJh5cAGSPW3S", IsItalic = true, Color = "#3399FF" }
            );
            AddMixedText(basicGenPage,
                new TextBlockItem { Text = "👉 Output: ", IsBold = true, Color = "#C678DD" },
                new TextBlockItem { Text = "Playlist provided by URL" }
            );
            genNodesItem.Children.Add(new NavigationItem { Title = "Basic", Content = basicGenPage });
            #endregion

            #region BatchGeneratorNodes

            var batchGenPage = new HelpPageViewModel { Title = "Batch Generators" };

            AddText(batchGenPage, "These nodes process lists of data or fetch collections. For Batch nodes, you can input multiple items or they produce multiple items at once.\n");

  
            AddText(batchGenPage, "1. Get Album Batch Node", true, 22, "White");
            AddImage(batchGenPage, "pack://application:,,,/Assets/UserGuide/Nodes/GeneratorNodes/Batch/GetAlbumBatchNode.png", "", 250);
            AddImage(batchGenPage, "pack://application:,,,/Assets/UserGuide/Nodes/GeneratorNodes/Batch/AlbumGenericList.png", "Click to button to open this list editor.", 300);
            AddMixedText(batchGenPage,
                new TextBlockItem { Text = "👉 User Inputs: ", IsBold = true, Color = "#98C379" },
                new TextBlockItem { Text = "A list of album URLs, such as:         " },
                new TextBlockItem { Text = "https://open.spotify.com/intl-tr/album/75eP8LZolyNBpqIRyB5pvB,", IsItalic = true, Color = "#3399FF" },
                new TextBlockItem { Text = "https://open.spotify.com/intl-tr/album/1bt6q2SruMsBtcerNVtpZB ...", IsItalic = true, Color = "#3399FF" }
            );
            AddMixedText(batchGenPage,
                new TextBlockItem { Text = "👉 Output: ", IsBold = true, Color = "#C678DD" },
                new TextBlockItem { Text = "Albums provided by URLs" }
            );

            AddText(batchGenPage, "\n");

   
            AddText(batchGenPage, "2. Get Artist Batch Node", true, 22, "White");
            AddImage(batchGenPage, "pack://application:,,,/Assets/UserGuide/Nodes/GeneratorNodes/Batch/GetArtistBatchNode.png", "", 250);
            AddImage(batchGenPage, "pack://application:,,,/Assets/UserGuide/Nodes/GeneratorNodes/Batch/ArtistGenericList.png", "Click to button to open this list editor.", 300);
            AddMixedText(batchGenPage,
                new TextBlockItem { Text = "👉 User Inputs: ", IsBold = true, Color = "#98C379" },
                new TextBlockItem { Text = "A list of artist URLs, such as:         " },
                new TextBlockItem { Text = "https://open.spotify.com/intl-tr/artist/1dfeR4HaWDbWqFHLkxsg1d,", IsItalic = true, Color = "#3399FF" },
                new TextBlockItem { Text = "https://open.spotify.com/intl-tr/artist/08GQAI4eElDnROBrJRGE0X ...", IsItalic = true, Color = "#3399FF" }
            );
            AddMixedText(batchGenPage,
                new TextBlockItem { Text = "👉 Output: ", IsBold = true, Color = "#C678DD" },
                new TextBlockItem { Text = "Artists provided by URLs" }
            );

            AddText(batchGenPage, "\n");

   
            AddText(batchGenPage, "3. Get Track Batch Node", true, 22, "White");
            AddImage(batchGenPage, "pack://application:,,,/Assets/UserGuide/Nodes/GeneratorNodes/Batch/GetTrackBatchNode.png", "", 250);
            AddImage(batchGenPage, "pack://application:,,,/Assets/UserGuide/Nodes/GeneratorNodes/Batch/TrackGenericList.png", "Click to button to open this list editor.", 300);
            AddMixedText(batchGenPage,
                new TextBlockItem { Text = "👉 User Inputs: ", IsBold = true, Color = "#98C379" },
                new TextBlockItem { Text = "A list of track URLs, such as:         " },
                new TextBlockItem { Text = "https://open.spotify.com/intl-tr/track/4u7EnebtmKWzUH433cf5Qv,", IsItalic = true, Color = "#3399FF" },
                new TextBlockItem { Text = "https://open.spotify.com/intl-tr/track/47QCcoUKxDP1vuli0LwT8G, ...", IsItalic = true, Color = "#3399FF" }
            );
            AddMixedText(batchGenPage,
                new TextBlockItem { Text = "👉 Output: ", IsBold = true, Color = "#C678DD" },
                new TextBlockItem { Text = "Tracks provided by URLs" }
            );

            AddText(batchGenPage, "\n");


            AddText(batchGenPage, "4. Get New Album Releases Node", true, 22, "White");
            AddImage(batchGenPage, "pack://application:,,,/Assets/UserGuide/Nodes/GeneratorNodes/Batch/GetNewAlbumReleasesNode.png", "", 250);
            AddMixedText(batchGenPage,
                new TextBlockItem { Text = "👉 User Inputs: ", IsBold = true, Color = "#98C379" },
                new TextBlockItem { Text = "None" }
            );
            AddMixedText(batchGenPage,
                new TextBlockItem { Text = "👉 Output: ", IsBold = true, Color = "#C678DD" },
                new TextBlockItem { Text = "New album releases (shown, for example, on your 'Browse' tab)" }
            );

            AddText(batchGenPage, "\n");


            AddText(batchGenPage, "5. Get Artist's Albums Node", true, 22, "White");
            AddImage(batchGenPage, "pack://application:,,,/Assets/UserGuide/Nodes/GeneratorNodes/Batch/GetArtistsAlbumsNode.png", "", 250);
            AddMixedText(batchGenPage,
                new TextBlockItem { Text = "👉 User Inputs: ", IsBold = true, Color = "#98C379" },
                new TextBlockItem { Text = "Artist URL such as:       " }, 
                new TextBlockItem { Text = "https://open.spotify.com/intl-tr/artist/1dfeR4HaWDbWqFHLkxsg1d", IsItalic = true, Color = "#3399FF" },
                new TextBlockItem { Text = " and preference for type of the albums" }
            );
            AddMixedText(batchGenPage,
                new TextBlockItem { Text = "👉 Output: ", IsBold = true, Color = "#C678DD" },
                new TextBlockItem { Text = "Artist's Albums provided by URL and filtered by preference" }
            );

            AddText(batchGenPage, "\n");


            AddText(batchGenPage, "6. Get User's Playlists Node", true, 22, "White");
            AddImage(batchGenPage, "pack://application:,,,/Assets/UserGuide/Nodes/GeneratorNodes/Batch/GetUsersPlaylistsNode.png", "", 250);
            AddMixedText(batchGenPage,
                new TextBlockItem { Text = "👉 User Inputs: ", IsBold = true, Color = "#98C379" },
                new TextBlockItem { Text = "User URL such as:" }
            );
            AddText(batchGenPage, "https://open.spotify.com/user/eren_ozunlu", false, 16, "#3399FF",true);
            AddMixedText(batchGenPage,
                new TextBlockItem { Text = "👉 Output: ", IsBold = true, Color = "#C678DD" },
                new TextBlockItem { Text = "Playlists owned or followed by the specified user" }
            );

            genNodesItem.Children.Add(new NavigationItem { Title = "Batch", Content = batchGenPage });
            #endregion

            #region UserSpecificGeneratorNodes

            var userGenPage = new HelpPageViewModel { Title = "User Specific Generators" };

            AddText(userGenPage, "These nodes fetch data specific to the currently logged-in user.");
            AddText(userGenPage, "⚠️ Note: Nodes with a 'Number' input will fetch the maximum amount of data if left at 'MAX'. This might take some time depending on your library size.\n",true, 16, "White");

            AddText(userGenPage, "💡 Smart Conversion: ", true, 18, "#E5C07B");
            AddMixedText(userGenPage,
                 new TextBlockItem { Text = "If you connect an " },
                 new TextBlockItem { Text = "Artist ", IsBold = true, Color = "White" },
                 new TextBlockItem { Text = "to a track-based filter (like Track Duration), " },
                 new TextBlockItem { Text = "the node will NOT error. " },
                 new TextBlockItem { Text = "Instead, it automatically fetches the " },
                 new TextBlockItem { Text = "Artist's Top 10 Tracks ", IsItalic = true, Color = "White" },
                 new TextBlockItem { Text = "and filters them." }
             );
            // 1. Get Recently Played Tracks
            AddText(userGenPage, "1. Get Recently Played Tracks Node", true, 22, "White");
            AddImage(userGenPage, "pack://application:,,,/Assets/UserGuide/Nodes/GeneratorNodes/UserSpecific/GetRecentlyPlayedTracksNode.png", "", 250);
            AddMixedText(userGenPage,
                new TextBlockItem { Text = "👉 User Inputs: ", IsBold = true, Color = "#98C379" },
                new TextBlockItem { Text = "Number of tracks to retrieve (Default is MAX)" }
            );
            AddMixedText(userGenPage,
                new TextBlockItem { Text = "👉 Output: ", IsBold = true, Color = "#C678DD" },
                new TextBlockItem { Text = "List of tracks recently played by the user" }
            );

            AddText(userGenPage, "\n");

            // 2. Get User Saved Tracks (Your Music)
            AddText(userGenPage, "2. Get User Saved Tracks Node", true, 22, "White");
            AddImage(userGenPage, "pack://application:,,,/Assets/UserGuide/Nodes/GeneratorNodes/UserSpecific/GetUserSavedTracksNode(YourMusic).png", "", 250);
            AddMixedText(userGenPage,
                new TextBlockItem { Text = "👉 User Inputs: ", IsBold = true, Color = "#98C379" },
                new TextBlockItem { Text = "None (Retrieves from 'Liked Songs')" }
            );
            AddMixedText(userGenPage,
                new TextBlockItem { Text = "👉 Output: ", IsBold = true, Color = "#C678DD" },
                new TextBlockItem { Text = "The user's saved tracks (Liked Songs)" }
            );

            AddText(userGenPage, "\n");

            // 3. Get User's Top Artists
            AddText(userGenPage, "3. Get User's Top Artists Node", true, 22, "White");
            AddImage(userGenPage, "pack://application:,,,/Assets/UserGuide/Nodes/GeneratorNodes/UserSpecific/GetUsersTopArtistsNode.png", "", 250);
            AddMixedText(userGenPage,
                new TextBlockItem { Text = "👉 User Inputs: ", IsBold = true, Color = "#98C379" },
                new TextBlockItem { Text = "Time Range (4 Weeks, 6 Months, 1 Year) and Number of artists (Default is MAX)" }
            );
            AddMixedText(userGenPage,
                new TextBlockItem { Text = "👉 Output: ", IsBold = true, Color = "#C678DD" },
                new TextBlockItem { Text = "The user's top artists based on listening history" }
            );

            AddText(userGenPage, "\n");

            // 4. Get User Saved Albums
            AddText(userGenPage, "4. Get User Saved Albums Node", true, 22, "White");
            AddImage(userGenPage, "pack://application:,,,/Assets/UserGuide/Nodes/GeneratorNodes/UserSpecific/GetUserSavedAlbumsNode.png", "", 250);
            AddMixedText(userGenPage,
                new TextBlockItem { Text = "👉 User Inputs: ", IsBold = true, Color = "#98C379" },
                new TextBlockItem { Text = "None" }
            );
            AddMixedText(userGenPage,
                new TextBlockItem { Text = "👉 Output: ", IsBold = true, Color = "#C678DD" },
                new TextBlockItem { Text = "The user's saved albums" }
            );

            AddText(userGenPage, "\n");

            // 5. Get User's Queue
            AddText(userGenPage, "5. Get User's Queue Node", true, 22, "White");
            AddImage(userGenPage, "pack://application:,,,/Assets/UserGuide/Nodes/GeneratorNodes/UserSpecific/GetUsersQueueNode.png", "", 250);
            AddMixedText(userGenPage,
                new TextBlockItem { Text = "👉 User Inputs: ", IsBold = true, Color = "#98C379" },
                new TextBlockItem { Text = "None" }
            );
            AddMixedText(userGenPage,
                new TextBlockItem { Text = "👉 Output: ", IsBold = true, Color = "#C678DD" },
                new TextBlockItem { Text = "Current playback queue and currently playing track" }
            );

            AddMixedText(userGenPage,
                new TextBlockItem { Text = "⚠️ Requirement: ", IsBold = true, Color = "#E5C07B" },
                new TextBlockItem { Text = "Spotify must be " },
                new TextBlockItem { Text = "open (preferably playing music) ", IsBold = true, Color = "#E06C75" },
                new TextBlockItem { Text = "on a device for the queue to be retrieved." }
            );

            AddText(userGenPage, "\n");

            // 6. Get Current User's Playlists
            AddText(userGenPage, "6. Get Current User's Playlists Node", true, 22, "White");
            AddImage(userGenPage, "pack://application:,,,/Assets/UserGuide/Nodes/GeneratorNodes/UserSpecific/GetCurrentUsersPlaylistsNode.png", "", 250);
            AddMixedText(userGenPage,
                new TextBlockItem { Text = "👉 User Inputs: ", IsBold = true, Color = "#98C379" },
                new TextBlockItem { Text = "None" }
            );
            AddMixedText(userGenPage,
                new TextBlockItem { Text = "👉 Output: ", IsBold = true, Color = "#C678DD" },
                new TextBlockItem { Text = "All public playlists created by or followed by the user" }
            );

            AddText(userGenPage, "\n");

            // 7. Get User's Top Tracks
            AddText(userGenPage, "7. Get User's Top Tracks Node", true, 22, "White");
            AddImage(userGenPage, "pack://application:,,,/Assets/UserGuide/Nodes/GeneratorNodes/UserSpecific/GetUsersTopTracksNode.png", "", 250);
            AddMixedText(userGenPage,
                new TextBlockItem { Text = "👉 User Inputs: ", IsBold = true, Color = "#98C379" },
                new TextBlockItem { Text = "Time Range (4 Weeks, 6 Months, 1 Year) and Number of tracks (Default is MAX)" }
            );
            AddMixedText(userGenPage,
                new TextBlockItem { Text = "👉 Output: ", IsBold = true, Color = "#C678DD" },
                new TextBlockItem { Text = "The user's top tracks based on listening history" }
            );

            AddText(userGenPage, "\n");

            // 8. Get Followed Artists
            AddText(userGenPage, "8. Get Followed Artists Node", true, 22, "White");
            AddImage(userGenPage, "pack://application:,,,/Assets/UserGuide/Nodes/GeneratorNodes/UserSpecific/GetFollowedArtistsNode.png", "", 250);
            AddMixedText(userGenPage,
                new TextBlockItem { Text = "👉 User Inputs: ", IsBold = true, Color = "#98C379" },
                new TextBlockItem { Text = "None" }
            );
            AddMixedText(userGenPage,
                new TextBlockItem { Text = "👉 Output: ", IsBold = true, Color = "#C678DD" },
                new TextBlockItem { Text = "List of artists the user follows" }
            );
            genNodesItem.Children.Add(new NavigationItem { Title = "User Specific", Content = userGenPage });


            #endregion

            #region FilterNodes
            var filterPage = new HelpPageViewModel { Title = "Filter Nodes" };

            AddText(filterPage, "Filter nodes allow you to eliminate unwanted items from your lists based on specific criteria like popularity, duration...\n");

            AddText(filterPage, "💡 Smart Conversion: ",true,18, "#E5C07B");
           AddMixedText(filterPage,
                new TextBlockItem { Text = "If you connect an " },
                new TextBlockItem { Text = "Artist ", IsBold = true,Color= "White"},
                new TextBlockItem { Text = "to a track-based filter (like Track Duration), " },
                new TextBlockItem { Text = "the node will NOT error. " },
                new TextBlockItem { Text = "Instead, it automatically fetches the " },
                new TextBlockItem { Text = "Artist's Top 10 Tracks ", IsItalic = true ,Color = "White" },
                new TextBlockItem { Text = "and filters them." }
            );

            AddText(filterPage, "\n");

 
            AddText(filterPage, "1. Album Filter Node", true, 22, "White");
 
            AddImage(filterPage, "pack://application:,,,/Assets/UserGuide/Nodes/FilterNodes/AlbumFilterNode.png", "", 250);
            AddMixedText(filterPage,
                new TextBlockItem { Text = "👉 How it works: ", IsBold = true, Color = "#98C379" },
                new TextBlockItem { Text = "Allows you to keep (or remove) items belonging to specific albums defined in the 'Batch' list." }
            );
            AddMixedText(filterPage,
                new TextBlockItem { Text = "👉 Controls: ", IsBold = true, Color = "#C678DD" },
                new TextBlockItem { Text = "'Add To Batch' opens a list editor to define the albums. Check 'Reverse' to exclude these albums instead." }
            );

            AddText(filterPage, "\n");

     
            AddText(filterPage, "2. Artist Filter Node", true, 22, "White");
     
            AddImage(filterPage, "pack://application:,,,/Assets/UserGuide/Nodes/FilterNodes/ArtistFilterNode.png", "", 250);
            AddMixedText(filterPage,
                new TextBlockItem { Text = "👉 How it works: ", IsBold = true, Color = "#98C379" },
                new TextBlockItem { Text = "Filters the incoming list based on the Artists defined in the internal batch list." }
            );
            AddMixedText(filterPage,
                new TextBlockItem { Text = "👉 Controls: ", IsBold = true, Color = "#C678DD" },
                new TextBlockItem { Text = "Use 'Add To Batch' to select artists. 'Reverse' works as a blacklist (removes selected artists)." }
            );

            AddText(filterPage, "\n");

  
            AddText(filterPage, "3. Popularity Filter Node", true, 22, "White");

            AddImage(filterPage, "pack://application:,,,/Assets/UserGuide/Nodes/FilterNodes/PopularityFilterNode.png", "", 250);
            AddMixedText(filterPage,
                new TextBlockItem { Text = "👉 User Inputs: ", IsBold = true, Color = "#98C379" },
                new TextBlockItem { Text = "Minimum Popularity Score (0 to 100)" }
            );
            AddMixedText(filterPage,
                new TextBlockItem { Text = "👉 Output: ", IsBold = true, Color = "#C678DD" },
                new TextBlockItem { Text = "Items that have a higher score than selected. " },
                new TextBlockItem { Text = "(This uses Spotify's official popularity score assigned to tracks/artists).", IsItalic = true, Color = "#888888" }
            );

            AddText(filterPage, "\n");


            AddText(filterPage, "4. Album Release Date Filter Node", true, 22, "White");
   
            AddImage(filterPage, "pack://application:,,,/Assets/UserGuide/Nodes/FilterNodes/AlbumReleaseDateFilterNode.png", "", 250);
            AddMixedText(filterPage,
                new TextBlockItem { Text = "👉 User Inputs: ", IsBold = true, Color = "#98C379" },
                new TextBlockItem { Text = "Min Date and Max Date range" }
            );
            AddMixedText(filterPage,
                new TextBlockItem { Text = "👉 Output: ", IsBold = true, Color = "#C678DD" },
                new TextBlockItem { Text = "Albums or Tracks released within the date range. " },
                new TextBlockItem { Text = "(If Tracks are input, they are filtered based on their Album's release date).", IsItalic = true }
            );

            AddText(filterPage, "\n");

        
            AddText(filterPage, "5. Track Duration Filter Node", true, 22, "White");

            AddImage(filterPage, "pack://application:,,,/Assets/UserGuide/Nodes/FilterNodes/TrackDurationFilterNode.png", "", 250);
            AddMixedText(filterPage,
                new TextBlockItem { Text = "👉 User Inputs: ", IsBold = true, Color = "#98C379" },
                new TextBlockItem { Text = "Min Duration and Max Duration slider" }
            );
            AddMixedText(filterPage,
                new TextBlockItem { Text = "👉 Output: ", IsBold = true, Color = "#C678DD" },
                new TextBlockItem { Text = "Tracks that fit within the specified time length." }
            );

            nodesDetailItem.Children.Add(new NavigationItem { Title = "Filters", Content = filterPage });
            #endregion

            #region UtilityNodes

            var utilityPage = new HelpPageViewModel { Title = "Utility Nodes" };

            AddText(utilityPage, "Utility nodes provide essential tools for debugging your flows and performing standalone library maintenance tasks.\n");

            // 1. Inspector Node
            AddText(utilityPage, "1. Inspector Node", true, 22, "White");
            AddImage(utilityPage, "pack://application:,,,/Assets/UserGuide/Nodes/UtilityNodes/InspectorNode.png", "", 250);
            AddMixedText(utilityPage,
                new TextBlockItem { Text = "👉 How it works: ", IsBold = true, Color = "#98C379" },
                new TextBlockItem { Text = "This node acts as a " },
                new TextBlockItem { Text = "real-time monitor. ", IsItalic = true, Color = "#61AFEF" },
                new TextBlockItem { Text = "Connect it between any two nodes to inspect exactly what data (tracks, artists) is passing through that connection." }
            );
            AddMixedText(utilityPage,
                new TextBlockItem { Text = "💡 Pro Tip: ", IsBold = true, Color = "#E5C07B" },
                new TextBlockItem { Text = "Use this extensively in complex flows! It helps you " },
                new TextBlockItem { Text = "preview ", IsBold = true,Color="White" },
                new TextBlockItem { Text = "lists before finalizing them, ensuring your logic works as expected." }
            );

            AddText(utilityPage, "\n");

            // 2. Remove Duplicates Node
            AddText(utilityPage, "2. Remove Duplicates Node", true, 22, "White");
            AddImage(utilityPage, "pack://application:,,,/Assets/UserGuide/Nodes/UtilityNodes/RemoveDuplicatesNode.png", "", 250);
            AddMixedText(utilityPage,
                new TextBlockItem { Text = "👉 Standalone Tool: ", IsBold = true, Color = "#E06C75" },
                new TextBlockItem { Text = "Unlike other nodes, this node has " },
                new TextBlockItem { Text = "NO ports ", IsBold = true, Color = "#E06C75" },
                new TextBlockItem { Text = "and does not connect to the flow logic." }
            );
            AddMixedText(utilityPage,
                new TextBlockItem { Text = "👉 Function: ", IsBold = true, Color = "#C678DD" },
                new TextBlockItem { Text = "Simply paste a Playlist URL into the input box. It will directly scan and remove duplicate tracks from that specific playlist on your Spotify account." }
            );
            AddMixedText(utilityPage,
                new TextBlockItem { Text = "⚠️ Warning: ", IsBold = true, Color = "#E5C07B" },
                new TextBlockItem { Text = "Please note that this operation might alter the original order of the tracks in your playlist." }
            );

            nodesDetailItem.Children.Add(new NavigationItem { Title = "Utilities", Content = utilityPage });
            #endregion

            #region CreatorNodes

            var creatorPage = new HelpPageViewModel { Title = "Creator Nodes" };


            AddText(creatorPage, "Creator nodes are the final step in your flow. They take the processed data and perform actual actions on your Spotify account.\n");

            AddMixedText(creatorPage,
                new TextBlockItem { Text = "⚠️ CRITICAL WARNING: ", IsBold = true, Color = "#E06C75" },
                new TextBlockItem { Text = "Actions performed by 'Delete' nodes are " },
                new TextBlockItem { Text = "irreversible. ", IsBold = true, Color = "#E06C75" },
                new TextBlockItem { Text = "Please double-check your flows before running them with these nodes." }
            );

            AddText(creatorPage, "\n");

          
            AddText(creatorPage, "1. Add To Queue Node", true, 22, "White");

            AddImage(creatorPage, "pack://application:,,,/Assets/UserGuide/Nodes/CreatorNodes/AddToQueueNode.png", "", 250);
            AddMixedText(creatorPage,
                new TextBlockItem { Text = "👉 Action: ", IsBold = true, Color = "#98C379" },
                new TextBlockItem { Text = "Adds the incoming tracks to the end of your current Spotify playback queue." }
            );

            AddText(creatorPage, "\n");


            AddText(creatorPage, "2. Add To Saved Tracks Node", true, 22, "White");
     
            AddImage(creatorPage, "pack://application:,,,/Assets/UserGuide/Nodes/CreatorNodes/AddToSavedTracksNode(YourMusic).png", "", 250);
            AddMixedText(creatorPage,
                new TextBlockItem { Text = "👉 Action: ", IsBold = true, Color = "#98C379" },
                new TextBlockItem { Text = "Saves the incoming tracks to your 'Liked Songs' library." }
            );

            AddText(creatorPage, "\n");
          AddText(creatorPage, "3. Delete From Saved Tracks Node", true, 22, "White");
    
            AddImage(creatorPage, "pack://application:,,,/Assets/UserGuide/Nodes/CreatorNodes/DeleteFromSavedTracksNode.png", "", 250);
            AddMixedText(creatorPage,
                new TextBlockItem { Text = "👉 Action: ", IsBold = true, Color = "#98C379" },
                new TextBlockItem { Text = "Removes the incoming tracks from your 'Liked Songs' library." }
            );
            AddMixedText(creatorPage,
                new TextBlockItem { Text = "⚠️ Warning: ", IsBold = true, Color = "#E06C75" },
                new TextBlockItem { Text = "This action is irreversible." }
            );

            AddText(creatorPage, "\n");

          
            AddText(creatorPage, "4. Add To a Playlist Node", true, 22, "White");
       
            AddImage(creatorPage, "pack://application:,,,/Assets/UserGuide/Nodes/CreatorNodes/AddToAPlaylistNode.png", "", 250);
            AddMixedText(creatorPage,
                new TextBlockItem { Text = "👉 Action: ", IsBold = true, Color = "#98C379" },
                new TextBlockItem { Text = "Adds incoming tracks to an existing playlist." }
            );
            AddMixedText(creatorPage,
                new TextBlockItem { Text = "👉 User Input: ", IsBold = true, Color = "#C678DD" },
                new TextBlockItem { Text = "You must paste the URL of the target playlist into the input box on the node." }
            );

            AddText(creatorPage, "\n");


            AddText(creatorPage, "5. Delete From a Playlist Node", true, 22, "White");
      
            AddImage(creatorPage, "pack://application:,,,/Assets/UserGuide/Nodes/CreatorNodes/DeleteFromAPlaylistNode.png", "", 250);
            AddMixedText(creatorPage,
                new TextBlockItem { Text = "👉 Action: ", IsBold = true, Color = "#98C379" },
                new TextBlockItem { Text = "Removes the incoming tracks from an existing playlist." }
            );
            AddMixedText(creatorPage,
                new TextBlockItem { Text = "👉 User Input: ", IsBold = true, Color = "#C678DD" },
                new TextBlockItem { Text = "Paste the URL of the playlist you want to modify." }
            );
            AddMixedText(creatorPage,
                new TextBlockItem { Text = "⚠️ Warning: ", IsBold = true, Color = "#E06C75" },
                new TextBlockItem { Text = "This will permanently remove tracks from the specified playlist." }
            );

            AddText(creatorPage, "\n");


            AddText(creatorPage, "6. Playlist Creator Node", true, 22, "White");
            AddText(creatorPage, "This node allows you to create a brand new playlist populated with the incoming tracks.");

            AddText(creatorPage, "👉 Step 1: ", true, 16, "#61AFEF");
            AddImage(creatorPage, "pack://application:,,,/Assets/UserGuide/Nodes/CreatorNodes/PlaylistCreatorNode.png", "", 250);
            AddMixedText(creatorPage,
                new TextBlockItem { Text = "Connect a list of tracks to this node." }
            );
            AddText(creatorPage, "👉 Step 2: ", true, 16, "#61AFEF");
            AddMixedText(creatorPage,
                new TextBlockItem { Text = "Click the 'Create a Playlist' button on the node to open the editor window shown below:" }
            );

  
            AddImage(creatorPage, "pack://application:,,,/Assets/UserGuide/Nodes/CreatorNodes/PlaylistPreviewer.png", "The Playlist Editor Window", 400);
            AddText(creatorPage, "👉 Editor Details: ", true,18,"White");
            AddMixedText(creatorPage,
                new TextBlockItem { Text = "\n• Click the large square to select a cover image.\n• Enter a Title and Description for your new playlist." }
            );


            AddMixedText(creatorPage,
                new TextBlockItem { Text = "❗ Important Requirement: ", IsBold = true, Color = "#E5C07B" },
                new TextBlockItem { Text = "You MUST enter the full Spotify URL of " },
                new TextBlockItem { Text = "your own profile. ", IsBold = true, IsItalic = true, Color = "#E06C75" },
                new TextBlockItem { Text = "\n(Go to your Spotify Profile -> Right Click -> Share -> Copy link to profile)" }
            );

            nodesDetailItem.Children.Add(new NavigationItem { Title = "Creators", Content = creatorPage });


            #endregion




            startingPageItem.IsSelected = true;
            SelectItem(startingPageItem);
        }

        private void AddMixedText(HelpPageViewModel page, params TextBlockItem[] parts)
        {
            var group = new InlineTextGroup();
            foreach (var part in parts)
            {
                group.Inlines.Add(part);
            }
            page.Blocks.Add(group);
        }

        private void AddText(HelpPageViewModel page, string text, bool isBold = false, int fontSize = 16, string color = "#B3B3B3",bool isItalic = false)
        {
            page.Blocks.Add(new TextBlockItem
            {
                Text = text,
                IsBold = isBold,
                FontSize = fontSize,
                Color = color,
                IsItalic = isItalic
            });
        }

        private void AddImage(HelpPageViewModel page, string path, string caption = null, double width = double.NaN)
        {
            page.Blocks.Add(new ImageBlockItem
            {
                ImagePath = path,
                Caption = caption,
                ImageWidth = width
            });
        }


        public void SelectItem(NavigationItem selectedItem)
        {
            if (selectedItem == null) return;

  
            if (selectedItem.Content is HelpPageViewModel pageData)
            {
                PageTitle = pageData.Title;
                CurrentView = pageData;
            }
            else
            {
                PageTitle = selectedItem.Title;
                CurrentView = selectedItem.Content;
            }

            selectedItem.IsExpanded = true;


            foreach (var rootItem in Items)
            {
                if (rootItem == selectedItem)
                {

                    rootItem.IsExpanded = true;
                }
                else if (ContainsChild(rootItem, selectedItem))
                {
                    rootItem.IsExpanded = true;
                }
                else
                {
                    rootItem.IsExpanded = false;
                }
            }
        }
        private bool ContainsChild(NavigationItem parent, NavigationItem child)
        {
            if (parent.Children.Contains(child)) return true;
            foreach (var subItem in parent.Children)
                if (ContainsChild(subItem, child)) return true;
            return false;
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}