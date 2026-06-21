namespace HaoImg.Models;

public sealed class AppSettings
{
	public static string DefaultBaseUrl => AppDefaults.Current.BaseUrl;

	public static string DefaultModel => AppDefaults.Current.Model;

	public static string DefaultSize => AppDefaults.Current.Size;

	public static string DefaultQuality => AppDefaults.Current.Quality;

	public static string DefaultOutputFormat => AppDefaults.Current.OutputFormat;

	public string BaseUrl { get; set; } = DefaultBaseUrl;

	public string ApiKey { get; set; } = string.Empty;

	public string Model { get; set; } = DefaultModel;

	public string Size { get; set; } = DefaultSize;

	public string Quality { get; set; } = DefaultQuality;

	public string OutputFormat { get; set; } = DefaultOutputFormat;

	public static AppSettings CreateDefault()
	{
		return new AppSettings();
	}
}
