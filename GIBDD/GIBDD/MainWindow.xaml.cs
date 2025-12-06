using System;
using System.Windows;
using System.Windows.Threading;
using System.Windows.Media;

namespace GIBDD
{
    public partial class MainWindow : Window
    {
        private int failedAttempts = 0;
        private DateTime? blockEndTime = null;
        private DispatcherTimer blockTimer;

        public MainWindow()
        {
            InitializeComponent();
             
            blockTimer = new DispatcherTimer();
            blockTimer.Interval = TimeSpan.FromSeconds(1);
            blockTimer.Tick += BlockTimer_Tick;

            CheckBlockStatus();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            CheckBlockStatus();
            logintext.Focus();
        }

        private void CheckBlockStatus()
        {
            if (blockEndTime.HasValue && DateTime.Now < blockEndTime.Value)
            { 
                EnableLoginForm(false);
                blockTimer.Start();
                UpdateBlockMessage();
            }
            else if (blockEndTime.HasValue && DateTime.Now >= blockEndTime.Value)
            { 
                failedAttempts = 0;
                blockEndTime = null;
                EnableLoginForm(true);
                EnteranceError.Text = "Блокировка снята. Можете войти снова.";
            }
        }

        private void BlockTimer_Tick(object sender, EventArgs e)
        {
            if (blockEndTime.HasValue && DateTime.Now < blockEndTime.Value)
            {
                UpdateBlockMessage();
            }
            else
            {
                blockTimer.Stop();
                failedAttempts = 0;
                blockEndTime = null;
                EnableLoginForm(true);
                EnteranceError.Text = "Блокировка снята. Можете войти снова.";
            }
        }

        private void UpdateBlockMessage()
        {
            if (blockEndTime.HasValue)
            {
                var remaining = blockEndTime.Value - DateTime.Now;
                EnteranceError.Text = $"Система заблокирована. До разблокировки: {remaining:mm\\:ss}";
            }
        }

        private void EnableLoginForm(bool enable)
        {
            logintext.IsEnabled = enable;
            passwordtext.IsEnabled = enable;
            EnteranceButton.IsEnabled = enable;

            if (!enable)
            {
                EnteranceButton.Background = Brushes.LightGray;
            }
            else
            {
                EnteranceButton.Background = Brushes.LightGreen;
            }
        }

        private void EnteranceButton_Click_1(object sender, RoutedEventArgs e)
        {
            string username = logintext.Text.Trim();
            string password = passwordtext.Password;
             
            if (blockEndTime.HasValue && DateTime.Now < blockEndTime.Value)
            {
                EnteranceError.Text = "Система заблокирована. Подождите.";
                return;
            }

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                EnteranceError.Text = "Введите логин и пароль";
                return;
            }
             
            if (username == "inspector" && password == "inspector")
            { 
                failedAttempts = 0;
                EnteranceError.Text = "";

                Drivers drivers = new Drivers();
                drivers.Show();
                this.Close();
            }
            else
            { 
                failedAttempts++;

                if (failedAttempts >= 3)
                {  
                    blockEndTime = DateTime.Now.AddMinutes(1);
                    EnableLoginForm(false);
                    blockTimer.Start();
                    UpdateBlockMessage();
                    EnteranceError.Text = "Слишком много попыток! Система заблокирована на 1 минуту.";
                }
                else
                {
                    EnteranceError.Text = $"Неверный логин/пароль. Осталось попыток: {3 - failedAttempts}";
                }
                 
                passwordtext.Password = "";
                logintext.Focus();
            }
        }
    }
}