using System;
using System.Globalization;
using System.IO;
using System.Windows.Data;
using System.Windows.Media.Imaging;

namespace GIBDD.Converters
{
    public class ImagePathConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
            {
                System.Diagnostics.Debug.WriteLine("ImagePathConverter: значение null или пустое");
                return null;
            }

            string photoFileName = value.ToString();
            System.Diagnostics.Debug.WriteLine($"ImagePathConverter: пытаюсь загрузить {photoFileName}");

            try
            {
                // Пробуем несколько путей
                string[] possiblePaths = {
                    Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "images", photoFileName),
                    Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Photos", photoFileName),
                    Path.Combine(AppDomain.CurrentDomain.BaseDirectory, photoFileName)
                };

                foreach (string imagePath in possiblePaths)
                {
                    if (File.Exists(imagePath))
                    {
                        System.Diagnostics.Debug.WriteLine($"ImagePathConverter: файл найден {imagePath}");
                        var bitmap = new BitmapImage();
                        bitmap.BeginInit();
                        bitmap.UriSource = new Uri(imagePath);
                        bitmap.CacheOption = BitmapCacheOption.OnLoad;
                        bitmap.EndInit();
                        return bitmap;
                    }
                    else
                    {
                        System.Diagnostics.Debug.WriteLine($"ImagePathConverter: файл не найден {imagePath}");
                    }
                }

                System.Diagnostics.Debug.WriteLine("ImagePathConverter: файл не найден ни по одному пути");
                return null;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ImagePathConverter: ошибка {ex.Message}");
                return null;
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}