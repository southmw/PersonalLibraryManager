using System.Text.Json.Serialization;

namespace PersonalLibraryManager.Models;

/// <summary>
/// 카카오 책 검색 API 응답 모델
/// </summary>
public class KakaoBookResponse
{
    [JsonPropertyName("meta")]
    public KakaoMeta? Meta { get; set; }

    [JsonPropertyName("documents")]
    public List<KakaoBookDocument>? Documents { get; set; }
}

/// <summary>
/// 카카오 API 메타 정보
/// </summary>
public class KakaoMeta
{
    [JsonPropertyName("total_count")]
    public int TotalCount { get; set; }

    [JsonPropertyName("pageable_count")]
    public int PageableCount { get; set; }

    [JsonPropertyName("is_end")]
    public bool IsEnd { get; set; }
}

/// <summary>
/// 카카오 책 검색 결과 문서
/// </summary>
public class KakaoBookDocument
{
    [JsonPropertyName("title")]
    public string? Title { get; set; }

    [JsonPropertyName("contents")]
    public string? Contents { get; set; }

    [JsonPropertyName("url")]
    public string? Url { get; set; }

    [JsonPropertyName("isbn")]
    public string? Isbn { get; set; }

    [JsonPropertyName("datetime")]
    public string? Datetime { get; set; }

    [JsonPropertyName("authors")]
    public List<string>? Authors { get; set; }

    [JsonPropertyName("publisher")]
    public string? Publisher { get; set; }

    [JsonPropertyName("translators")]
    public List<string>? Translators { get; set; }

    [JsonPropertyName("price")]
    public int Price { get; set; }

    [JsonPropertyName("sale_price")]
    public int SalePrice { get; set; }

    [JsonPropertyName("thumbnail")]
    public string? Thumbnail { get; set; }

    [JsonPropertyName("status")]
    public string? Status { get; set; }
}
