using System;
using System.IO;
using System.Text.Json;

namespace HaoImg.Models;

public sealed class AppDefaults
{
	public string BaseUrl { get; set; } = "https://img.tradingploy.com/v1";

	public string Model { get; set; } = "gpt-image-2";

	public string Size { get; set; } = "1024x1024";

	public string Quality { get; set; } = "auto";

	public string OutputFormat { get; set; } = "png";

	public string BuyApiUrl { get; set; } = "https://pay.ldxp.cn/shop/dingdangmao";

	public string RedeemApiUrl { get; set; } = "https://img.tradingploy.com/redeem/";

	private static readonly Lazy<AppDefaults> CurrentValue = new Lazy<AppDefaults>(Load);

	public static AppDefaults Current => CurrentValue.Value;

	private static AppDefaults Load()
	{
		string path = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
		if (!File.Exists(path))
		{
			return new AppDefaults();
		}
		try
		{
			string json = File.ReadAllText(path);
			AppDefaults? defaults = JsonSerializer.Deserialize<AppDefaults>(json, new JsonSerializerOptions
			{
				PropertyNameCaseInsensitive = true
			});
			return Normalize(defaults ?? new AppDefaults());
		}
		catch
		{
			return new AppDefaults();
		}
	}

	private static AppDefaults Normalize(AppDefaults defaults)
	{
		AppDefaults fallback = new AppDefaults();
		defaults.BaseUrl = NormalizeValue(defaults.BaseUrl, fallback.BaseUrl);
		defaults.Model = NormalizeValue(defaults.Model, fallback.Model);
		defaults.Size = NormalizeValue(defaults.Size, fallback.Size);
		defaults.Quality = NormalizeValue(defaults.Quality, fallback.Quality);
		defaults.OutputFormat = NormalizeValue(defaults.OutputFormat, fallback.OutputFormat);
		defaults.BuyApiUrl = NormalizeValue(defaults.BuyApiUrl, fallback.BuyApiUrl);
		defaults.RedeemApiUrl = NormalizeValue(defaults.RedeemApiUrl, fallback.RedeemApiUrl);
		return defaults;
	}

	private static string NormalizeValue(string value, string fallback)
	{
		return string.IsNullOrWhiteSpace(value) ? fallback : value.Trim();
	}
}
