namespace HaoImg.Models;

public sealed class GeneratedImageResult
{
	public required byte[] ImageBytes { get; init; }

	public string? RevisedPrompt { get; init; }

	public string? OutputFormat { get; init; }
}
