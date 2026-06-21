using System;
using System.IO;
using HaoImg.Services;

namespace HaoImg.Models;

public sealed class ImageHistoryItem
{
	public string Id { get; set; } = Guid.NewGuid().ToString("N");

	public string Operation { get; set; } = "generate";

	public string Prompt { get; set; } = string.Empty;

	public string? EditPrompt { get; set; }

	public string Model { get; set; } = "gpt-image-2";

	public string Size { get; set; } = "1024x1024";

	public string Quality { get; set; } = "auto";

	public string OutputFormat { get; set; } = "png";

	public string ImagePath { get; set; } = string.Empty;

	public string? SourceImagePath { get; set; }

	public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.Now;

	public string Title
	{
		get
		{
			if (!(Operation == "edit"))
			{
				return "生成结果";
			}
			return "编辑结果";
		}
	}

	public string Subtitle
	{
		get
		{
			if (!string.IsNullOrWhiteSpace(EditPrompt))
			{
				return EditPrompt;
			}
			return Prompt;
		}
	}

	public string CreatedAtText => CreatedAt.LocalDateTime.ToString("yyyy-MM-dd HH:mm");

	public static ImageHistoryItem CreateGenerated(string prompt, AppSettings settings, GeneratedImageResult result)
	{
		return Create("generate", prompt, null, null, settings, result);
	}

	public static ImageHistoryItem CreateEdited(ImageHistoryItem source, string editPrompt, AppSettings settings, GeneratedImageResult result)
	{
		return Create("edit", source.Prompt, editPrompt, source.ImagePath, settings, result);
	}

	private static ImageHistoryItem Create(string operation, string prompt, string? editPrompt, string? sourceImagePath, AppSettings settings, GeneratedImageResult result)
	{
		DateTimeOffset now = DateTimeOffset.Now;
		string text = NormalizeFormat(result.OutputFormat ?? settings.OutputFormat);
		string text2 = Guid.NewGuid().ToString("N");
		string path = $"{now:yyyyMMdd-HHmmss}-{operation}-{text2}.{text}";
		return new ImageHistoryItem
		{
			Id = text2,
			Operation = operation,
			Prompt = prompt,
			EditPrompt = editPrompt,
			Model = settings.Model,
			Size = settings.Size,
			Quality = settings.Quality,
			OutputFormat = text,
			SourceImagePath = sourceImagePath,
			CreatedAt = now,
			ImagePath = Path.Combine(AppPaths.ImageDirectory, path)
		};
	}

	private static string NormalizeFormat(string value)
	{
		string text = value.Trim().TrimStart('.').ToLowerInvariant();
		if (!(text == "jpg"))
		{
			return text;
		}
		return "jpeg";
	}
}
