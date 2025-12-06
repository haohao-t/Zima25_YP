using Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Win32;
using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media.Imaging;
using System.Collections.Generic;

namespace GIBDD
{
    public partial class DriverEditor : Window
    {
        private Models.Drivers _currentDriver;
        private bool _isEditMode;
        private string _tempImagePath;
        private List<Companies> _companies;
        private List<Jobs> _jobs;

        public DriverEditor(Models.Drivers driver = null)
        {
            InitializeComponent();
            LoadCompaniesAndJobs();

            if (driver != null)
            {
                _currentDriver = driver;
                _isEditMode = true;
                Title = "Редактирование водителя";
                LoadDriverData();
            }
            else
            {
                _currentDriver = new Models.Drivers();
                _isEditMode = false;
                Title = "Добавление водителя";
                 
                ProfileImage.Source = SetDefaultImage();
            }

            DriverIdTextBox.Text = _isEditMode ? _currentDriver.DriverId.ToString() : "Будет создан автоматически";
        }

        private void LoadCompaniesAndJobs()
        {
            try
            {
                using (var db = new AppDbContext())
                {
                    _companies = db.Companies.OrderBy(c => c.CompanyName).ToList();
                    _jobs = db.Jobs.OrderBy(j => j.JobName).ToList();

                    WorkPlaceComboBox.ItemsSource = _companies;
                    PositionComboBox.ItemsSource = _jobs;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки компаний и должностей: {ex.Message}");
            }
        }

        private void LoadDriverData()
        {
            LastNameTextBox.Text = _currentDriver.DriverLastname;
            FirstNameTextBox.Text = _currentDriver.DriverName;
            MiddleNameTextBox.Text = _currentDriver.DriverMiddlename;
            PassportSerialTextBox.Text = _currentDriver.PassportSerial;
            PassportNumberTextBox.Text = _currentDriver.PassportNumber;
            PhoneTextBox.Text = _currentDriver.Phone;
            EmailTextBox.Text = _currentDriver.Email;
            CommentsTextBox.Text = _currentDriver.DriverDescription;
             
            if (!string.IsNullOrEmpty(_currentDriver.Photo))
            {
                ProfileImage.Source = LoadDriverImage(_currentDriver.Photo);
            }
            else
            {
                ProfileImage.Source = SetDefaultImage();
            }

            LoadAdditionalData();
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
                return new BitmapImage(new Uri("/Images/2.jpg", UriKind.Relative));
        }

        private void LoadAdditionalData()
        {
            try
            {
                using (var db = new AppDbContext())
                {
                    var driverAddress = db.DriversAdresses
                        .FirstOrDefault(da => da.DriverId == _currentDriver.DriverId);

                    if (driverAddress != null)
                    {
                        var registrationAddress = db.Addresses.FirstOrDefault(a => a.AddressId == driverAddress.AddressId);
                        var residentialAddress = db.Addresses.FirstOrDefault(a => a.AddressId == driverAddress.AddressLifeId);

                        RegistrationAddressTextBox.Text = registrationAddress?.AddressLine;
                        ResidentialAddressTextBox.Text = residentialAddress?.AddressLine;
                    }

                    var employment = db.Employment
                        .Include(e => e.Company)
                        .Include(e => e.Job)
                        .FirstOrDefault(e => e.DriverId == _currentDriver.DriverId);

                    if (employment != null)
                    { 
                        WorkPlaceComboBox.SelectedItem = _companies?.FirstOrDefault(c => c.CompanyId == employment.CompanyId);
                        PositionComboBox.SelectedItem = _jobs?.FirstOrDefault(j => j.JobId == employment.JobId);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке дополнительных данных: {ex.Message}");
            }
        }

        private void ChangePhotoButton_Click(object sender, RoutedEventArgs e)
        {
            var openFileDialog = new OpenFileDialog
            {
                Filter = "Image files (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png|All files (*.*)|*.*",
                Title = "Выберите фото водителя"
            };

            if (openFileDialog.ShowDialog() == true)
            {
                try
                {
                    _tempImagePath = openFileDialog.FileName;
                     ProfileImage.Source = LoadDriverImageFromFile(_tempImagePath);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при загрузке фото: {ex.Message}", "Ошибка",
                                  MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

         private BitmapImage LoadDriverImageFromFile(string filePath)
        {
            try
            {
                if (!string.IsNullOrEmpty(filePath) && File.Exists(filePath))
                {
                    var bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.UriSource = new Uri(filePath);
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.EndInit();
                    return bitmap;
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

        private void DeletePhotoButton_Click(object sender, RoutedEventArgs e)
        {
            _currentDriver.Photo = null;
            _tempImagePath = null;
            ProfileImage.Source = SetDefaultImage();
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(LastNameTextBox.Text) ||
                string.IsNullOrWhiteSpace(FirstNameTextBox.Text) ||
                string.IsNullOrWhiteSpace(MiddleNameTextBox.Text) ||
                string.IsNullOrWhiteSpace(PassportSerialTextBox.Text) ||
                string.IsNullOrWhiteSpace(PassportNumberTextBox.Text) ||
                string.IsNullOrWhiteSpace(PhoneTextBox.Text))
            {
                MessageBox.Show("Пожалуйста, заполните все обязательные поля (отмечены *)",
                              "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                using (var db = new AppDbContext())
                {
                    if (!string.IsNullOrEmpty(_tempImagePath))
                    {
                        string imagesDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");

                        if (!Directory.Exists(imagesDirectory))
                            Directory.CreateDirectory(imagesDirectory);

                        string fileExtension = Path.GetExtension(_tempImagePath);
                        string fileName = $"driver_{DateTime.Now:yyyyMMddHHmmssfff}{fileExtension}";
                        string destinationPath = Path.Combine(imagesDirectory, fileName);

                        File.Copy(_tempImagePath, destinationPath, true);
                        _currentDriver.Photo = fileName;
                    }

                    _currentDriver.DriverLastname = LastNameTextBox.Text;
                    _currentDriver.DriverName = FirstNameTextBox.Text;
                    _currentDriver.DriverMiddlename = MiddleNameTextBox.Text;
                    _currentDriver.PassportSerial = PassportSerialTextBox.Text;
                    _currentDriver.PassportNumber = PassportNumberTextBox.Text;
                    _currentDriver.Phone = PhoneTextBox.Text;
                    _currentDriver.Email = EmailTextBox.Text;
                    _currentDriver.DriverDescription = CommentsTextBox.Text;

                    if (_isEditMode)
                    { 
                        db.Drivers.Update(_currentDriver);
                    }
                    else
                    { 
                        db.Drivers.Add(_currentDriver);
                    }
                     
                    db.SaveChanges();

                    SaveEmploymentData(db);

                    MessageBox.Show(_isEditMode ? "Данные водителя обновлены!" : "Водитель добавлен!",
                                  "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    this.DialogResult = true;
                    this.Close();
                }
            }
            catch (DbUpdateException dbEx)
            {
                var innerException = dbEx.InnerException;
                string errorMessage = "Ошибка при сохранении в базу данных:\n";

                while (innerException != null)
                {
                    errorMessage += $"- {innerException.Message}\n";
                    innerException = innerException.InnerException;
                }

                MessageBox.Show(errorMessage, "Ошибка базы данных",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}\n\nДетали: {ex.InnerException?.Message}",
                              "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SaveEmploymentData(AppDbContext db)
        {
            var selectedCompany = WorkPlaceComboBox.SelectedItem as Companies;
            var selectedJob = PositionComboBox.SelectedItem as Jobs;
             
            if (selectedCompany == null || selectedJob == null)
            {
                var existingEmployment = db.Employment.FirstOrDefault(e => e.DriverId == _currentDriver.DriverId);
                if (existingEmployment != null)
                {
                    db.Employment.Remove(existingEmployment);
                }
                return;
            }

             
            var employment = db.Employment.FirstOrDefault(e => e.DriverId == _currentDriver.DriverId);

            if (employment != null)
            { 
                employment.CompanyId = selectedCompany.CompanyId;
                employment.JobId = selectedJob.JobId;
                db.Employment.Update(employment);
            }
            else
            { 
                var newEmployment = new Employment
                {
                    DriverId = _currentDriver.DriverId,
                    CompanyId = selectedCompany.CompanyId,
                    JobId = selectedJob.JobId
                };
                db.Employment.Add(newEmployment);
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }
}