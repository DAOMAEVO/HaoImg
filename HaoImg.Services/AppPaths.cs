using System;
using System.IO;

namespace HaoImg.Services;

public static class AppPaths
{
	public static string SettingsDirectory { get; } = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HaoImg");

	public static string SettingsFile { get; } = Path.Combine(SettingsDirectory, "settings.json");

	public static string HistoryFile { get; } = Path.Combine(SettingsDirectory, "history.json");

	public static string ImageDirectory { get; } = GetImageDirectory();

	private static string GetImageDirectory()
	{
		string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures);
		if (!string.IsNullOrWhiteSpace(folderPath))
		{
			return Path.Combine(folderPath, "HaoImg");
		}
		return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "HaoImg", "Images");
	}
}
