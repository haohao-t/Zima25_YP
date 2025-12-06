using Demo1;
using System;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Demo1
{
	public partial class EventWindow : Window
	{
		private Users _currentUser;
		private DemoEntities _context = DemoEntities.GetContext();

		public EventWindow(Users currentUser)
		{
			InitializeComponent();
			_currentUser = currentUser;
			LoadEventsData();
		}

		private void LoadEventsData()
		{
			try
			{
				_context.Events
					.Include(e => e.Users)
					.Include(e => e.Cities)
					.Include(e => e.EventActivity)
					.Include(e => e.EventTypeDirection.Select(etd => etd.TypesOfEvent))
					.Include(e => e.EventTypeDirection.Select(etd => etd.Directions))
					.Load();

				var eventsData = _context.Events.Local
					.Select(e => new
					{
						e.id_event,
						e.events_name,
						e.date_event,
						e.day,
						e.EventActivity,
						e.Cities,
						FirstTypeName = e.EventTypeDirection.Select(etd => etd.TypesOfEvent.name_type).FirstOrDefault(),
						FirstDirectionName = e.EventTypeDirection.Select(etd => etd.Directions.direction_name).FirstOrDefault()
					})
					.ToList();

				EventsItemsControl.ItemsSource = eventsData;
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
					MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}

		private void BackButton_Click(object sender, RoutedEventArgs e)
		{
			var organizerWindow = new OrganizerWindow(_currentUser);
			organizerWindow.Show();
			this.Close();
		}

		private void AddEventButton_Click(object sender, RoutedEventArgs e)
		{
			var addEventWindow = new AddEventWindow(_currentUser);
			if (addEventWindow.ShowDialog() == true)
			{
				_context = DemoEntities.GetContext();
				LoadEventsData();
			}
		}

		private void DeleteEventButton_Click(object sender, RoutedEventArgs e)
		{
			if (MessageBox.Show("Вы уверены, что хотите удалить это мероприятие?",
				"Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
			{
				try
				{
					int eventId = (int)((Button)sender).Tag;
					var eventToDelete = _context.Events.Find(eventId);

					if (eventToDelete != null)
					{
						_context.EventActivity.RemoveRange(eventToDelete.EventActivity);
						_context.EventJury.RemoveRange(eventToDelete.EventJury);
						_context.EventTypeDirection.RemoveRange(eventToDelete.EventTypeDirection);

						_context.Events.Remove(eventToDelete);
						_context.SaveChanges();
						LoadEventsData();
					}
				}
				catch (Exception ex)
				{
					MessageBox.Show($"Ошибка при удалении: {ex.Message}\n{ex.InnerException?.Message}", "Ошибка",
						MessageBoxButton.OK, MessageBoxImage.Error);
				}
			}
		}
	}
}
