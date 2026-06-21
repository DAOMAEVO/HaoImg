using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using HaoImg.Models;

namespace HaoImg.Services;

public sealed class ImageGenerationService
{
	private static readonly HttpClient HttpClient = new HttpClient
	{
		Timeout = TimeSpan.FromMinutes(5L)
	};

	public async Task<GeneratedImageResult> GenerateAsync(AppSettings settings, string prompt, CancellationToken cancellationToken)
	{
		Uri requestUri = BuildEndpoint(settings.BaseUrl, "images/generations");
		Dictionary<string, object> dictionary = new Dictionary<string, object>
		{
			["model"] = settings.Model,
			["prompt"] = prompt,
			["n"] = 1,
			["size"] = settings.Size
		};
		AddImageOptions(dictionary, settings);
		using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, requestUri)
		{
			Content = new StringContent(JsonSerializer.Serialize(dictionary), Encoding.UTF8, "application/json")
		};
		ApplyAuthorization(request, settings.ApiKey);
		using HttpResponseMessage response = await HttpClient.SendAsync(request, cancellationToken);
		return await ReadImageResponseAsync(response, cancellationToken);
	}

	public async Task<GeneratedImageResult> EditAsync(AppSettings settings, string imagePath, string prompt, CancellationToken cancellationToken)
	{
		if (!File.Exists(imagePath))
		{
			throw new ImageGenerationException("当前图片文件不存在。");
		}
		Uri requestUri = BuildEndpoint(settings.BaseUrl, "images/edits");
		GeneratedImageResult result;
		await using (FileStream fileStream = File.OpenRead(imagePath))
		{
			using MultipartFormDataContent form = new MultipartFormDataContent();
			form.Add(new StringContent(settings.Model), "model");
			form.Add(new StringContent(prompt), "prompt");
			form.Add(new StringContent("1"), "n");
			form.Add(new StringContent(settings.Size), "size");
			form.Add(new StringContent(settings.Quality), "quality");
			form.Add(new StringContent(settings.OutputFormat), "output_format");
			StreamContent streamContent = new StreamContent(fileStream);
			streamContent.Headers.ContentType = new MediaTypeHeaderValue(GetMimeType(imagePath));
			form.Add(streamContent, "image[]", Path.GetFileName(imagePath));
			using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, requestUri)
			{
				Content = form
			};
			ApplyAuthorization(request, settings.ApiKey);
			using HttpResponseMessage response = await HttpClient.SendAsync(request, cancellationToken);
			result = await ReadImageResponseAsync(response, cancellationToken);
		}
		return result;
	}

	public async Task TestConnectionAsync(AppSettings settings, CancellationToken cancellationToken)
	{
		Uri requestUri = BuildEndpoint(settings.BaseUrl, "models");
		using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, requestUri);
		ApplyAuthorization(request, settings.ApiKey);
		using HttpResponseMessage response = await HttpClient.SendAsync(request, cancellationToken);
		string text = await response.Content.ReadAsStringAsync(cancellationToken);
		if (!response.IsSuccessStatusCode)
		{
			throw new ImageGenerationException(BuildErrorMessage(response, text));
		}
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new ImageGenerationException("连接成功，但后端返回了空响应。");
		}
	}

	private static void AddImageOptions(Dictionary<string, object?> body, AppSettings settings)
	{
		if (settings.Model.StartsWith("dall-e", StringComparison.OrdinalIgnoreCase))
		{
			body["response_format"] = "b64_json";
			body["quality"] = ((settings.Quality == "auto") ? null : settings.Quality);
			body["style"] = null;
		}
		else
		{
			body["quality"] = settings.Quality;
			body["output_format"] = settings.OutputFormat;
		}
	}

	private static async Task<GeneratedImageResult> ReadImageResponseAsync(HttpResponseMessage response, CancellationToken cancellationToken)
	{
		string text = await response.Content.ReadAsStringAsync(cancellationToken);
		if (!response.IsSuccessStatusCode)
		{
			throw new ImageGenerationException(BuildErrorMessage(response, text));
		}
		try
		{
			using JsonDocument document = JsonDocument.Parse(text);
			JsonElement rootElement = document.RootElement;
			JsonElement imageElement = GetImageElement(rootElement);
			JsonElement value;
			string outputFormat = (rootElement.TryGetProperty("output_format", out value) ? value.GetString() : null);
			JsonElement value2;
			string revisedPrompt = (imageElement.TryGetProperty("revised_prompt", out value2) ? value2.GetString() : null);
			if (imageElement.TryGetProperty("b64_json", out var value3))
			{
				string text2 = value3.GetString();
				if (!string.IsNullOrWhiteSpace(text2))
				{
					return new GeneratedImageResult
					{
						ImageBytes = Convert.FromBase64String(text2),
						RevisedPrompt = revisedPrompt,
						OutputFormat = outputFormat
					};
				}
			}
			if (imageElement.TryGetProperty("url", out var value4))
			{
				string text3 = value4.GetString();
				if (!string.IsNullOrWhiteSpace(text3))
				{
					byte[] imageBytes = await HttpClient.GetByteArrayAsync(text3, cancellationToken);
					return new GeneratedImageResult
					{
						ImageBytes = imageBytes,
						RevisedPrompt = revisedPrompt,
						OutputFormat = outputFormat
					};
				}
			}
		}
		catch (JsonException ex)
		{
			throw new ImageGenerationException("后端返回了无法解析的 JSON：" + ex.Message);
		}
		catch (FormatException ex2)
		{
			throw new ImageGenerationException("后端返回的图片 Base64 无效：" + ex2.Message);
		}
		throw new ImageGenerationException("后端响应中没有找到图片数据。");
	}

	private static JsonElement GetImageElement(JsonElement root)
	{
		if (root.TryGetProperty("data", out var value) && value.ValueKind == JsonValueKind.Array && value.GetArrayLength() > 0)
		{
			return value[0];
		}
		return root;
	}

	private static Uri BuildEndpoint(string baseUrl, string relativePath)
	{
		string text = baseUrl.Trim();
		if (!Uri.TryCreate(text, UriKind.Absolute, out Uri result))
		{
			throw new ImageGenerationException("Base URL 无效。");
		}
		string value = result.AbsolutePath.TrimEnd('/');
		string text2 = text.TrimEnd('/');
		if (string.IsNullOrWhiteSpace(value))
		{
			text2 += "/v1";
		}
		return new Uri(text2 + "/" + relativePath);
	}

	private static void ApplyAuthorization(HttpRequestMessage request, string apiKey)
	{
		request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
		request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
	}

	private static string BuildErrorMessage(HttpResponseMessage response, string responseBody)
	{
		string value = responseBody;
		try
		{
			using JsonDocument jsonDocument = JsonDocument.Parse(responseBody);
			if (jsonDocument.RootElement.TryGetProperty("error", out var value2) && value2.TryGetProperty("message", out var value3))
			{
				value = value3.GetString() ?? responseBody;
			}
		}
		catch (JsonException)
		{
		}
		return $"API 请求失败（HTTP {(int)response.StatusCode}）：{value}";
	}

	private static string GetMimeType(string path)
	{
		switch (Path.GetExtension(path).ToLowerInvariant())
		{
		case ".jpg":
		case ".jpeg":
			return "image/jpeg";
		case ".webp":
			return "image/webp";
		default:
			return "image/png";
		}
	}
}
