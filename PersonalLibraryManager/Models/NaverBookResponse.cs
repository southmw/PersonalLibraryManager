using System.Text.Json.Serialization;

namespace PersonalLibraryManager.Models;

/// <summary>
/// 네이버 책 검색 API 응답 모델
/// </summary>
public class NaverBookResponse
{
    [JsonPropertyName("lastBuildDate")]
    public string? LastBuildDate { get; set; }

    [JsonPropertyName("total")]
    public int Total { get; set; }

    [JsonPropertyName("start")]
    public int Start { get; set; }

    [JsonPropertyName("display")]
    public int Display { get; set; }

    [JsonPropertyName("items")]
    public List<NaverBookItem>? Items { get; set; }
}

/// <summary>
/// 네이버 책 검색 API 개별 아이템
/// </summary>
public class NaverBookItem
{
    [JsonPropertyName("title")]
    public string? Title { get; set; }

    [JsonPropertyName("link")]
    public string? Link { get; set; }

    [JsonPropertyName("image")]
    public string? Image { get; set; }

    [JsonPropertyName("author")]
    public string? Author { get; set; }

    [JsonPropertyName("discount")]
    public string? Discount { get; set; }

    [JsonPropertyName("publisher")]
    public string? Publisher { get; set; }

    [JsonPropertyName("pubdate")]
    public string? Pubdate { get; set; }

    [JsonPropertyName("isbn")]
    public string? Isbn { get; set; }

    [JsonPropertyName("description")]
    public string? Description { get; set; }
}
