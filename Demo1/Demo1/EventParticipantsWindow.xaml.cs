using Demo1;
using System;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media.Imaging;

namespace Demo1
{
	public partial class EventParticipantsWindow : Window
	{
		private int _eventId;
		private DemoEntities _context = new DemoEntities();

		public class ParticipantViewModel
		{
			public int Number { get; set; }
			public string LastName { get; set; }
			public string FirstName { get; set; }
			public string MiddleName { get; set; }
			public BitmapImage Photo { get; set; }
		}

		public EventParticipantsWindow(int eventId)
		{
			InitializeComponent();
			_eventId = eventId;
			LoadEventInfo();
			LoadParticipants();
		}

		private void LoadEventInfo()
		{
			var eventInfo = _context.Events
				.FirstOrDefault(e => e.id_event == _eventId);
			if (eventInfo != null)
			{
				EventTitleText.Text = $"Участники мероприятия: {eventInfo.events_name}";
			}
		}

		private BitmapImage LoadUserPhoto(string imageName)
		{
			if (string.IsNullOrEmpty(imageName))
			{
				return new BitmapImage(new Uri("pack://application:,,,/Resources/default_user.png"));
			}

			string imagePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", imageName);
			if (File.Exists(imagePath))
			{
				var bitmap = new BitmapImage();
				bitmap.BeginInit();
				bitmap.CacheOption = BitmapCacheOption.OnLoad;
				bitmap.UriSource = new Uri(imagePath);
				bitmap.EndInit();
				return bitmap;
			}
			return new BitmapImage(new Uri("pack://application:,,,/Resources/default_user.png"));
		}

		private void LoadParticipants()
		{
			try
			{
				var participants = _context.Users
					.Where(u => u.Events1.Any(e => e.id_event == _eventId))
					.OrderBy(u => u.last_name)
					.ThenBy(u => u.first_name)
					.Select(u => new
					{
						u.id_user,
						u.last_name,
						u.first_name,
						u.middle_name,
						u.user_image,
						GroupName = u.EventActivity
							.Where(ea => ea.event_id == _eventId)
							.Select(ea => ea.Activity.activity1)
							.FirstOrDefault() ?? "Не указана"
					})
					.ToList();

				var participantList = participants
					.Select((u, index) => new ParticipantViewModel
					{
						Number = index + 1,
						LastName = u.last_name,
						FirstName = u.first_name,
						MiddleName = u.middle_name,
						Photo = LoadUserPhoto(u.user_image)
					})
					.ToList();

				ParticipantsGrid.ItemsSource = participantList;
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Ошибка загрузки участников: {ex.Message}", "Ошибка",
					MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}

		private void CloseButton_Click(object sender, RoutedEventArgs e)
		{
			this.Close();
		}

		protected override void OnClosed(EventArgs e)
		{
			_context.Dispose();
			base.OnClosed(e);
		}
	}
}