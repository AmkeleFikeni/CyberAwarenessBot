using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

    namespace Bot
    {
        public partial class MainWindow : Window
        {
            Logo logo = new Logo();
            CybersecurityBot bot = new CybersecurityBot();
            Menu menu = new Menu();
            Sound sound = new Sound();

            string userName = "";

            public MainWindow()
            {
                InitializeComponent();

                sound.PlayWelcomeSound();

                AddBotMessage(logo.GetAsciiBot());
                AddBotMessage(logo.WelcomeMessage());
                AddBotMessage(logo.AskName());
            }

            private void SendButton_Click(object sender, RoutedEventArgs e)
            {
                ProcessUserInput();
            }

            private void UserInputTextBox_KeyDown(object sender, KeyEventArgs e)
            {
                if (e.Key == Key.Enter)
                    ProcessUserInput();
            }

            private void ProcessUserInput()
            {
                string message = UserInputTextBox.Text.Trim();
                if (string.IsNullOrEmpty(message)) return;

                AddUserMessage(message);
                UserInputTextBox.Clear();

                if (string.IsNullOrEmpty(userName))
                {
                    userName = message;
                    AddBotMessage($"Hello {userName}!");
                    AddBotMessage("1 - Password Safety");
                    AddBotMessage("2 - Phishing");
                    AddBotMessage("3 - Safe Browsing");
                    AddBotMessage("Type EXIT");
                    return;
                }

                Random random = new Random();

                switch (message.ToLower())
                {
                    case "1":
                        AddBotMessage(menu.PasswordResponses[random.Next(menu.PasswordResponses.Length)]);
                        break;

                    case "2":
                        AddBotMessage(menu.PhishingResponses[random.Next(menu.PhishingResponses.Length)]);
                        break;

                    case "3":
                        AddBotMessage(menu.BrowsingResponses[random.Next(menu.BrowsingResponses.Length)]);
                        break;

                    case "exit":
                        AddBotMessage(bot.GoodbyeMessage());
                        Application.Current.Shutdown();
                        break;

                    default:
                        AddBotMessage(bot.InvalidMessage());
                        break;
                }
            }

            private void AddUserMessage(string message)
            {
                ChatPanel.Children.Add(new TextBlock
                {
                    Text = message,
                    Background = Brushes.DodgerBlue,
                    Foreground = Brushes.White,
                    Margin = new Thickness(5),
                    Padding = new Thickness(10)
                });
            }

            private void AddBotMessage(string message)
            {
                ChatPanel.Children.Add(new TextBlock
                {
                    Text = message,
                    Background = Brushes.Gray,
                    Foreground = Brushes.White,
                    Margin = new Thickness(5),
                    Padding = new Thickness(10)
                });
            }
        }
    }