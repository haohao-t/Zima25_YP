using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.IO;
using System.Net;

namespace Demo1
{
	public partial class MainWindow : Window
	{
		public MainWindow()
		{
			InitializeComponent();
			LoadData();
		}

		private void LoadData()
		{
			try
			{
				using (var context = new DemoEntities())
				{
					DirectionFilter.ItemsSource = context.Directions.ToList();
					DirectionFilter.SelectedIndex = 0;

					LoadEvents();
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Ошибка при загрузке данных: {ex.Message}");
			}
		}

		private void LoadEvents()
		{
			try
			{
				using (var context = new DemoEntities())
				{
					var eventsFromDb = context.Events
						.Select(ev => new
						{
							ev.id_event,
							ev.events_name,
							EventType = ev.EventTypeDirection.Select(etd => etd.TypesOfEvent.name_type).FirstOrDefault(),
							Direction = ev.EventTypeDirection.Select(etd => etd.Directions.direction_name).FirstOrDefault(),
							City = ev.Cities.Select(c => c.name_city).FirstOrDefault(),
							ev.date_event
						})
						.OrderBy(x => x.date_event)
						.ToList();

					var events = eventsFromDb.Select(ev => new EventViewModel
					{
						id_event = ev.id_event,
						events_name = ev.events_name,
						event_type = ev.EventType,
						direction = ev.Direction,
						city = ev.City,
						date_event = ev.date_event,
						ImagePath = GetImagePath(ev.id_event)
					}).ToList();

					EventsItemsControl.ItemsSource = events;
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Ошибка при загрузке мероприятий: {ex.Message}");
			}
		}

		private string GetImagePath(int eventId)
		{
			string imageName = $"{eventId}.jpg";
			string imagePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", imageName);

			return File.Exists(imagePath) ? imagePath : null;
		}

		private void ApplyFilters_Click(object sender, RoutedEventArgs e)
		{
			try
			{
				using (var context = new DemoEntities())
				{
					var query = context.Events.AsQueryable();

					if (DirectionFilter.SelectedItem is Directions selectedDirection)
					{
						query = query.Where(ev =>
							ev.EventTypeDirection.Any(etd =>
								etd.direction_id == selectedDirection.id_direction));
					}

					if (DateFilter.SelectedDate.HasValue)
					{
						DateTime selectedDate = DateFilter.SelectedDate.Value;
						query = query.Where(ev => ev.date_event.HasValue &&
											  ev.date_event.Value.Year == selectedDate.Year &&
											  ev.date_event.Value.Month == selectedDate.Month &&
											  ev.date_event.Value.Day == selectedDate.Day);
					}

					var filteredEventsFromDb = query
						.Select(ev => new
						{
							ev.id_event,
							ev.events_name,
							EventType = ev.EventTypeDirection.Select(etd => etd.TypesOfEvent.name_type).FirstOrDefault(),
							Direction = ev.EventTypeDirection.Select(etd => etd.Directions.direction_name).FirstOrDefault(),
							City = ev.Cities.Select(c => c.name_city).FirstOrDefault(),
							ev.date_event
						})
						.ToList();

					var filteredEvents = filteredEventsFromDb.Select(ev => new EventViewModel
					{
						id_event = ev.id_event,
						events_name = ev.events_name,
						event_type = ev.EventType,
						direction = ev.Direction,
						city = ev.City,
						date_event = ev.date_event,
						ImagePath = GetImagePath(ev.id_event)
					}).ToList();

					EventsItemsControl.ItemsSource = filteredEvents;
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Ошибка при фильтрации: {ex.Message}");
			}
		}

		private void ResetFilters_Click(object sender, RoutedEventArgs e)
		{
			DirectionFilter.SelectedIndex = 0;
			DateFilter.SelectedDate = null;
			LoadEvents();
		}

		private void MenuItem_Click(object sender, RoutedEventArgs e)
		{
			Autorization autorization = new Autorization();
			autorization.Show();
			this.Close();
		}
	}

	public class EventViewModel
	{
		public int id_event { get; set; }
		public string events_name { get; set; }
		public string event_type { get; set; }
		public string direction { get; set; }
		public string city { get; set; }
		public DateTime? date_event { get; set; }
		public string ImagePath { get; set; }
	}
}