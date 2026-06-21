using System;
using System.IO;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Media.Imaging;

namespace HaoImg.Converters;

public sealed class ImagePathToBitmapImageConverter : IValueConverter
{
	public object? Convert(object value, Type targetType, object parameter, string language)
	{
		if (!(value is string text) || string.IsNullOrWhiteSpace(text) || !File.Exists(text))
		{
			return null;
		}
		return new BitmapImage(new Uri(text));
	}

	public object ConvertBack(object value, Type targetType, object parameter, string language)
	{
		throw new NotSupportedException();
	}
}
