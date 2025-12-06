using Demo1;
using System;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media.Imaging;

namespace Demo1
{
	public partial class ModeratorWindow : Window
	{
		private Users _currentUser;
		private DemoEntities _context;

		public ModeratorWindow(Users user)
		{
			InitializeComponent();
			_currentUser = user;
			_context = new DemoEntities();

			LoadUserData();
			LoadMyEvents();
			LoadAvailableEvents();
		}
		private void MyEventsTabButton_Click(object sender, RoutedEventArgs e)
		{
			MyEventsPanel.Visibility = Visibility.Visible;
			AvailableEventsPanel.Visibility = Visibility.Collapsed;
		}

		private void AvailableEventsTabButton_Click(object sender, RoutedEventArgs e)
		{
			MyEventsPanel.Visibility = Visibility.Collapsed;
			AvailableEventsPanel.Visibility = Visibility.Visible;
		}

		private void LoadUserData()
		{
			UserNameText.Text = $"{_currentUser.last_name} {_currentUser.first_name}";

			if (!string.IsNullOrEmpty(_currentUser.user_image))
			{
				string imagePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", _currentUser.user_image);
				if (System.IO.File.Exists(imagePath))
				{
					UserPhoto.Source = new BitmapImage(new Uri(imagePath));
				}
			}
		}

		private void LoadMyEvents()
		{
			try
			{
				_context.EventJury
					.Where(em => em.jury_id == _currentUser.id_user)
					.Include(em => em.Events)
					.Include(em => em.Activity)
					.Load();

				MyEventsGrid.ItemsSource = _context.EventJury.Local
					.Where(em => em.jury_id == _currentUser.id_user)
					.ToList();
			}
			catch (Exception ex)
			{
				StatusText.Text = $"Ошибка загрузки мероприятий: {ex.Message}";
			}
		}

		private void LoadAvailableEvents()
		{
			try
			{
				var registeredEvents = _context.EventJury
					.Where(em => em.jury_id == _currentUser.id_user)
					.Select(em => em.event_id)
					.ToList();

				_context.Events
					.Where(e => !registeredEvents.Contains(e.id_event) && e.date_event >= DateTime.Today)
					.Load();

				AvailableEventsGrid.ItemsSource = _context.Events.Local
					.Where(e => !registeredEvents.Contains(e.id_event) && e.date_event >= DateTime.Today)
					.ToList();
			}
			catch (Exception ex)
			{
				StatusText.Text = $"Ошибка загрузки доступных мероприятий: {ex.Message}";
			}
		}

		private void RegisterToEvent_Click(object sender, RoutedEventArgs e)
		{
			if (((Button)sender).Tag is int eventId)
			{
				try
				{
					bool alreadyRegistered = _context.EventJury.Any(ej => ej.event_id == eventId && ej.jury_id == _currentUser.id_user);
					if (alreadyRegistered)
					{
						MessageBox.Show("Вы уже зарегистрированы на это мероприятие.", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
						return;
					}

					var defaultActivity = _context.Activity.FirstOrDefault();
					if (defaultActivity == null)
					{
						MessageBox.Show("Не найдена активность для регистрации.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
						return;
					}

					var newRegistration = new EventJury
					{
						event_id = eventId,
						jury_id = _currentUser.id_user,
						activity_id = defaultActivity.id_activity
					};

					_context.EventJury.Add(newRegistration);
					_context.SaveChanges();

					LoadMyEvents();
					LoadAvailableEvents();


					StatusText.Text = "Вы успешно зарегистрировались на мероприятие.";
				}
				catch (Exception ex)
				{
					MessageBox.Show($"Ошибка при регистрации: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
				}
			}
		}



		private void UnregisterFromEvent_Click(object sender, RoutedEventArgs e)
		{
			if (((Button)sender).Tag is EventJury registration)
			{
				if (MessageBox.Show("Вы уверены, что хотите отменить регистрацию на это мероприятие?",
					"Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
				{
					try
					{
						var regToRemove = _context.EventJury
							.FirstOrDefault(ej => ej.event_id == registration.event_id
											   && ej.jury_id == registration.jury_id
											   && ej.activity_id == registration.activity_id);

						if (regToRemove != null)
						{
							_context.EventJury.Remove(regToRemove);
							_context.SaveChanges();

							LoadMyEvents();
							LoadAvailableEvents();

							StatusText.Text = "Регистрация отменена";
						}
					}
					catch (Exception ex)
					{
						MessageBox.Show($"Ошибка при отмене регистрации: {ex.Message}", "Ошибка");
					}
				}
			}
		}


		private void ExitButton_Click(object sender, RoutedEventArgs e)
		{
			Application.Current.Shutdown();
		}

		public class NullToDashConverter : IMultiValueConverter
		{
			public object Convert(object[] values, Type targetType, object parameter, System.Globalization.CultureInfo culture)
			{
				return string.IsNullOrWhiteSpace(values[0]?.ToString()) ? "-" : values[0].ToString();
			}

			public object[] ConvertBack(object value, Type[] targetTypes, object parameter, System.Globalization.CultureInfo culture)
			{
				throw new NotImplementedException();
			}
		}
	}
}
