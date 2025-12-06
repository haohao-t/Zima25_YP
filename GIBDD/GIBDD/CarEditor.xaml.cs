using Microsoft.EntityFrameworkCore;
using Models;
using System;
using System.Linq;
using System.Windows;

namespace GIBDD
{
    public partial class CarEditor : Window
    {
        private Models.Vehicles _currentVehicle;
        private bool _isEditMode;

        public CarEditor(Models.Vehicles vehicle = null)
        {
            InitializeComponent();

            LoadComboBoxData();

            if (vehicle != null)
            {
                _currentVehicle = vehicle;
                _isEditMode = true;
                Title = "Редактирование транспортного средства";
                LoadVehicleData();
            }
            else
            {
                _currentVehicle = new Models.Vehicles();
                _isEditMode = false;
                Title = "Добавление транспортного средства";
            }
        }

        private void LoadComboBoxData()
        {
            try
            {
                using (var db = new AppDbContext())
                { 
                    var models = db.CarModels
                        .Include(m => m.Manufacturer)
                        .Select(m => new
                        {
                            m.ModelId,
                            ModelName = $"{m.Manufacturer.ManufacturerName} {m.ModelName}"
                        })
                        .ToList();
                    ModelComboBox.ItemsSource = models;
                     
                    var colors = db.Colors.ToList();
                    ColorComboBox.ItemsSource = colors;
 
                    var engineTypes = db.EngineTypes.ToList();
                    EngineTypeComboBox.ItemsSource = engineTypes;
                     
                    var driveTypes = db.TypeOfDrive.ToList();
                    DriveTypeComboBox.ItemsSource = driveTypes;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}");
            }
        }

        private void LoadVehicleData()
        {
            try
            {
                VinTextBox.Text = _currentVehicle.Vin;
                ModelComboBox.SelectedValue = _currentVehicle.ModelId;
                YearTextBox.Text = _currentVehicle.VehicleYear.ToString();
                WeightTextBox.Text = _currentVehicle.VehicleWeight.ToString();
                ColorComboBox.SelectedValue = _currentVehicle.ColorNum;
                EngineTypeComboBox.SelectedValue = _currentVehicle.EngineId;
                DriveTypeComboBox.SelectedValue = _currentVehicle.TypeOfDriveId;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных транспортного средства: {ex.Message}");
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateInput())
                return;

            try
            {
                _currentVehicle.Vin = VinTextBox.Text.Trim();
                _currentVehicle.ModelId = (int)ModelComboBox.SelectedValue;
                _currentVehicle.VehicleYear = int.Parse(YearTextBox.Text);
                _currentVehicle.VehicleWeight = int.Parse(WeightTextBox.Text);
                _currentVehicle.ColorNum = (int)ColorComboBox.SelectedValue;
                _currentVehicle.EngineId = (int)EngineTypeComboBox.SelectedValue;
                _currentVehicle.TypeOfDriveId = (int)DriveTypeComboBox.SelectedValue;

                using (var db = new AppDbContext())
                {
                    if (!_isEditMode)
                    { 
                        var maxId = db.Vehicles.Any() ? db.Vehicles.Max(v => v.Id) : 0;
                        _currentVehicle.Id = maxId + 1;
                        db.Vehicles.Add(_currentVehicle);
                    }
                    else
                    { 
                        db.Vehicles.Update(_currentVehicle);
                    }

                    db.SaveChanges();
                }

                MessageBox.Show(_isEditMode ? "Транспортное средство обновлено!" : "Транспортное средство добавлено!",
                                "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(VinTextBox.Text) ||
                ModelComboBox.SelectedValue == null ||
                string.IsNullOrWhiteSpace(YearTextBox.Text) ||
                string.IsNullOrWhiteSpace(WeightTextBox.Text) ||
                ColorComboBox.SelectedValue == null ||
                EngineTypeComboBox.SelectedValue == null ||
                DriveTypeComboBox.SelectedValue == null)
            {
                MessageBox.Show("Пожалуйста, заполните все обязательные поля (отмечены *).",
                                "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }
             
            if (VinTextBox.Text.Trim().Length != 17)
            {
                MessageBox.Show("VIN должен содержать 17 символов.",
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
             
            if (!int.TryParse(YearTextBox.Text, out int year) || year < 1900 || year > DateTime.Now.Year + 1)
            {
                MessageBox.Show("Введите корректный год выпуска.",
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            if (!int.TryParse(WeightTextBox.Text, out int weight) || weight <= 0)
            {
                MessageBox.Show("Введите корректный вес транспортного средства.",
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            return true;
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}