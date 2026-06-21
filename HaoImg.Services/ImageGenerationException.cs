using System;

namespace HaoImg.Services;

public sealed class ImageGenerationException : Exception
{
	public ImageGenerationException(string message)
		: base(message)
	{
	}
}
