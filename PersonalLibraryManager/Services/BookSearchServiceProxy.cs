using PersonalLibraryManager.Models;

namespace PersonalLibraryManager.Services;

/// <summary>
/// 도서 검색 서비스 프록시 - 설정에 따라 적절한 API 구현체를 선택
/// </summary>
public class BookSearchServiceProxy : IBookSearchService
{
    private readonly ISettingsService _settingsService;
    private readonly KakaoBookSearchService _kakaoService;
    private readonly NaverBookSearchService _naverService;

    public BookSearchServiceProxy(
        ISettingsService settingsService,
        KakaoBookSearchService kakaoService,
        NaverBookSearchService naverService)
    {
        _settingsService = settingsService;
        _kakaoService = kakaoService;
        _naverService = naverService;
    }

    /// <summary>
    /// 현재 설정된 API 제공자에 맞는 서비스 반환
    /// </summary>
    private IBookSearchService GetCurrentService()
    {
        var provider = _settingsService.GetSelectedApiProvider();
        return provider switch
        {
            BookSearchApiProvider.Naver => _naverService,
            _ => _kakaoService
        };
    }

    public Task<List<BookSearchResult>> SearchByTitleAsync(string title, int maxResults = 10)
        => GetCurrentService().SearchByTitleAsync(title, maxResults);

    public Task<BookSearchResult?> SearchByIsbnAsync(string isbn)
        => GetCurrentService().SearchByIsbnAsync(isbn);

    public Task<bool> TestConnectionAsync()
        => GetCurrentService().TestConnectionAsync();

    public Task<string?> DownloadCoverImageAsync(string imageUrl, string fileName)
        => GetCurrentService().DownloadCoverImageAsync(imageUrl, fileName);
}
