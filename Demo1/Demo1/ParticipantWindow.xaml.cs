using System;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using Demo1;
using Microsoft.Win32;

namespace Demo1
{
	public partial class ParticipantWindow : Window
	{
		private Users _currentUser;
		private DemoEntities _context = new DemoEntities();
		private int? _selectedGroupId = null;

		public ParticipantWindow(Users user)
		{
			InitializeComponent();
			_currentUser = user;
			LoadUserData();
			LoadEvents();
		}

		private void LoadUserData()
		{
			try
			{
				_currentUser = _context.Users
					.Include(u => u.Countries)
					.Include(u => u.Gender)
					.FirstOrDefault(u => u.id_user == _currentUser.id_user);

				if (_currentUser != null)
				{
					LastNameTextBox.Text = _currentUser.last_name;
					FirstNameTextBox.Text = _currentUser.first_name;
					MiddleNameTextBox.Text = _currentUser.middle_name;
					EmailTextBox.Text = _currentUser.email;
					PhoneTextBox.Text = _currentUser.phone_number;

					if (!string.IsNullOrEmpty(_currentUser.user_image))
					{
						string imagePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", _currentUser.user_image);
						if (File.Exists(imagePath))
						{
							var bitmap = new BitmapImage();
							bitmap.BeginInit();
							bitmap.CacheOption = BitmapCacheOption.OnLoad;
							bitmap.CreateOptions = BitmapCreateOptions.IgnoreImageCache;
							bitmap.UriSource = new Uri(imagePath);
							bitmap.EndInit();
							UserPhoto.Source = bitmap;
						}
						else
						{ 
							UserPhoto.Source = new BitmapImage(new Uri("pack://application:,,,/Resources/default_user.png"));
						}
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Ошибка загрузки данных пользователя: {ex.Message}", "Ошибка",
					MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}

		private void LoadEvents()
		{
			try
			{ 
				var eventsFromDb = _context.Events
					.Include(e => e.Cities)
					.Where(e => e.Users1.Any(u => u.id_user == _currentUser.id_user))
					.Select(e => new
					{
						e.id_event,
						e.events_name,
						e.date_event,
						CityName = e.Cities.FirstOrDefault() != null ? e.Cities.FirstOrDefault().name_city : null
					})
					.ToList();
				 
				var eventsForGrid = eventsFromDb.Select(e => new
				{
					e.id_event,
					e.events_name,
					e.date_event,
					Status = GetEventStatus(e.date_event),
					City = e.CityName ?? "Не указан",
					ImagePath = GetImagePath(e.id_event)
				}).ToList();

				EventsGrid.ItemsSource = eventsForGrid;
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Ошибка загрузки мероприятий: {ex.Message}", "Ошибка",
					MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}


		private string GetImagePath(int eventId)
		{
			string imageName = $"{eventId}.jpg";
			string imagePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", imageName);

			return File.Exists(imagePath) ? imagePath : null;
		}



		private string GetEventStatus(DateTime? eventDate)
		{
			if (!eventDate.HasValue)
				return "Неизвестно";

			return eventDate > DateTime.Now ? "Предстоящее" : "Завершено";
		}

		private void MenuItem_Click(object sender, RoutedEventArgs e)
		{
			this.Close();
		}

		private void ChangePhotoButton_Click(object sender, RoutedEventArgs e)
		{
			var openFileDialog = new OpenFileDialog
			{
				Filter = "Image files (*.jpg, *.jpeg, *.png)|*.jpg;*.jpeg;*.png",
				InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures)
			};

			if (openFileDialog.ShowDialog() == true)
			{
				try
				{
					string imagesDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");
					Directory.CreateDirectory(imagesDir);
					string fileName = $"user_{_currentUser.id_user}{Path.GetExtension(openFileDialog.FileName)}";
					string destPath = Path.Combine(imagesDir, fileName);

					if (File.Exists(destPath))
					{
						File.Delete(destPath);
					}

					File.Copy(openFileDialog.FileName, destPath);

					_currentUser.user_image = fileName;
					_context.SaveChanges();

					var bitmap = new BitmapImage();
					bitmap.BeginInit();
					bitmap.CacheOption = BitmapCacheOption.OnLoad;
					bitmap.CreateOptions = BitmapCreateOptions.IgnoreImageCache;
					bitmap.UriSource = new Uri(destPath);
					bitmap.EndInit();

					UserPhoto.Source = bitmap;

					UserPhoto.Dispatcher.Invoke(() => { }, DispatcherPriority.Render);
				}
				catch (Exception ex)
				{
					MessageBox.Show($"Ошибка при изменении фото: {ex.Message}", "Ошибка",
						MessageBoxButton.OK, MessageBoxImage.Error);
				}
			}
		}

		private void SaveButton_Click(object sender, RoutedEventArgs e)
		{
			try
			{
				if (string.IsNullOrWhiteSpace(LastNameTextBox.Text) || string.IsNullOrWhiteSpace(FirstNameTextBox.Text))
				{
					MessageBox.Show("Фамилия и имя обязательны для заполнения", "Ошибка",
						MessageBoxButton.OK, MessageBoxImage.Warning);
					return;
				}

				_currentUser.last_name = LastNameTextBox.Text.Trim();
				_currentUser.first_name = FirstNameTextBox.Text.Trim();
				_currentUser.middle_name = MiddleNameTextBox.Text.Trim();
				_currentUser.email = EmailTextBox.Text.Trim();
				_currentUser.phone_number = PhoneTextBox.Text.Trim();

				_context.SaveChanges();

				MessageBox.Show("Данные успешно сохранены", "Успех",
					MessageBoxButton.OK, MessageBoxImage.Information);
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Ошибка при сохранении данных: {ex.Message}", "Ошибка",
					MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}

		private void ShowParticipants_Click(object sender, RoutedEventArgs e)
		{
			if (EventsGrid.SelectedItem == null)
			{
				MessageBox.Show("Выберите мероприятие", "Ошибка",
					MessageBoxButton.OK, MessageBoxImage.Warning);
				return;
			}

			dynamic selectedEvent = EventsGrid.SelectedItem;
			var participantsWindow = new EventParticipantsWindow(selectedEvent.id_event);
			participantsWindow.ShowDialog();
		}
		private void ProfileTabButton_Click(object sender, RoutedEventArgs e)
		{
			ProfilePanel.Visibility = Visibility.Visible;
			EventsPanel.Visibility = Visibility.Collapsed;
		}

		private void EventsTabButton_Click(object sender, RoutedEventArgs e)
		{
			ProfilePanel.Visibility = Visibility.Collapsed;
			EventsPanel.Visibility = Visibility.Visible;
		}

		protected override void OnClosed(EventArgs e)
		{
			_context.Dispose();
			base.OnClosed(e);
		}
	}
}