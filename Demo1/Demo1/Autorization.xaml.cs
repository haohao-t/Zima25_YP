using System;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using System.IO;
using Demo1;

namespace Demo1

{
	public partial class Autorization : Window
	{
		private int _failedAttempts = 0;
		private DateTime? _blockedUntil = null;
		private DispatcherTimer _blockTimer;
		private Random _random = new Random();
		private string _currentCaptcha;

		public Autorization()
		{
			InitializeComponent();
			LoadSavedCredentials();
			GenerateNewCaptcha();
		}

		private void GenerateNewCaptcha()
		{
			const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
			char[] captcha = new char[4];
			for (int i = 0; i < captcha.Length; i++)
			{
				captcha[i] = chars[_random.Next(chars.Length)];
			}
			_currentCaptcha = new string(captcha);
			CaptchaText.Text = _currentCaptcha;
			CaptchaInput.Text = "";

			AddVisualNoise();
		}

		private void AddVisualNoise()
		{
			var visual = new DrawingVisual();
			using (var dc = visual.RenderOpen())
			{
				for (int i = 0; i < 10; i++)
				{
					var pen = new Pen(
						new SolidColorBrush(Color.FromRgb(
							(byte)_random.Next(100, 200),
							(byte)_random.Next(100, 200),
							(byte)_random.Next(100, 200))),
						1);
					dc.DrawLine(pen,
						new Point(_random.Next(0, 150), _random.Next(0, 50)),
						new Point(_random.Next(0, 150), _random.Next(0, 50)));
				}

				for (int i = 0; i < 50; i++)
				{
					dc.DrawEllipse(new SolidColorBrush(Color.FromRgb(
						(byte)_random.Next(100, 200),
						(byte)_random.Next(100, 200),
						(byte)_random.Next(100, 200))), null,
						new Point(_random.Next(0, 150), _random.Next(0, 50)),
						1, 1);
				}
			}

			var rtb = new RenderTargetBitmap(150, 50, 96, 96, PixelFormats.Pbgra32);
			rtb.Render(visual);

			var brush = new ImageBrush(rtb);
			brush.Stretch = Stretch.None;
			CaptchaText.Background = brush;
			CaptchaText.Opacity = 0.7;
		}

		private void LoadSavedCredentials()
		{
			try
			{
				if (Properties.Settings.Default.RememberCredentials)
				{
					IdTextBox.Text = Properties.Settings.Default.SavedId;
					PasswordBox.Password = Properties.Settings.Default.SavedPassword;
					RememberCheckBox.IsChecked = true;
				}
			}
			catch (Exception ex)
			{
				Console.WriteLine($"Ошибка загрузки сохраненных учетных данных: {ex.Message}");
			}
		}

		private void SaveCredentials()
		{
			try
			{
				Properties.Settings.Default.SavedId = IdTextBox.Text;
				Properties.Settings.Default.SavedPassword = PasswordBox.Password;
				Properties.Settings.Default.RememberCredentials = RememberCheckBox.IsChecked == true;
				Properties.Settings.Default.Save();
			}
			catch (Exception ex)
			{
				Console.WriteLine($"Ошибка сохранения учетных данных: {ex.Message}");
			}
		}

		private void ClearSavedCredentials()
		{
			try
			{
				Properties.Settings.Default.SavedId = "";
				Properties.Settings.Default.SavedPassword = "";
				Properties.Settings.Default.RememberCredentials = false;
				Properties.Settings.Default.Save();
			}
			catch (Exception ex)
			{
				Console.WriteLine($"Ошибка очистки учетных данных: {ex.Message}");
			}
		}

		private async void LoginButton_Click(object sender, RoutedEventArgs e)
		{
			if (_blockedUntil.HasValue && DateTime.Now < _blockedUntil.Value)
			{
				var remainingTime = (_blockedUntil.Value - DateTime.Now).Seconds;
				StatusText.Text = $"Система заблокирована. Попробуйте через {remainingTime} секунд.";
				return;
			}

			if (CaptchaInput.Text.ToUpper() != _currentCaptcha)
			{
				StatusText.Text = "Неверно введена капча";
				GenerateNewCaptcha();
				return;
			}

			var idText = IdTextBox.Text.Trim();
			var password = PasswordBox.Password;

			if (string.IsNullOrEmpty(idText) || string.IsNullOrEmpty(password))
			{
				StatusText.Text = "Введите ID и пароль";
				return;
			}

			if (!int.TryParse(idText, out int userId))
			{
				StatusText.Text = "ID должен быть числом";
				return;
			}

			try
			{
				using (var context = new DemoEntities())
				{
					var user = await context.Users
						.Include(u => u.Roles)
						.FirstOrDefaultAsync(u => u.id_user == userId);

					if (user != null && VerifyPassword(password, user.user_password))
					{
						_failedAttempts = 0;

						if (RememberCheckBox.IsChecked == true)
						{
							SaveCredentials();
						}
						else
						{
							ClearSavedCredentials();
						}

						OpenUserRoleWindow(user);
						this.Close();
					}
					else
					{
						HandleFailedAttempt();
					}
				}
			}
			catch (Exception ex)
			{
				StatusText.Text = "Ошибка при подключении к базе данных";
				Console.WriteLine($"Ошибка авторизации: {ex.Message}");
			}
			finally
			{
				GenerateNewCaptcha();
			}
		}

		private bool VerifyPassword(string inputPassword, string storedPassword)
		{
			return inputPassword == storedPassword;
		}

		private void OpenUserRoleWindow(Users user)
		{
			var roles = user.Roles.Select(r => r.role_name).ToList();

			if (roles.Contains("организатор"))
			{
				new OrganizerWindow(user).Show();
			}
			else if (roles.Contains("участник"))
			{
				new ParticipantWindow(user).Show();
			}
			else if (roles.Contains("модератор"))
			{
				new ModeratorWindow(user).Show();
			}
			else if (roles.Contains("жюри"))
			{
				new JuryWindow(user).Show();
			}
			else
			{
				MessageBox.Show("У вас нет назначенных ролей", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}

		private void HandleFailedAttempt()
		{
			_failedAttempts++;
			if (_failedAttempts >= 3)
			{
				BlockSystem();
				StatusText.Text = "Неверные учетные данные. Система заблокирована на 10 секунд.";
			}
			else
			{
				StatusText.Text = $"Неверные учетные данные. Осталось попыток: {3 - _failedAttempts}";
			}
		}

		private void BlockSystem()
		{
			_blockedUntil = DateTime.Now.AddSeconds(10);
			LoginButton.IsEnabled = false;

			_blockTimer = new DispatcherTimer();
			_blockTimer.Interval = TimeSpan.FromSeconds(1);
			_blockTimer.Tick += (s, e) =>
			{
				if (DateTime.Now >= _blockedUntil.Value)
				{
					_blockedUntil = null;
					LoginButton.IsEnabled = true;
					StatusText.Text = "";
					_blockTimer.Stop();
					_failedAttempts = 0;
				}
				else
				{
					var remainingTime = (_blockedUntil.Value - DateTime.Now).Seconds;
					StatusText.Text = $"Система заблокирована. Попробуйте через {remainingTime} секунд.";
				}
			};
			_blockTimer.Start();
		}

		private void MenuItem_Click(object sender, RoutedEventArgs e)
		{
			new MainWindow().Show();
			this.Close();
		}

		private void RefreshCaptchaButton_Click(object sender, RoutedEventArgs e)
		{
			GenerateNewCaptcha();
		}
	}
}