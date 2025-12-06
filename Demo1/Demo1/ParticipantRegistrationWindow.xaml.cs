using System;
using System.Data.Entity;
using System.Data.Entity.Validation;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using Demo1;
using Microsoft.Win32;

namespace Demo1
{
	public partial class ParticipantRegistrationWindow : Window
	{
		private readonly DemoEntities _context;
		private string _selectedImagePath;
		private bool _isPasswordVisible = false;
		private readonly Users _currentUser;
		private bool _initializationFailed = false;
		private bool _isInitialized = false;

		public ParticipantRegistrationWindow(Users currentUser)
		{
			try
			{
				InitializeComponent();
				_isInitialized = true;

				if (currentUser == null)
					throw new ArgumentNullException(nameof(currentUser));

				_currentUser = currentUser;
				_context = DemoEntities.GetSafeContext();

				BirthDatePicker.DisplayDateStart = new DateTime(1900, 1, 1);
				BirthDatePicker.DisplayDateEnd = DateTime.Now;
				BirthDatePicker.SelectedDate = DateTime.Now.AddYears(-18);

				if (!LoadData())
					throw new InvalidOperationException("Не удалось загрузить необходимые данные");

				GenerateUserId();
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Ошибка инициализации: {ex.Message}", "Ошибка",
					MessageBoxButton.OK, MessageBoxImage.Error);
				_initializationFailed = true;
				this.Close();
			}
		}



