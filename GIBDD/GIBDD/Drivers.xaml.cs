using Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.IO;
using Microsoft.EntityFrameworkCore;

namespace GIBDD
{
    /// <summary>
    /// Логика взаимодействия для Drivers.xaml
    /// </summary>
    public partial class Drivers : Window
    {
        public Drivers()
        {
            InitializeComponent();

            LoadData();
        }

        private void LoadData()
        {
            try
            {
                using (var db = new AppDbContext())
                {
                    var drivers = db.Drivers.ToList();

                    var driversWithImages = drivers.Select(d => new
                    {
                        d.DriverId,
                        d.DriverName,
                        d.DriverLastname,
                        d.DriverMiddlename,
                        d.PassportSerial,
                        d.PassportNumber,
                        d.Phone,
                        d.Email,
                        ImageSource = LoadDriverImage(d.Photo),
                        PhotoPath = d.Photo
                    }).ToList();

                    DriversDataGrid.ItemsSource = driversWithImages;

                    var licencesWithLastStatus = (from l in db.Licences
                                                  join d in db.Drivers on l.DriverId equals d.DriverId
                                                  let lastHistory = db.LicenceStatusHistory
                                                      .Where(h => h.LicenceId == l.LicenceId)
                                                      .OrderByDescending(h => h.ChangeDate)
                                                      .ThenByDescending(h => h.Id)
                                                      .FirstOrDefault()
                                                  join s in db.LicenceStatuses on lastHistory.StatusId equals s.Id into statusJoin
                                                  from status in statusJoin.DefaultIfEmpty()
                                                  select new
                                                  {
                                                      l.LicenceId,
                                                      l.DriverId,
                                                      DriverFullName = $"{d.DriverLastname} {d.DriverName} {d.DriverMiddlename}",
                                                      l.LicenceDate,
                                                      l.ExpireDate,
                                                      l.LicenceSeries,
                                                      l.LicenceNumber,
                                                      LastStatus = status != null ? status.StatusName : "Неизвестно"
                                                  }).ToList();

                    LicencesDataGrid.ItemsSource = licencesWithLastStatus;

                    var vehicles = db.Vehicles
                .Include(v => v.Model)
                    .ThenInclude(m => m.Manufacturer)
                .Include(v => v.ColorNumNavigation)
                .Include(v => v.Engine)
                .Include(v => v.TypeOfDrive)
                .ToList();

                    CarsDataGrid.ItemsSource = vehicles;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}");
            }
        }

        private BitmapImage LoadDriverImage(string photoFileName)
        {
            try
            {
                if (!string.IsNullOrEmpty(photoFileName))
                {
                    string imagePath = $"/Images/{photoFileName}";
                    return new BitmapImage(new Uri(imagePath, UriKind.Relative));
                }
                else
                {
                    return SetDefaultImage();
                }
            }
            catch
            {
                return SetDefaultImage();
            }
        }

        private BitmapImage SetDefaultImage()
        {
            try
            {
                return new BitmapImage(new Uri("/Images/2.jpg", UriKind.Relative));
            }
            catch
            {
                return new BitmapImage();
            }
        }

