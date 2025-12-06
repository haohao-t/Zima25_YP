using Demo1;
using System;
using System.Data.Entity;
using System.Linq;
using System.Windows;

namespace Demo1
{
	public partial class AddEventWindow : Window
	{
		private Users _currentUser;
		private DemoEntities _context = DemoEntities.GetContext();

		public AddEventWindow(Users currentUser)
		{
			InitializeComponent();
			_currentUser = currentUser;
			LoadComboBoxData();
		}

		private void LoadComboBoxData()
		{
			try
			{
				_context.TypesOfEvent.Load();
				_context.Directions.Load();
				_context.Cities.Load();

				EventTypeComboBox.ItemsSource = _context.TypesOfEvent.Local;
				DirectionComboBox.ItemsSource = _context.Directions.Local;
				CityComboBox.ItemsSource = _context.Cities.Local;

				EventTypeComboBox.SelectedIndex = 0;
				DirectionComboBox.SelectedIndex = 0;
				CityComboBox.SelectedIndex = 0;
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
					MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}

		private void SaveButton_Click(object sender, RoutedEventArgs e)
		{
			if (string.IsNullOrWhiteSpace(EventNameTextBox.Text))
			{
				MessageBox.Show("Введите название мероприятия", "Ошибка",
					MessageBoxButton.OK, MessageBoxImage.Warning);
				return;
			}

			if (EventDatePicker.SelectedDate == null)
			{
				MessageBox.Show("Выберите дату мероприятия", "Ошибка",
					MessageBoxButton.OK, MessageBoxImage.Warning);
				return;
			}

			if (!int.TryParse(DayDurationTextBox.Text, out int days) || days <= 0)
			{
				MessageBox.Show("Введите корректное количество дней", "Ошибка",
					MessageBoxButton.OK, MessageBoxImage.Warning);
				return;
			}

			if (EventTypeComboBox.SelectedItem == null)
			{
				MessageBox.Show("Выберите тип мероприятия", "Ошибка",
					MessageBoxButton.OK, MessageBoxImage.Warning);
				return;
			}

			if (DirectionComboBox.SelectedItem == null)
			{
				MessageBox.Show("Выберите направление", "Ошибка",
					MessageBoxButton.OK, MessageBoxImage.Warning);
				return;
			}

			if (CityComboBox.SelectedItem == null)
			{
				MessageBox.Show("Выберите город", "Ошибка",
					MessageBoxButton.OK, MessageBoxImage.Warning);
				return;
			}

			try
			{
				var selectedType = (TypesOfEvent)EventTypeComboBox.SelectedItem;
				var selectedDirection = (Directions)DirectionComboBox.SelectedItem;
				var selectedCity = (Cities)CityComboBox.SelectedItem;

				var newEvent = new Events
				{
					events_name = EventNameTextBox.Text,
					date_event = EventDatePicker.SelectedDate.Value,
					day = days,
					user_id = _currentUser.id_user
				};

				newEvent.Cities.Add(selectedCity);

				_context.Events.Add(newEvent);
				_context.SaveChanges();

				var eventTypeDirection = new EventTypeDirection
				{
					event_id = newEvent.id_event,
					type_id = selectedType.id_type,
					direction_id = selectedDirection.id_direction
				};

				_context.EventTypeDirection.Add(eventTypeDirection);
				_context.SaveChanges();

				this.DialogResult = true;
				this.Close();
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка",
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