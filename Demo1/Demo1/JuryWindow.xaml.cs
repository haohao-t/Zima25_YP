using System;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.IO;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using Demo1;

namespace Demo1
{
	public partial class JuryWindow : Window
	{
		private Users _currentUser;
		private DemoEntities _context;

		public JuryWindow(Users user)
		{
			InitializeComponent();
			_currentUser = user;
			_context = new DemoEntities();

			LoadAssignedActivities();
			LoadUserData();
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
		private void ExitButton_Click(object sender, RoutedEventArgs e)
		{
			Application.Current.Shutdown();
		}

		private void LoadAssignedActivities()
		{
			try
			{
				_context.EventJury
					.Where(ej => ej.jury_id == _currentUser.id_user)
					.Include(ej => ej.Activity)
					.Include(ej => ej.Events)
					.Load();

				ActivitiesGrid.ItemsSource = _context.EventJury.Local.ToList();
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Ошибка загрузки активностей: {ex.Message}");
			}
		}

		private void ActivitiesGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			if (ActivitiesGrid.SelectedItem is EventJury selectedJury)
			{
				var eventId = selectedJury.event_id;
				var activityId = selectedJury.activity_id;

				var participantsWindow = new ParticipantsWindow(eventId, activityId);
				participantsWindow.ShowDialog();
			}

			ActivitiesGrid.SelectedItem = null;
		}

		private void ViewParticipants_Click(object sender, RoutedEventArgs e)
		{
			if (sender is Button btn && btn.Tag is int eventId)
			{
				var participantsWindow = new ParticipantsWindow(eventId);
				participantsWindow.ShowDialog();
			}
		}
	}
}