        private void AddOrderBtn_Click(object sender, RoutedEventArgs e)
        {
            var editor = new DriverEditor();
            if (editor.ShowDialog() == true)
            {
                LoadData();
            }
        }
        private void DriversDataGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (DriversDataGrid.SelectedItem != null)
            {
                try
                {
                    var selectedItem = DriversDataGrid.SelectedItem;
                    var driverIdProperty = selectedItem.GetType().GetProperty("DriverId");

                    if (driverIdProperty != null)
                    {
                        int driverId = (int)driverIdProperty.GetValue(selectedItem);

                        using (var db = new AppDbContext())
                        {
                            var selectedDriver = db.Drivers.FirstOrDefault(d => d.DriverId == driverId);
                            if (selectedDriver != null)
                            {
                                var editor = new DriverEditor(selectedDriver);
                                if (editor.ShowDialog() == true)
                                {
                                    LoadData();
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при открытии редактора: {ex.Message}");
                }
            }
        }

        private void DeleteDriverBtn_Click(object sender, RoutedEventArgs e)
        {
            if (DriversDataGrid.SelectedItem != null)
            {
                try
                {
                    var selectedItem = DriversDataGrid.SelectedItem;
                    var driverIdProperty = selectedItem.GetType().GetProperty("DriverId");
                    var lastNameProperty = selectedItem.GetType().GetProperty("DriverLastname");
                    var nameProperty = selectedItem.GetType().GetProperty("DriverName");
                    var middleNameProperty = selectedItem.GetType().GetProperty("DriverMiddlename");

                    if (driverIdProperty != null && lastNameProperty != null &&
                        nameProperty != null && middleNameProperty != null)
                    {
                        int driverId = (int)driverIdProperty.GetValue(selectedItem);
                        string lastName = (string)lastNameProperty.GetValue(selectedItem);
                        string name = (string)nameProperty.GetValue(selectedItem);
                        string middleName = (string)middleNameProperty.GetValue(selectedItem);

                        var result = MessageBox.Show(
                            $"Вы уверены, что хотите удалить водителя:\n" +
                            $"{lastName} {name} {middleName}?",
                            "Подтверждение удаления",
                            MessageBoxButton.YesNo,
                            MessageBoxImage.Warning);

                        if (result == MessageBoxResult.Yes)
                        {
                            using (var db = new AppDbContext())
                            {
                                var driverToDelete = db.Drivers.FirstOrDefault(d => d.DriverId == driverId);
                                if (driverToDelete == null)
                                {
                                    MessageBox.Show("Водитель не найден в базе данных.");
                                    return;
                                }

                                var driverAddress = db.DriversAdresses.FirstOrDefault(da => da.DriverId == driverToDelete.DriverId);
                                if (driverAddress != null)
                                {
                                    db.DriversAdresses.Remove(driverAddress);
                                }

                                var employment = db.Employment.FirstOrDefault(emp => emp.DriverId == driverToDelete.DriverId);
                                if (employment != null)
                                {
                                    db.Employment.Remove(employment);
                                }

                                db.Drivers.Remove(driverToDelete);
                                db.SaveChanges();

                                MessageBox.Show("Водитель успешно удалён.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                                LoadData();
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при удалении водителя: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else
            {
                MessageBox.Show("Пожалуйста, выберите водителя для удаления.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
        private void RevokeLicenceBtn_Click(object sender, RoutedEventArgs e)
        {
            if (LicencesDataGrid.SelectedItem != null)
            {
                try
                {
                    dynamic selectedItem = LicencesDataGrid.SelectedItem;

                    var licenceId = (int)selectedItem.GetType().GetProperty("LicenceId").GetValue(selectedItem);
                    var licenceSeries = (string)selectedItem.GetType().GetProperty("LicenceSeries").GetValue(selectedItem);
                    var licenceNumber = (string)selectedItem.GetType().GetProperty("LicenceNumber").GetValue(selectedItem);
                    var lastStatus = (string)selectedItem.GetType().GetProperty("LastStatus").GetValue(selectedItem);

                    if (lastStatus == "Утратил силу")
                    {
                        MessageBox.Show("Это водительское удостоверение уже аннулировано.", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                        return;
                    }

                    var result = MessageBox.Show(
                        $"Вы уверены, что хотите аннулировать водительское удостоверение?\n" +
                        $"Серия: {licenceSeries}, Номер: {licenceNumber}",
                        "Подтверждение аннулирования",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Warning);

                    if (result == MessageBoxResult.Yes)
                    {
                        using (var db = new AppDbContext())
                        {
                            var statusHistory = new LicenceStatusHistory
                            {
                                LicenceId = licenceId,
                                StatusId = 4,
                                ChangeDate = DateTime.Now,
                                Reason = "Аннулировано инспектором"
                            };

                            db.LicenceStatusHistory.Add(statusHistory);
                            db.SaveChanges();

                            MessageBox.Show("Водительское удостоверение успешно аннулировано.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                            LoadData();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при аннулировании ВУ: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else
            {
                MessageBox.Show("Пожалуйста, выберите водительское удостоверение для аннулирования.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
        private void DeleteCarBtn_Click(object sender, RoutedEventArgs e)
        {
            if (CarsDataGrid.SelectedItem is Models.Vehicles selectedVehicle)
            {
                try
                {
                    var vehicleId = selectedVehicle.Id;
                    var vin = selectedVehicle.Vin;
                    var modelName = selectedVehicle.Model?.ModelName ?? "Неизвестно";

                    var result = MessageBox.Show(
                        $"Вы уверены, что хотите удалить транспортное средство?\n" +
                        $"VIN: {vin}\nМодель: {modelName}",
                        "Подтверждение удаления",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Warning);

                    if (result == MessageBoxResult.Yes)
                    {
                        using (var db = new AppDbContext())
                        {
                            var vehicleToDelete = db.Vehicles.FirstOrDefault(v => v.Id == vehicleId);
                            if (vehicleToDelete == null)
                            {
                                MessageBox.Show("Транспортное средство не найдено в базе.");
                                return;
                            }

                            bool isUsedInLicences = db.VehiclesAndLicences.Any(vl => vl.VehiclesId == vehicleId);

                            if (isUsedInLicences)
                            {
                                MessageBox.Show(
                                    "Невозможно удалить транспортное средство: оно связано с водительскими удостоверениями.",
                                    "Ошибка",
                                    MessageBoxButton.OK,
                                    MessageBoxImage.Error);
                                return;
                            }

                            db.Vehicles.Remove(vehicleToDelete);
                            db.SaveChanges();

                            MessageBox.Show("Транспортное средство успешно удалено.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                            LoadData();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при удалении транспортного средства: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else
            {
                MessageBox.Show("Пожалуйста, выберите транспортное средство для удаления.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
        private void AddLicenceBtn_Click(object sender, RoutedEventArgs e)
        {
            var editor = new LicenceEditor();
            if (editor.ShowDialog() == true)
            {
                LoadData();

            }
        }
        private void LicencesDataGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (LicencesDataGrid.SelectedItem != null)
            {
                try
                {
                    var selectedItem = LicencesDataGrid.SelectedItem;
                    var licenceIdProperty = selectedItem.GetType().GetProperty("LicenceId");

                    if (licenceIdProperty != null)
                    {
                        int licenceId = (int)licenceIdProperty.GetValue(selectedItem);

                        using (var db = new AppDbContext())
                        {
                            var selectedLicence = db.Licences.FirstOrDefault(l => l.LicenceId == licenceId);
                            if (selectedLicence != null)
                            {
                                var editor = new LicenceEditor(selectedLicence);
                                if (editor.ShowDialog() == true)
                                {
                                    LoadData();
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при открытии редактора: {ex.Message}");
                }
            }
        }
        private void AddCarBtn_Click(object sender, RoutedEventArgs e)
        {
            var editor = new CarEditor();
            if (editor.ShowDialog() == true)
            {
                LoadData();
            }
        }
        private void CarsDataGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (CarsDataGrid.SelectedItem is Models.Vehicles selectedCar)
            {
                var editor = new CarEditor(selectedCar);
                if (editor.ShowDialog() == true)
                {
                    LoadData();
                }
            }
        }

        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void CarsDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }
    }
}