		private bool LoadData()
		{
			try
			{
				var genders = _context.Gender?.AsNoTracking().ToList();
				var countries = _context.Countries?.AsNoTracking().ToList();

				if (genders == null || countries == null || !genders.Any() || !countries.Any())
				{
					return false;
				}

				GenderComboBox.ItemsSource = genders;
				CountryComboBox.ItemsSource = countries;

				GenderComboBox.SelectedIndex = 0;
				CountryComboBox.SelectedIndex = 0;

				return true;
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
							  MessageBoxButton.OK, MessageBoxImage.Error);
				return false;
			}
		}

		private void GenerateUserId()
		{
			try
			{
				var lastUser = _context.Users.OrderByDescending(u => u.id_user).FirstOrDefault();
				int newId = lastUser != null ? lastUser.id_user + 1 : 1;
				IdNumberTextBox.Text = newId.ToString();
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Ошибка генерации ID: {ex.Message}", "Ошибка",
					MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}

		private void SelectPhotoButton_Click(object sender, RoutedEventArgs e)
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
					UserPhoto.Source = bitmap;
				}
				catch (Exception ex)
				{
					MessageBox.Show($"Ошибка загрузки изображения: {ex.Message}", "Ошибка",
						MessageBoxButton.OK, MessageBoxImage.Error);
				}
			}
		}

		private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
		{
			ValidatePassword();
		}

		private void RepeatPasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
		{
			ValidatePasswordMatch();
		}

		private void ShowPasswordCheckBox_Checked(object sender, RoutedEventArgs e)
		{
			_isPasswordVisible = true;
			TogglePasswordVisibility();
		}

		private void ShowPasswordCheckBox_Unchecked(object sender, RoutedEventArgs e)
		{
			_isPasswordVisible = false;
			TogglePasswordVisibility();
		}

		private void TogglePasswordVisibility()
		{
			ValidatePassword();
			ValidatePasswordMatch();
		}

		private void ValidatePassword()
		{
			string password = PasswordBox.Password;
			var sb = new StringBuilder();

			if (password.Length < 6)
				sb.AppendLine("• Не менее 6 символов");
			if (!password.Any(char.IsUpper) || !password.Any(char.IsLower))
				sb.AppendLine("• Заглавные и строчные буквы");
			if (!Regex.IsMatch(password, @"[0-9]"))
				sb.AppendLine("• Не менее одной цифры");
			if (!Regex.IsMatch(password, @"[!@#$%^&*()_+=\[{\]};:<>|./?,-]"))
				sb.AppendLine("• Не менее одного спецсимвола");

			PasswordRequirementsText.Text = sb.ToString();
			ValidatePasswordMatch();
		}

		private void ValidatePasswordMatch()
		{
			if (PasswordBox.Password != RepeatPasswordBox.Password)
			{
				PasswordMatchText.Text = "Пароли не совпадают";
				PasswordMatchText.Foreground = System.Windows.Media.Brushes.Red;
			}
			else if (!string.IsNullOrEmpty(PasswordBox.Password))
			{
				PasswordMatchText.Text = "Пароли совпадают";
				PasswordMatchText.Foreground = System.Windows.Media.Brushes.Green;
			}
			else
			{
				PasswordMatchText.Text = string.Empty;
			}
		}

		private void EmailTextBox_TextChanged(object sender, TextChangedEventArgs e)
		{
			EmailValidationText.Text = IsValidEmail(EmailTextBox.Text)
				? string.Empty
				: "Некорректный email";
		}

		private void PhoneTextBox_TextChanged(object sender, TextChangedEventArgs e)
		{
			if (!_isInitialized) return;

			PhoneValidationText.Text = IsValidPhone(PhoneTextBox.Text)
				? string.Empty
				: "Формат: +7(999)-999-99-99";
		}





		private void OkButton_Click(object sender, RoutedEventArgs e)
		{
			if (!ValidateInput())
				return;

			try
			{
				if (_context.Users.Any(u => u.email == EmailTextBox.Text))
				{
					MessageBox.Show("Пользователь с таким email уже существует", "Ошибка",
						MessageBoxButton.OK, MessageBoxImage.Warning);
					return;
				}

				var nameParts = FullNameTextBox.Text.Split(new[] { ' ' }, 3, StringSplitOptions.RemoveEmptyEntries);
				if (nameParts.Length < 2)
				{
					MessageBox.Show("Введите фамилию и имя (минимум 2 слова)", "Ошибка",
						MessageBoxButton.OK, MessageBoxImage.Warning);
					return;
				}

				var newUser = new Users
				{
					id_user = int.Parse(IdNumberTextBox.Text),
					last_name = nameParts[0],
					first_name = nameParts[1],
					middle_name = nameParts.Length > 2 ? nameParts[2] : null,
					email = EmailTextBox.Text,
					phone_number = PhoneTextBox.Text,
					user_password = PasswordBox.Password,
					user_image = _selectedImagePath != null ? Path.GetFileName(_selectedImagePath) : null,
					date_of_birth = BirthDatePicker.SelectedDate ?? DateTime.Now.AddYears(-18),
					country_id = (CountryComboBox.SelectedItem as Countries)?.id_country ?? 1
				};

				if (GenderComboBox.SelectedItem is Gender selectedGender)
				{
					newUser.Gender.Add(_context.Gender.Find(selectedGender.id_gender));
				}

				var participantRole = _context.Roles.FirstOrDefault(r => r.role_name == "участник");
				if (participantRole != null)
				{
					newUser.Roles.Add(participantRole);
				}

				_context.Users.Add(newUser);
				_context.SaveChanges();

				if (!string.IsNullOrEmpty(_selectedImagePath))
				{
					SaveUserImage();
				}

				MessageBox.Show("Участник успешно зарегистрирован", "Успех",
					MessageBoxButton.OK, MessageBoxImage.Information);
				this.DialogResult = true;
				this.Close();
			}
			catch (DbEntityValidationException ex)
			{
				var errorMessages = ex.EntityValidationErrors
					.SelectMany(x => x.ValidationErrors)
					.Select(x => x.ErrorMessage);
				string fullErrorMessage = string.Join("\n", errorMessages);
				MessageBox.Show($"Ошибки валидации:\n{fullErrorMessage}", "Ошибка",
					MessageBoxButton.OK, MessageBoxImage.Error);
			}
			catch (Exception ex)
			{
				string errorMessage = $"Ошибка при сохранении: {ex.Message}";
				if (ex.InnerException != null)
				{
					errorMessage += $"\nВнутренняя ошибка: {ex.InnerException.Message}";
				}
				MessageBox.Show(errorMessage, "Ошибка",
					MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}

		private void SaveUserImage()
		{
			try
			{
				string imagesDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");
				if (!Directory.Exists(imagesDir))
				{
					Directory.CreateDirectory(imagesDir);
				}

				string destPath = Path.Combine(imagesDir, Path.GetFileName(_selectedImagePath));
				if (!File.Exists(destPath))
				{
					File.Copy(_selectedImagePath, destPath);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Ошибка сохранения фотографии: {ex.Message}", "Ошибка",
					MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}

		private bool ValidateInput()
		{
			if (string.IsNullOrWhiteSpace(FullNameTextBox.Text) || FullNameTextBox.Text.Split(' ').Length < 2)
			{
				MessageBox.Show("Введите полное ФИО (минимум фамилию и имя)", "Ошибка",
					MessageBoxButton.OK, MessageBoxImage.Warning);
				return false;
			}

			if (string.IsNullOrWhiteSpace(EmailTextBox.Text) || !IsValidEmail(EmailTextBox.Text))
			{
				MessageBox.Show("Введите корректный email", "Ошибка",
					MessageBoxButton.OK, MessageBoxImage.Warning);
				return false;
			}

			if (string.IsNullOrWhiteSpace(PhoneTextBox.Text) || !IsValidPhone(PhoneTextBox.Text))
			{
				MessageBox.Show("Введите телефон в формате +7(999)-999-99-99", "Ошибка",
					MessageBoxButton.OK, MessageBoxImage.Warning);
				return false;
			}

			if (BirthDatePicker.SelectedDate == null || BirthDatePicker.SelectedDate > DateTime.Now)
			{
				MessageBox.Show("Введите корректную дату рождения", "Ошибка",
					MessageBoxButton.OK, MessageBoxImage.Warning);
				return false;
			}

			if (PasswordBox.Password.Length < 6)
			{
				MessageBox.Show("Пароль должен содержать не менее 6 символов", "Ошибка",
					MessageBoxButton.OK, MessageBoxImage.Warning);
				return false;
			}

			if (!Regex.IsMatch(PasswordBox.Password, @"[0-9]"))
			{
				MessageBox.Show("Пароль должен содержать хотя бы одну цифру", "Ошибка",
					MessageBoxButton.OK, MessageBoxImage.Warning);
				return false;
			}

			if (!Regex.IsMatch(PasswordBox.Password, @"[!@#$%^&*()_+=\[{\]};:<>|./?,-]"))
			{
				MessageBox.Show("Пароль должен содержать хотя бы один спецсимвол", "Ошибка",
					MessageBoxButton.OK, MessageBoxImage.Warning);
				return false;
			}

			if (PasswordBox.Password != RepeatPasswordBox.Password)
			{
				MessageBox.Show("Пароли не совпадают", "Ошибка",
					MessageBoxButton.OK, MessageBoxImage.Warning);
				return false;
			}

			return true;
		}

		private static bool IsValidEmail(string email)
		{
			return Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
		}

		private static bool IsValidPhone(string phone)
		{
			if (string.IsNullOrEmpty(phone))
				return false;

			return Regex.IsMatch(phone, @"^\+7\(\d{3}\)-\d{3}-\d{2}-\d{2}$");
		}


		private void CancelButton_Click(object sender, RoutedEventArgs e)
		{
			this.DialogResult = false;
			this.Close();
		}
	}
}