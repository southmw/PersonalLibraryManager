namespace PersonalLibraryManager.Models;

/// <summary>
/// 도서 검색 API 제공자
/// </summary>
public enum BookSearchApiProvider
{
    Kakao = 0,
    Naver = 1
}

/// <summary>
/// API 제공자 표시용 아이템
/// </summary>
public record ApiProviderItem(string DisplayName, BookSearchApiProvider Provider);
