using Demo1;
using System;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media.Imaging;

namespace Demo1
{
	public partial class ParticipantsWindow : Window
	{
		private readonly DemoEntities _context = new DemoEntities();
		private int _eventId;
		private int _activityId;

		public ParticipantsWindow(int eventId)
		{
			InitializeComponent();
			_eventId = eventId;
			LoadParticipants();
		}
		private void Window_Loaded(object sender, RoutedEventArgs e)
		{
			this.Left = 50;
			this.Top = 50;
		}


		public ParticipantsWindow(int eventId, int activityId)
		{
			InitializeComponent();
			_eventId = eventId;
			_activityId = activityId;
			LoadParticipants();
		}

		private void LoadParticipants()
		{
			try
			{
				var participants = _context.Events
					.Where(ev => ev.id_event == _eventId)
					.SelectMany(ev => ev.Users1)
					.Distinct()
					.ToList()
					.Select(u => new
					{
						full_name = $"{u.last_name} {u.first_name} {u.middle_name}",
						phone_number = u.phone_number,
						user_image = LoadUserImage(u.user_image)
					})
					.ToList();

				ParticipantsGrid.ItemsSource = participants;
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Ошибка загрузки участников: {ex.Message}");
			}
		}

		private BitmapImage LoadUserImage(string imagePath)
		{
			try
			{
				if (string.IsNullOrWhiteSpace(imagePath)) return null;

				string fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", imagePath);
				if (!File.Exists(fullPath)) return null;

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
	}
}
