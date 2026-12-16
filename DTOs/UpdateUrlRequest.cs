
namespace UrlShortener.API.DTOs;

public class UpdateUrlRequest
{
    public string OriginalUrl { get; set; } = string.Empty;

    public DateTime? ExpiryDate { get; set; }
}
