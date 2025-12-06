using Demo1;
using System;
using System.Data.Entity;
using System.Data.Entity.Validation;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace Demo1
{
    public partial class JuryTabWindow : Window
    {
        private Users _currentUser;
        private DemoEntities _context = DemoEntities.GetContext();

        public JuryTabWindow(Users currentUser)
        {
            InitializeComponent();
            _currentUser = currentUser;
            LoadJuryData();
        }

        private void LoadJuryData()
        {
            try
            {
                _context.Users
                    .Where(u => u.Roles.Any(r => r.role_name == "жюри"))
                    .Load();

                JuryDataGrid.ItemsSource = _context.Users.Local
                    .Where(u => u.Roles.Any(r => r.role_name == "жюри"))
                    .Select(u => new
                    {
                        u.id_user,
                        FullName = $"{u.last_name} {u.first_name} {u.middle_name}",
                        u.email,
                        u.phone_number,
                        _user_image = LoadUserImage(u.user_image)
                    })
                    .ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private BitmapImage LoadUserImage(string imagePath)
        {
            if (string.IsNullOrEmpty(imagePath))
                return null;

            try
            {
                string fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", imagePath);

                if (!File.Exists(fullPath))
                {
                    fullPath = Path.Combine(Directory.GetCurrentDirectory(), "Images", imagePath);
                    if (!File.Exists(fullPath)) return null;
                }

                var bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.UriSource = new Uri(fullPath);
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.CreateOptions = BitmapCreateOptions.IgnoreImageCache;
                bitmap.EndInit();
                return bitmap;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Ошибка загрузки изображения: {ex.Message}");
                return null;
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            var organizerWindow = new OrganizerWindow(_currentUser);
            organizerWindow.Show();
            this.Close();
        }

        private void AddJuryButton_Click(object sender, RoutedEventArgs e)
        {
            var registrationWindow = new JuryRegistrationWindow();
            if (registrationWindow.ShowDialog() == true)
            {
                RefreshJuryData();

            }
        }

        private void DeleteJuryButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is int userId)
            {
                var result = MessageBox.Show("Вы уверены, что хотите удалить этого жюри?\nВсе связанные данные также будут удалены.",
                    "Подтверждение удаления",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        using (var context = new DemoEntities())
                        {
                            var userToDelete = context.Users
                                .Include(u => u.Roles)
                                .Include(u => u.Gender)
                                .Include(u => u.Directions)
                                .Include(u => u.Countries)
                                .Include(u => u.EventJury)
                                .Include(u => u.EventActivity)
                                .Include(u => u.Events)
                                .Include(u => u.Events1)
                                .FirstOrDefault(u => u.id_user == userId);

                            if (userToDelete != null)
                            {
                                var eventJuryEntries = context.EventJury.Where(ej => ej.jury_id == userId).ToList();
                                context.EventJury.RemoveRange(eventJuryEntries);

                                var eventActivityEntries = context.EventActivity.Where(ea => ea.moderator_id == userId).ToList();
                                context.EventActivity.RemoveRange(eventActivityEntries);

                                var eventsCreatedByUser = context.Events.Where(ev => ev.user_id == userId).ToList();
                                foreach (var eventItem in eventsCreatedByUser)
                                {

                                    var eventJuryForEvent = context.EventJury.Where(ej => ej.event_id == eventItem.id_event).ToList();
                                    context.EventJury.RemoveRange(eventJuryForEvent);

                                    var eventActivityForEvent = context.EventActivity.Where(ea => ea.event_id == eventItem.id_event).ToList();
                                    context.EventActivity.RemoveRange(eventActivityForEvent);

                                    var eventTypeDirectionForEvent = context.EventTypeDirection.Where(etd => etd.event_id == eventItem.id_event).ToList();
                                    context.EventTypeDirection.RemoveRange(eventTypeDirectionForEvent);

                                    eventItem.Cities.Clear();

                                    eventItem.Users1.Clear();

                                    context.Events.Remove(eventItem);
                                }

                                userToDelete.Roles.Clear();
                                userToDelete.Gender.Clear();
                                userToDelete.Directions.Clear();

                                userToDelete.Events1.Clear();

                                if (!string.IsNullOrEmpty(userToDelete.user_image))
                                {
                                    try
                                    {
                                        string imagePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", userToDelete.user_image);
                                        if (File.Exists(imagePath))
                                        {
                                            File.Delete(imagePath);
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        Debug.WriteLine($"Ошибка удаления файла изображения: {ex.Message}");
                                    }
                                }

                                context.Users.Remove(userToDelete);

                                context.SaveChanges();

                                MessageBox.Show("Жюри успешно удален", "Успех",
                                    MessageBoxButton.OK, MessageBoxImage.Information);

                                RefreshJuryData();
                            }
                            else
                            {
                                MessageBox.Show("Пользователь не найден", "Ошибка",
                                    MessageBoxButton.OK, MessageBoxImage.Error);
                            }
                        }
                    }
                    catch (DbEntityValidationException ex)
                    {
                        var errorMessages = ex.EntityValidationErrors
                            .SelectMany(x => x.ValidationErrors)
                            .Select(x => x.ErrorMessage);
                        string fullErrorMessage = string.Join("\n", errorMessages);
                        MessageBox.Show($"Ошибки валидации при удалении:\n{fullErrorMessage}", "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                    catch (Exception ex)
                    {
                        string errorMessage = $"Ошибка при удалении: {ex.Message}";

                        if (ex.InnerException != null)
                        {
                            errorMessage += $"\nВнутренняя ошибка: {ex.InnerException.Message}";

                            if (ex.InnerException.InnerException != null)
                            {
                                errorMessage += $"\nДетали: {ex.InnerException.InnerException.Message}";
                            }
                        }

                        MessageBox.Show(errorMessage, "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Error);

                        Debug.WriteLine($"Ошибка удаления пользователя {userId}: {ex}");
                        if (ex.InnerException != null)
                        {
                            Debug.WriteLine($"Inner exception: {ex.InnerException}");
                        }
                    }
                }
            }
        }
        private void JuryDataGrid_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (JuryDataGrid.SelectedItem != null)
            {
                var selectedJury = JuryDataGrid.SelectedItem;
                var idProperty = selectedJury.GetType().GetProperty("id_user");

                if (idProperty != null)
                {
                    int userId = (int)idProperty.GetValue(selectedJury);

                    try
                    {
                        using (var context = new DemoEntities())
                        {
                            var userToEdit = context.Users
                                .Include(u => u.Roles)
                                .Include(u => u.Gender)
                                .Include(u => u.Directions)
                                .FirstOrDefault(u => u.id_user == userId);

                            if (userToEdit != null)
                            {
                                var editWindow = new JuryRegistrationWindow(userToEdit);
                                if (editWindow.ShowDialog() == true)
                                {
                                    RefreshJuryData();
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при открытии формы редактирования: {ex.Message}", "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }

        }
        private void RefreshJuryData()
        {
            try
            { 
                _context?.Dispose();
                _context = new DemoEntities();
                 
                JuryDataGrid.ItemsSource = null;
                 
                LoadJuryData();
                 
                JuryDataGrid.UpdateLayout();
                JuryDataGrid.Items.Refresh();
                 
                JuryDataGrid.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка обновления данных: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

}