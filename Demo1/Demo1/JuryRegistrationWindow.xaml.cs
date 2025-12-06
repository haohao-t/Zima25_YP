using System;
using System.Data.Entity;
using System.Data.Entity.Validation;
using System.Diagnostics;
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
	public partial class JuryRegistrationWindow : Window
	{
		private DemoEntities _context = DemoEntities.GetContext();
		private string _selectedImagePath;
		private bool _isPasswordVisible = false;
        private Users _editingUser; 
        private bool _isEditMode = false;
        public JuryRegistrationWindow()
        {
            InitializeComponent();
            _context = new DemoEntities();
            LoadData();
            GenerateUserId();
            Title = "Регистрация жюри";
            OkButton.Content = "Добавить";
        }

        public JuryRegistrationWindow(Users userToEdit)
        {
            InitializeComponent();
            _context = new DemoEntities();
            _editingUser = userToEdit;
            LoadData();
            LoadUserData();
            Title = "Редактирование жюри";
            OkButton.Content = "Сохранить";
        }

        private void LoadData()
        {
            try
            {
                GenderComboBox.ItemsSource = _context.Gender.ToList();
                RoleComboBox.ItemsSource = _context.Roles.Where(r => r.role_name == "жюри" || r.role_name == "модератор").ToList();
                DirectionComboBox.ItemsSource = _context.Directions.ToList();
                EventsComboBox.ItemsSource = _context.Events.ToList();

                if (_editingUser == null)
                {
                    GenderComboBox.SelectedIndex = 0;
                    RoleComboBox.SelectedIndex = 0;
                    DirectionComboBox.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadUserData()
        {
            if (_editingUser != null)
            {
                try
                {
                    var fullUser = _context.Users
                        .Include(u => u.Roles)
                        .Include(u => u.Gender)
                        .Include(u => u.Directions)
                        .FirstOrDefault(u => u.id_user == _editingUser.id_user);

                    if (fullUser == null)
                    {
                        MessageBox.Show("Пользователь не найден в базе данных", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        this.Close();
                        return;
                    }

                    IdNumberTextBox.Text = fullUser.id_user.ToString();
                    IdNumberTextBox.IsEnabled = false;

                    FullNameTextBox.Text = $"{fullUser.last_name} {fullUser.first_name} {fullUser.middle_name}".Trim();
                    EmailTextBox.Text = fullUser.email;
                    PhoneTextBox.Text = fullUser.phone_number;

                    if (fullUser.Gender.Any())
                    {
                        var userGender = fullUser.Gender.First();
                        GenderComboBox.SelectedItem = GenderComboBox.ItemsSource.Cast<Gender>()
                            .FirstOrDefault(g => g.id_gender == userGender.id_gender);
                    }

                    if (fullUser.Roles.Any())
                    {
                        var userRole = fullUser.Roles.First();
                        RoleComboBox.SelectedItem = RoleComboBox.ItemsSource.Cast<Roles>()
                            .FirstOrDefault(r => r.id_role == userRole.id_role);
                    }

                    if (fullUser.Directions.Any())
                    {
                        var userDirection = fullUser.Directions.First();
                        DirectionComboBox.SelectedItem = DirectionComboBox.ItemsSource.Cast<Directions>()
                            .FirstOrDefault(d => d.id_direction == userDirection.id_direction);
                    }

                    if (!string.IsNullOrEmpty(fullUser.user_image))
                    {
                        string imagePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", fullUser.user_image);
                        if (File.Exists(imagePath))
                        {
                            try
                            {
                                var bitmap = new BitmapImage();
                                bitmap.BeginInit();
                                bitmap.UriSource = new Uri(imagePath);
                                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                                bitmap.CreateOptions = BitmapCreateOptions.IgnoreImageCache;
                                bitmap.EndInit();
                                UserPhoto.Source = bitmap;
                                _selectedImagePath = imagePath;
                            }
                            catch (Exception ex)
                            {
                                Debug.WriteLine($"Ошибка загрузки изображения: {ex.Message}");
                            }
                        }
                    }

                    PasswordBox.Password = "********";
                    RepeatPasswordBox.Password = "********";
                    PasswordBox.IsEnabled = false;
                    RepeatPasswordBox.IsEnabled = false;
                    PasswordRequirementsText.Visibility = Visibility.Collapsed;
                    PasswordMatchText.Visibility = Visibility.Collapsed;

                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка загрузки данных пользователя: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void GenerateUserId()
        {
            if (_editingUser == null)
            {
                try
                {
                    var lastUser = _context.Users.OrderByDescending(u => u.id_user).FirstOrDefault();
                    int newId = lastUser != null ? lastUser.id_user + 1 : 1;
                    IdNumberTextBox.Text = newId.ToString();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка генерации ID: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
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
                    MessageBox.Show($"Ошибка загрузки изображения: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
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

        private void ValidatePassword()
        {
            if (_editingUser != null)
                return;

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
            if (_editingUser != null)
                return;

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

        private void SaveUserImage()
        {
            try
            {
                if (string.IsNullOrEmpty(_selectedImagePath))
                    return;

                string imagesDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");
                if (!Directory.Exists(imagesDir))
                {
                    Directory.CreateDirectory(imagesDir);
                }

                string fileName = Path.GetFileName(_selectedImagePath);
                string destPath = Path.Combine(imagesDir, fileName);

                if (!File.Exists(destPath) || !Path.GetFullPath(_selectedImagePath).Equals(Path.GetFullPath(destPath), StringComparison.OrdinalIgnoreCase))
                {
                    File.Copy(_selectedImagePath, destPath, true);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения фотографии: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateInput())
                return;

            try
            {
                if (_editingUser == null)
                {
                    CreateNewUser();
                }
                else
                {
                    UpdateExistingUser();
                }

                MessageBox.Show(_editingUser == null ? "Регистрация успешно завершена" : "Данные успешно обновлены",
                    "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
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

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(FullNameTextBox.Text) || FullNameTextBox.Text.Split(' ').Length < 2)
            {
                MessageBox.Show("Введите полное ФИО (минимум фамилию и имя)", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                FullNameTextBox.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(EmailTextBox.Text) || !Regex.IsMatch(EmailTextBox.Text, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                MessageBox.Show("Введите корректный email", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                EmailTextBox.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(PhoneTextBox.Text) || !Regex.IsMatch(PhoneTextBox.Text, @"^\+7\(\d{3}\)-\d{3}-\d{2}-\d{2}$"))
            {
                MessageBox.Show("Введите телефон в формате +7(999)-999-99-99", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                PhoneTextBox.Focus();
                return false;
            }

            if (_editingUser == null)
            {
                if (PasswordBox.Password.Length < 6)
                {
                    MessageBox.Show("Пароль должен содержать не менее 6 символов", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    PasswordBox.Focus();
                    return false;
                }

                if (!Regex.IsMatch(PasswordBox.Password, @"[0-9]"))
                {
                    MessageBox.Show("Пароль должен содержать хотя бы одну цифру", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    PasswordBox.Focus();
                    return false;
                }

                if (!Regex.IsMatch(PasswordBox.Password, @"[!@#$%^&*()_+=\[{\]};:<>|./?,-]"))
                {
                    MessageBox.Show("Пароль должен содержать хотя бы один спецсимвол", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    PasswordBox.Focus();
                    return false;
                }

                if (PasswordBox.Password != RepeatPasswordBox.Password)
                {
                    MessageBox.Show("Пароли не совпадают", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    RepeatPasswordBox.Focus();
                    return false;
                }
            }

            if (RoleComboBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите роль пользователя", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                RoleComboBox.Focus();
                return false;
            }

            return true;
        }

        private void CreateNewUser()
        {
            if (_context.Users.Any(u => u.email == EmailTextBox.Text))
            {
                MessageBox.Show("Пользователь с таким email уже существует", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!string.IsNullOrEmpty(_selectedImagePath))
            {
                SaveUserImage();
            }

            var newUser = new Users
            {
                id_user = int.Parse(IdNumberTextBox.Text),
                last_name = GetLastNameFromFullName(),
                first_name = GetFirstNameFromFullName(),
                middle_name = GetMiddleNameFromFullName(),
                email = EmailTextBox.Text,
                phone_number = PhoneTextBox.Text,
                user_password = PasswordBox.Password,
                user_image = _selectedImagePath != null ? Path.GetFileName(_selectedImagePath) : null,
                date_of_birth = DateTime.Now.AddYears(-20)
            };

            if (GenderComboBox.SelectedItem is Gender selectedGender)
            {
                newUser.Gender.Add(_context.Gender.Find(selectedGender.id_gender));
            }

            if (RoleComboBox.SelectedItem is Roles selectedRole)
            {
                newUser.Roles.Add(_context.Roles.Find(selectedRole.id_role));
            }

            if (DirectionComboBox.SelectedItem is Directions selectedDirection)
            {
                newUser.Directions.Add(_context.Directions.Find(selectedDirection.id_direction));
            }

            if (AttachToEventCheckBox.IsChecked == true && EventsComboBox.SelectedItem is Events selectedEvent)
            {
                var defaultActivity = _context.Activity.FirstOrDefault();
                if (defaultActivity == null)
                {
                    defaultActivity = new Activity
                    {
                        activity1 = "Основная активность"
                    };
                    _context.Activity.Add(defaultActivity);
                    _context.SaveChanges();
                }

                _context.EventJury.Add(new EventJury
                {
                    event_id = selectedEvent.id_event,
                    jury_id = newUser.id_user,
                    activity_id = defaultActivity.id_activity
                });
            }

            _context.Users.Add(newUser);
            _context.SaveChanges();
        }

        private void UpdateExistingUser()
        {
            using (var context = new DemoEntities())
            {
                var userToUpdate = context.Users
                    .Include(u => u.Roles)
                    .Include(u => u.Gender)
                    .Include(u => u.Directions)
                    .FirstOrDefault(u => u.id_user == _editingUser.id_user);

                if (userToUpdate != null)
                {
                    if (context.Users.Any(u => u.email == EmailTextBox.Text && u.id_user != userToUpdate.id_user))
                    {
                        MessageBox.Show("Пользователь с таким email уже существует", "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    userToUpdate.last_name = GetLastNameFromFullName();
                    userToUpdate.first_name = GetFirstNameFromFullName();
                    userToUpdate.middle_name = GetMiddleNameFromFullName();
                    userToUpdate.email = EmailTextBox.Text;
                    userToUpdate.phone_number = PhoneTextBox.Text;

                    if (!string.IsNullOrEmpty(_selectedImagePath))
                    {
                        SaveUserImage();
                        userToUpdate.user_image = Path.GetFileName(_selectedImagePath);
                    }

                    userToUpdate.Roles.Clear();
                    if (RoleComboBox.SelectedItem is Roles selectedRole)
                    {
                        var role = context.Roles.Find(selectedRole.id_role);
                        if (role != null)
                        {
                            userToUpdate.Roles.Add(role);
                        }
                    }

                    userToUpdate.Gender.Clear();
                    if (GenderComboBox.SelectedItem is Gender selectedGender)
                    {
                        var gender = context.Gender.Find(selectedGender.id_gender);
                        if (gender != null)
                        {
                            userToUpdate.Gender.Add(gender);
                        }
                    }

                    userToUpdate.Directions.Clear();
                    if (DirectionComboBox.SelectedItem is Directions selectedDirection)
                    {
                        var direction = context.Directions.Find(selectedDirection.id_direction);
                        if (direction != null)
                        {
                            userToUpdate.Directions.Add(direction);
                        }
                    }

                    context.SaveChanges();
                }
                else
                {
                    MessageBox.Show("Пользователь не найден в базе данных", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private string GetLastNameFromFullName()
        {
            var parts = FullNameTextBox.Text.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            return parts.Length > 0 ? parts[0] : "";
        }

        private string GetFirstNameFromFullName()
        {
            var parts = FullNameTextBox.Text.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            return parts.Length > 1 ? parts[1] : "";
        }

        private string GetMiddleNameFromFullName()
        {
            var parts = FullNameTextBox.Text.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            return parts.Length > 2 ? parts[2] : "";
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }

        private void AttachToEventCheckBox_Checked(object sender, RoutedEventArgs e)
        {
            EventPanel.Visibility = Visibility.Visible;
        }

        private void AttachToEventCheckBox_Unchecked(object sender, RoutedEventArgs e)
        {
            EventPanel.Visibility = Visibility.Collapsed;
        }
    }
}