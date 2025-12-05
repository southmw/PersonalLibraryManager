namespace PersonalLibraryManager.Models;

/// <summary>
/// 도서 검색 결과 모델
/// </summary>
public class BookSearchResult
{
    /// <summary>
    /// 도서 제목
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// 저자 (여러 명일 경우 쉼표로 구분)
    /// </summary>
    public string Authors { get; set; } = string.Empty;

    /// <summary>
    /// 출판사
    /// </summary>
    public string Publisher { get; set; } = string.Empty;

    /// <summary>
    /// ISBN (13자리 우선, 없으면 10자리)
    /// </summary>
    public string ISBN { get; set; } = string.Empty;

    /// <summary>
    /// 출판일
    /// </summary>
    public DateTime? PublicationDate { get; set; }

    /// <summary>
    /// 표지 이미지 URL
    /// </summary>
    public string ThumbnailUrl { get; set; } = string.Empty;

    /// <summary>
    /// 도서 소개
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// 정가
    /// </summary>
    public int? Price { get; set; }

    /// <summary>
    /// 판매가
    /// </summary>
    public int? SalePrice { get; set; }

    /// <summary>
    /// 상품 URL (카카오/다음 책 페이지)
    /// </summary>
    public string Url { get; set; } = string.Empty;

    /// <summary>
    /// 번역자 (여러 명일 경우 쉼표로 구분)
    /// </summary>
    public string Translators { get; set; } = string.Empty;

    /// <summary>
    /// 판매 상태 (정상, 품절, 절판 등)
    /// </summary>
    public string Status { get; set; } = string.Empty;

    /// <summary>
    /// 표시용 문자열 (제목 + 저자)
    /// </summary>
    public string DisplayText => $"{Title} - {Authors}";
}
