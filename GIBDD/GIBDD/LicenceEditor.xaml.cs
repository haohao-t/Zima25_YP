
using Microsoft.EntityFrameworkCore;
using Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows;

namespace GIBDD
{
    public partial class LicenceEditor : Window
    {
        private Models.Licences _currentLicence;
        private bool _isEditMode;

        public LicenceEditor(Models.Licences licence = null)
        {
            InitializeComponent();
            LoadDrivers();
            LoadStatuses();

            if (licence != null)
            {
                _currentLicence = licence;
                _isEditMode = true;
                Title = "Редактирование водительского удостоверения";
                 
                HistoryBorder.Visibility = Visibility.Visible;
                 
                Dispatcher.BeginInvoke(new Action(() =>
                {
                    LoadLicenceData();
                    LoadStatusHistory();
                }), System.Windows.Threading.DispatcherPriority.Background);
            }
            else
            {
                _currentLicence = new Models.Licences();
                _isEditMode = false;
                Title = "Добавление водительского удостоверения";
                StatusComboBox.SelectedIndex = 0;
                 
                HistoryBorder.Visibility = Visibility.Collapsed;
            }
        }
         
        private void LoadStatusHistory()
        {
            try
            {
                using (var db = new AppDbContext())
                {
                    var history = db.LicenceStatusHistory
                        .Include(h => h.Status)
                        .Where(h => h.LicenceId == _currentLicence.LicenceId)
                        .OrderByDescending(h => h.ChangeDate)
                        .ThenByDescending(h => h.Id)
                        .Select(h => new
                        {
                            StatusName = h.Status.StatusName,
                            h.ChangeDate,
                            h.Reason
                        })
                        .ToList();

                    StatusHistoryDataGrid.ItemsSource = history;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки истории статусов: {ex.Message}");
            }
        }
         
        private void LoadStatuses()
        {
            try
            {
                using (var db = new AppDbContext())
                {
                    var statuses = db.LicenceStatuses.ToList();
                    StatusComboBox.ItemsSource = statuses;

                    if (statuses.Any())
                    {
                        StatusComboBox.SelectedIndex = 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки статусов: {ex.Message}");
            }
        }

        private void LoadDrivers()
        {
            try
            {
                using (var db = new AppDbContext())
                {
                    var drivers = db.Drivers
                        .Select(d => new
                        {
                            d.DriverId,
                            FullName = d.DriverLastname + " " + d.DriverName + " " + d.DriverMiddlename
                        })
                        .ToList();

                    DriverComboBox.ItemsSource = drivers;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки списка водителей: {ex.Message}");
            }
        }

        private void LoadLicenceData()
        {
            try
            { 
                LicenceSeriesTextBox.Text = _currentLicence.LicenceSeries;
                LicenceNumberTextBox.Text = _currentLicence.LicenceNumber;
                IssueDateDatePicker.SelectedDate = _currentLicence.LicenceDate;
                ExpiryDateDatePicker.SelectedDate = _currentLicence.ExpireDate;

                SetDriverInComboBox();
                LoadCurrentStatus();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных лицензии: {ex.Message}");
            }
        }

        private void SetDriverInComboBox()
        {
            try
            {
                DriverComboBox.SelectedValue = _currentLicence.DriverId;

                if (DriverComboBox.SelectedValue == null)
                {
                    var driverToSelect = DriverComboBox.Items
                        .Cast<dynamic>()
                        .FirstOrDefault(d => d.DriverId == _currentLicence.DriverId);

                    if (driverToSelect != null)
                    {
                        DriverComboBox.SelectedItem = driverToSelect;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка установки водителя: {ex.Message}");
            }
        }

        private void LoadCurrentStatus()
        {
            try
            {
                using (var db = new AppDbContext())
                {
                    var currentStatus = db.LicenceStatusHistory
                        .Include(h => h.Status)
                        .Where(h => h.LicenceId == _currentLicence.LicenceId)
                        .OrderByDescending(h => h.ChangeDate)
                        .ThenByDescending(h => h.Id)
                        .FirstOrDefault();

                    if (currentStatus != null)
                    {
                        StatusComboBox.SelectedValue = currentStatus.StatusId;
                    }
                    else
                    {
                        StatusComboBox.SelectedIndex = 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки текущего статуса: {ex.Message}");
                StatusComboBox.SelectedIndex = 0;
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (DriverComboBox.SelectedValue == null ||
                string.IsNullOrWhiteSpace(LicenceSeriesTextBox.Text) ||
                string.IsNullOrWhiteSpace(LicenceNumberTextBox.Text) ||
                IssueDateDatePicker.SelectedDate == null ||
                ExpiryDateDatePicker.SelectedDate == null ||
                StatusComboBox.SelectedValue == null)  
            {
                MessageBox.Show("Пожалуйста, заполните все обязательные поля (отмечены *).",
                                "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                _currentLicence.DriverId = (int)DriverComboBox.SelectedValue;
                _currentLicence.LicenceSeries = LicenceSeriesTextBox.Text.Trim();
                _currentLicence.LicenceNumber = LicenceNumberTextBox.Text.Trim();
                _currentLicence.LicenceDate = IssueDateDatePicker.SelectedDate.Value;
                _currentLicence.ExpireDate = ExpiryDateDatePicker.SelectedDate.Value;

                using (var db = new AppDbContext())
                {
                    int licenceId;

                    if (!_isEditMode)
                    { 
                        var maxId = db.Licences.Any() ? db.Licences.Max(l => l.LicenceId) : 0;
                        _currentLicence.LicenceId = maxId + 1;
                        db.Licences.Add(_currentLicence);
                        db.SaveChanges();
                        licenceId = _currentLicence.LicenceId;
                    }
                    else
                    { 
                        db.Licences.Update(_currentLicence);
                        db.SaveChanges();
                        licenceId = _currentLicence.LicenceId;
                    }
                     
                    SaveStatusToHistory(db, licenceId);
                }

                MessageBox.Show(_isEditMode ? "ВУ обновлено!" : "ВУ добавлено!",
                                "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void SaveStatusToHistory(AppDbContext db, int licenceId)
        {
            try
            {
                var selectedStatus = StatusComboBox.SelectedItem as LicenceStatuses;
                if (selectedStatus == null) return;

                int selectedStatusId = selectedStatus.Id;
                 
                var statusHistory = new LicenceStatusHistory
                {
                    LicenceId = licenceId,
                    StatusId = selectedStatusId,
                    ChangeDate = DateTime.Now,
                    Reason = _isEditMode ? "Изменение статуса" : "Создание ВУ"
                };
                 
                db.LicenceStatusHistory.Add(statusHistory);
                db.SaveChanges();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении истории статуса: {ex.Message}",
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

    }
}