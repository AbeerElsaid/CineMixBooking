using Microsoft.AspNetCore.Mvc;

namespace CineMixBooking.Helpers;

public static class ImagePathHelper
{
    // Fallback images for different entity types
    private static readonly Dictionary<string, string> FallbackImages = new()
    {
        { "movies", "https://images.unsplash.com/photo-1489599849927-2ee91cede3ba?w=500&h=750&fit=crop" },
        { "cinemas", "https://images.unsplash.com/photo-1517457373614-b7152f800fd1?w=500&h=400&fit=crop" },
        { "actors", "https://images.unsplash.com/photo-1507003211169-0a1dd7228f2d?w=400&h=400&fit=crop" }
    };

    public static string GetUrl(IUrlHelper urlHelper, string folder, string? imagePath)
    {
        if (string.IsNullOrWhiteSpace(imagePath))
        {
            return GetFallbackUrl(folder);
        }

        // If it's already an external URL, return it as-is
        if (Uri.TryCreate(imagePath, UriKind.Absolute, out var uri) &&
            (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps))
        {
            return imagePath;
        }

        // If it starts with / or ~/, use Content to resolve it
        if (imagePath.StartsWith('/') || imagePath.StartsWith("~/", StringComparison.Ordinal))
        {
            return urlHelper.Content(imagePath) ?? GetFallbackUrl(folder);
        }

        // Otherwise, construct the path relative to images folder
        return urlHelper.Content($"~/images/{folder}/{imagePath}") ?? GetFallbackUrl(folder);
    }

    public static string GetFallbackUrl(string folder)
    {
        return FallbackImages.TryGetValue(folder.ToLower(), out var url) 
            ? url 
            : "https://images.unsplash.com/photo-1489599849927-2ee91cede3ba?w=500&fit=crop";
    }
}