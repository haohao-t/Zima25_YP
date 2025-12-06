using System;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media.Imaging;
using Demo1;
using Microsoft.Win32;

namespace Demo1
{
	public partial class ProfileWindow : Window
	{
		private Users _currentUser;
		private DemoEntities _context;
		private string _selectedImagePath;

		public ProfileWindow(Users currentUser)
		{
			InitializeComponent();
			_context = DemoEntities.GetContext();
			 
			_currentUser = _context.Users
				.Include(u => u.Countries)
				.Include(u => u.Gender)
				.FirstOrDefault(u => u.id_user == currentUser.id_user);

			if (_currentUser == null)
			{
				MessageBox.Show("Пользователь не найден", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
				Close();
				return;
			}

			LoadGenders();
			 
			DataContext = _currentUser;

			GenderComboBox.SelectedItem = _currentUser.Gender.FirstOrDefault();
			 
			LoadUserImage();
		}


		private void LoadGenders()
		{
			try
			{
				_context.Gender.Load();
				GenderComboBox.ItemsSource = _context.Gender.Local.ToList();
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Ошибка загрузки полов: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}

		private void LoadUserImage()
		{
			if (!string.IsNullOrEmpty(_currentUser.user_image))
			{
				string imagePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", _currentUser.user_image);
				if (File.Exists(imagePath))
				{
					try
					{
						var bitmap = new BitmapImage();
						bitmap.BeginInit();
						bitmap.UriSource = new Uri(imagePath);
						bitmap.CacheOption = BitmapCacheOption.OnLoad;
						bitmap.EndInit();
						ProfileImage.Source = bitmap;
					}
					catch (Exception ex)
					{
						MessageBox.Show($"Ошибка загрузки изображения: {ex.Message}", "Ошибка",
							MessageBoxButton.OK, MessageBoxImage.Error);
						SetDefaultImage();
					}
				}
				else
				{
					SetDefaultImage();
				}
			}
			else
			{
				SetDefaultImage();
			}
		}

		private void SetDefaultImage()
		{
			try
			{
				ProfileImage.Source = new BitmapImage(new Uri("pack://application:,,,/Resources/default_user.jpg"));
			}
			catch
			{
				ProfileImage.Source = null;
			}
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
				_selectedImagePath = openFileDialog.FileName;
				try
				{
					var bitmap = new BitmapImage(new Uri(_selectedImagePath));
					ProfileImage.Source = bitmap;
				}
				catch (Exception ex)
				{
					MessageBox.Show($"Ошибка загрузки изображения: {ex.Message}", "Ошибка",
						MessageBoxButton.OK, MessageBoxImage.Error);
				}
			}
		}

		private void SaveButton_Click(object sender, RoutedEventArgs e)
		{
			try
			{ 
				if (string.IsNullOrWhiteSpace(LastNameTextBox.Text) ||
					string.IsNullOrWhiteSpace(FirstNameTextBox.Text) ||
					string.IsNullOrWhiteSpace(EmailTextBox.Text))
				{
					MessageBox.Show("Пожалуйста, заполните все обязательные поля (Фамилия, Имя, Email)", "Ошибка",
						MessageBoxButton.OK, MessageBoxImage.Warning);
					return;
				}
				 
				if (!string.IsNullOrEmpty(_selectedImagePath))
				{
					string imagesDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");
					if (!Directory.Exists(imagesDir))
					{
						Directory.CreateDirectory(imagesDir);
					}

					string destPath = Path.Combine(imagesDir, Path.GetFileName(_selectedImagePath));
					File.Copy(_selectedImagePath, destPath, true);
					_currentUser.user_image = Path.GetFileName(_selectedImagePath);
				}
				 
				_currentUser.last_name = LastNameTextBox.Text;
				_currentUser.first_name = FirstNameTextBox.Text;
				_currentUser.middle_name = MiddleNameTextBox.Text;
				_currentUser.email = EmailTextBox.Text;
				_currentUser.phone_number = PhoneTextBox.Text;
				 
				_currentUser.Gender.Clear();
				if (GenderComboBox.SelectedItem is Gender selectedGender)
				{
					_currentUser.Gender.Add(selectedGender);
				}
				 
				_context.Entry(_currentUser).State = EntityState.Modified;
				 
				_context.SaveChanges();

				MessageBox.Show("Данные профиля успешно сохранены", "Успех",
					MessageBoxButton.OK, MessageBoxImage.Information);

				this.DialogResult = true;
				this.Close();
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Ошибка при сохранении данных: {ex.Message}", "Ошибка",
					MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}

		private void CancelButton_Click(object sender, RoutedEventArgs e)
		{
			this.DialogResult = false;
			this.Close();
		}
	}
}
