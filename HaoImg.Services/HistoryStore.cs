using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using HaoImg.Models;

namespace HaoImg.Services;

public sealed class HistoryStore
{
	private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions
	{
		WriteIndented = true
	};

	public async Task<IReadOnlyList<ImageHistoryItem>> LoadAsync()
	{
		if (!File.Exists(AppPaths.HistoryFile))
		{
			return Array.Empty<ImageHistoryItem>();
		}
		try
		{
			IReadOnlyList<ImageHistoryItem> result;
			await using (FileStream stream = File.OpenRead(AppPaths.HistoryFile))
			{
				result = ((await JsonSerializer.DeserializeAsync<List<ImageHistoryItem>>((Stream)stream, JsonOptions, default(CancellationToken))) ?? new List<ImageHistoryItem>()).OrderByDescending((ImageHistoryItem item) => item.CreatedAt).ToList();
			}
			return result;
		}
		catch
		{
			return Array.Empty<ImageHistoryItem>();
		}
	}

	public async Task SaveAsync(IEnumerable<ImageHistoryItem> items)
	{
		Directory.CreateDirectory(AppPaths.SettingsDirectory);
		await using FileStream stream = File.Create(AppPaths.HistoryFile);
		await JsonSerializer.SerializeAsync((Stream)stream, items.OrderByDescending((ImageHistoryItem item) => item.CreatedAt), JsonOptions, default(CancellationToken));
	}
}
