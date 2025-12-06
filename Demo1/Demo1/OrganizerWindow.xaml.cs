using Demo1;
using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media.Imaging;

namespace Demo1
{
	public partial class OrganizerWindow : Window
	{
		private Users _currentUser;
		private DemoEntities _context;
		public OrganizerWindow(Users user)
		{
			InitializeComponent();
			Debug.WriteLine($"Текущая директория: {Directory.GetCurrentDirectory()}");
			Debug.WriteLine($"BaseDirectory: {AppDomain.CurrentDomain.BaseDirectory}");
			_context = DemoEntities.GetContext();
			_currentUser = user;
			LoadUserData();
			SetGreetingBasedOnTime();
		}

		private void LoadUserData()
		{
			try
			{
				if (!string.IsNullOrEmpty(_currentUser.user_image))
				{
					string imagesFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");

					if (!Directory.Exists(imagesFolder))
					{
						Directory.CreateDirectory(imagesFolder);
						MessageBox.Show("Папка Images создана. Добавьте фотографии пользователей.", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
						SetDefaultImage();
						return;
					}

					string imagePath = Path.Combine(imagesFolder, _currentUser.user_image);

					Debug.WriteLine($"Ищем фото по пути: {imagePath}");
					Debug.WriteLine($"Файл существует: {File.Exists(imagePath)}");

					if (File.Exists(imagePath))
					{
						try
						{
							var bitmap = new BitmapImage();
							bitmap.BeginInit();
							bitmap.UriSource = new Uri(imagePath);
							bitmap.CacheOption = BitmapCacheOption.OnLoad;
							bitmap.EndInit();
							UserPhoto.Source = bitmap;
							return;
						}
						catch (Exception imgEx)
						{
							Debug.WriteLine($"Ошибка загрузки изображения: {imgEx.Message}");
						}
					}

					string alternativePath = Path.Combine(Directory.GetCurrentDirectory(), "Images", _currentUser.user_image);
					if (File.Exists(alternativePath))
					{
						var bitmap = new BitmapImage(new Uri(alternativePath));
						UserPhoto.Source = bitmap;
						return;
					}

					MessageBox.Show($"Фото '{_currentUser.user_image}' не найдено в папке:\n{imagesFolder}\n\nПроверьте:\n1. Название файла и расширение\n2. Размещение папки Images",
								  "Фото не найдено", MessageBoxButton.OK, MessageBoxImage.Warning);
				}

				SetDefaultImage();
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Ошибка при загрузке фото пользователя: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
				SetDefaultImage();
			}
		}

		private void SetDefaultImage()
		{
			try
			{
				UserPhoto.Source = new BitmapImage(new Uri("pack://application:,,,/Resources/default_user.jpg"));
			}
			catch
			{
				UserPhoto.Source = null;
			}
		}

		private void SetGreetingBasedOnTime()
		{
			var currentTime = DateTime.Now.TimeOfDay;
			string timeOfDay;

			if (currentTime >= new TimeSpan(9, 0, 0) && currentTime <= new TimeSpan(11, 0, 0))
			{
				timeOfDay = "Доброе утро";
			}
			else if (currentTime > new TimeSpan(11, 0, 0) && currentTime <= new TimeSpan(18, 0, 0))
			{
				timeOfDay = "Добрый день";
			}
			else
			{
				timeOfDay = "Добрый вечер";
			}

			string greeting = $"{timeOfDay}, ";

			string genderPrefix = "Mr/Ms";
			if (_currentUser.Gender != null && _currentUser.Gender.Count > 0)
			{
				var gender = _currentUser.Gender.First().gender_name.ToLower();
				genderPrefix = gender.Contains("муж") ? "Mr" : "Ms";
			}

			string fullName = $"{genderPrefix} {_currentUser.first_name} {_currentUser.middle_name}";
			GreetingText.Text = greeting + fullName.Trim();
		}

		private void ProfileButton_Click(object sender, RoutedEventArgs e)
		{
			var profileWindow = new ProfileWindow(_currentUser);
			if (profileWindow.ShowDialog() == true)
			{
				_context = DemoEntities.GetContext();
				_currentUser = _context.Users.Find(_currentUser.id_user);

				LoadUserData();
				SetGreetingBasedOnTime();
			}
		}

		private void EventsButton_Click(object sender, RoutedEventArgs e)
		{
			var eventWindow = new EventWindow(_currentUser);
			eventWindow.Show();
			this.Close();
		}

		private void ParticipantsButton_Click(object sender, RoutedEventArgs e)
		{
			var participantWindow = new ParticipantTabWindow(_currentUser);
			participantWindow.Show();
			this.Close();
		}

		private void JuryButton_Click(object sender, RoutedEventArgs e)
		{
			var juryWindow = new JuryTabWindow(_currentUser);
			juryWindow.Show();
			this.Close();
		}

		private void MenuItem_Exit_Click(object sender, RoutedEventArgs e)
		{
			Application.Current.Shutdown();
		}
	}
}