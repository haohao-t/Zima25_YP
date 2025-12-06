using Demo1;
using System;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace Demo1
{
	public partial class ParticipantTabWindow : Window
	{
		private Users _currentUser;
		private DemoEntities _context;

		public ParticipantTabWindow(Users currentUser)
		{
			InitializeComponent();

			if (currentUser == null)
			{
				MessageBox.Show("Ошибка: пользователь не определен");
				this.Close();
				return;
			}

			_currentUser = currentUser;
			_context = new DemoEntities();
			LoadParticipantsData();
		}


		private void LoadParticipantsData()
		{
			try
			{
				_context.Users
					.Include(u => u.Roles)
					.Include(u => u.Gender)
					.Include(u => u.Countries)
					.Load();

				ParticipantsDataGrid.ItemsSource = _context.Users.Local
					.Where(u => u.Roles.Any(r => r.role_name == "участник"))
					.Select(u => new
					{
						u.id_user,
						u.last_name,
						u.first_name,
						u.middle_name,
						u.email,
						u.phone_number,
						country = u.Countries?.name_country,
						u.user_password,
						_user_image = LoadUserImage(u.user_image)
					})
					.ToList();
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}

		private BitmapImage LoadUserImage(string imagePath)
		{
			try
			{
				if (string.IsNullOrWhiteSpace(imagePath)) return null;

				string fullPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", imagePath);
				if (!System.IO.File.Exists(fullPath)) return null;

				var bitmap = new BitmapImage();
				bitmap.BeginInit();
				bitmap.UriSource = new Uri(fullPath);
				bitmap.CacheOption = BitmapCacheOption.OnLoad;
				bitmap.EndInit();
				return bitmap;
			}
			catch
			{
				return null;
			}
		}

		private void AddParticipantButton_Click(object sender, RoutedEventArgs e)
		{
			try
			{
				var registrationWindow = new ParticipantRegistrationWindow(_currentUser);
				registrationWindow.Owner = this;
				registrationWindow.WindowStartupLocation = WindowStartupLocation.CenterOwner;

				bool? result = registrationWindow.ShowDialog();

				if (result == true)
				{
					_context.Dispose();
					_context = DemoEntities.GetContext();
					LoadParticipantsData();
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Ошибка при открытии окна регистрации:\n{ex.Message}",
								"Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}



		private void BackButton_Click(object sender, RoutedEventArgs e)
		{
			var organizerWindow = new OrganizerWindow(_currentUser);
			organizerWindow.Show();
			this.Close();
		}

		private void DeleteParticipantButton_Click(object sender, RoutedEventArgs e)
		{
			if (MessageBox.Show("Вы уверены, что хотите удалить этого участника?", "Подтверждение",
				MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
			{
				try
				{
					int userId = (int)((Button)sender).Tag;
					var userToDelete = _context.Users.Find(userId);

					if (userToDelete != null)
					{
						_context.Users.Remove(userToDelete);
						_context.SaveChanges();
						LoadParticipantsData();
					}
				}
				catch (Exception ex)
				{
					MessageBox.Show($"Ошибка при удалении: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
				}
			}
		}
	}
}
