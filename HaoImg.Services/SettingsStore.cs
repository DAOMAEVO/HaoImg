using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using HaoImg.Models;

namespace HaoImg.Services;

public sealed class SettingsStore
{
	private const string LegacyDefaultBaseUrl = "https://img.matsca.com/v1";

	private sealed class PersistedSettings
	{
		public string BaseUrl { get; set; } = AppSettings.DefaultBaseUrl;

		public string ProtectedApiKey { get; set; } = string.Empty;

		public string Model { get; set; } = AppSettings.DefaultModel;

		public string Size { get; set; } = AppSettings.DefaultSize;

		public string Quality { get; set; } = AppSettings.DefaultQuality;

		public string OutputFormat { get; set; } = AppSettings.DefaultOutputFormat;
	}

	private static readonly byte[] Entropy = "HaoImg.ApiKey.v1"u8.ToArray();

	private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions
	{
		WriteIndented = true
	};

	public async Task<AppSettings> LoadAsync()
	{
		if (!File.Exists(AppPaths.SettingsFile))
		{
			return AppSettings.CreateDefault();
		}
		try
		{
			AppSettings result;
			await using (FileStream stream = File.OpenRead(AppPaths.SettingsFile))
			{
				PersistedSettings persistedSettings = await JsonSerializer.DeserializeAsync<PersistedSettings>((Stream)stream, JsonOptions, default(CancellationToken));
				result = ((persistedSettings != null) ? new AppSettings
				{
					BaseUrl = NormalizeBaseUrl(persistedSettings.BaseUrl),
					ApiKey = Unprotect(persistedSettings.ProtectedApiKey),
					Model = (string.IsNullOrWhiteSpace(persistedSettings.Model) ? AppSettings.DefaultModel : persistedSettings.Model),
					Size = (string.IsNullOrWhiteSpace(persistedSettings.Size) ? AppSettings.DefaultSize : persistedSettings.Size),
					Quality = (string.IsNullOrWhiteSpace(persistedSettings.Quality) ? AppSettings.DefaultQuality : persistedSettings.Quality),
					OutputFormat = (string.IsNullOrWhiteSpace(persistedSettings.OutputFormat) ? AppSettings.DefaultOutputFormat : persistedSettings.OutputFormat)
				} : AppSettings.CreateDefault());
			}
			return result;
		}
		catch
		{
			return AppSettings.CreateDefault();
		}
	}

	public async Task SaveAsync(AppSettings settings)
	{
		Directory.CreateDirectory(AppPaths.SettingsDirectory);
		PersistedSettings value = new PersistedSettings
		{
			BaseUrl = settings.BaseUrl,
			ProtectedApiKey = Protect(settings.ApiKey),
			Model = settings.Model,
			Size = settings.Size,
			Quality = settings.Quality,
			OutputFormat = settings.OutputFormat
		};
		await using FileStream stream = File.Create(AppPaths.SettingsFile);
		await JsonSerializer.SerializeAsync((Stream)stream, value, JsonOptions, default(CancellationToken));
	}

	private static string NormalizeBaseUrl(string value)
	{
		if (string.IsNullOrWhiteSpace(value) || string.Equals(value.Trim(), LegacyDefaultBaseUrl, StringComparison.OrdinalIgnoreCase))
		{
			return AppSettings.DefaultBaseUrl;
		}
		return value;
	}

	private static string Protect(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			return string.Empty;
		}
		return Convert.ToBase64String(ProtectedData.Protect(Encoding.UTF8.GetBytes(value), Entropy, DataProtectionScope.CurrentUser));
	}

	private static string Unprotect(string? protectedValue)
	{
		if (string.IsNullOrWhiteSpace(protectedValue))
		{
			return string.Empty;
		}
		try
		{
			byte[] bytes = ProtectedData.Unprotect(Convert.FromBase64String(protectedValue), Entropy, DataProtectionScope.CurrentUser);
			return Encoding.UTF8.GetString(bytes);
		}
		catch
		{
			return string.Empty;
		}
	}
}
