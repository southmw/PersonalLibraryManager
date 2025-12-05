using System.Globalization;
using System.IO;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.RegularExpressions;
using PersonalLibraryManager.Models;

namespace PersonalLibraryManager.Services;

/// <summary>
/// 네이버 책 검색 API를 사용한 도서 검색 서비스
/// </summary>
public partial class NaverBookSearchService : IBookSearchService
{
    private readonly HttpClient _httpClient;
    private readonly ISettingsService _settingsService;
    private const string NaverApiBaseUrl = "https://openapi.naver.com/v1/search/book.json";

    public NaverBookSearchService(HttpClient httpClient, ISettingsService settingsService)
    {
        _httpClient = httpClient;
        _settingsService = settingsService;
    }

    public async Task<List<BookSearchResult>> SearchByTitleAsync(string title, int maxResults = 10)
    {
        if (string.IsNullOrWhiteSpace(title))
            return new List<BookSearchResult>();

        var settings = _settingsService.GetSettings();
        if (string.IsNullOrWhiteSpace(settings.NaverClientId) || string.IsNullOrWhiteSpace(settings.NaverClientSecret))
            throw new InvalidOperationException("네이버 API 키가 설정되지 않았습니다. 설정에서 API 키를 입력해주세요.");

        var query = Uri.EscapeDataString(title);
        var url = $"{NaverApiBaseUrl}?query={query}&display={maxResults}";

        var request = new HttpRequestMessage(HttpMethod.Get, url);
        request.Headers.Add("X-Naver-Client-Id", settings.NaverClientId);
        request.Headers.Add("X-Naver-Client-Secret", settings.NaverClientSecret);

        var response = await _httpClient.SendAsync(request);
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<NaverBookResponse>();

        if (result?.Items == null || result.Items.Count == 0)
            return new List<BookSearchResult>();

        return result.Items.Select(ConvertToSearchResult).ToList();
    }

    public async Task<BookSearchResult?> SearchByIsbnAsync(string isbn)
    {
        if (string.IsNullOrWhiteSpace(isbn))
            return null;

        var settings = _settingsService.GetSettings();
        if (string.IsNullOrWhiteSpace(settings.NaverClientId) || string.IsNullOrWhiteSpace(settings.NaverClientSecret))
            throw new InvalidOperationException("네이버 API 키가 설정되지 않았습니다. 설정에서 API 키를 입력해주세요.");

        // ISBN에서 하이픈 제거
        var cleanIsbn = isbn.Replace("-", "").Trim();
        var query = Uri.EscapeDataString(cleanIsbn);
        // 네이버는 d_isbn 파라미터로 ISBN 검색
        var url = $"{NaverApiBaseUrl}?query={query}&d_isbn={query}&display=1";

        var request = new HttpRequestMessage(HttpMethod.Get, url);
        request.Headers.Add("X-Naver-Client-Id", settings.NaverClientId);
        request.Headers.Add("X-Naver-Client-Secret", settings.NaverClientSecret);

        var response = await _httpClient.SendAsync(request);
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<NaverBookResponse>();

        if (result?.Items == null || result.Items.Count == 0)
            return null;

        return ConvertToSearchResult(result.Items[0]);
    }

    public async Task<bool> TestConnectionAsync()
    {
        try
        {
            var settings = _settingsService.GetSettings();
            if (string.IsNullOrWhiteSpace(settings.NaverClientId) || string.IsNullOrWhiteSpace(settings.NaverClientSecret))
                return false;

            // 간단한 테스트 검색
            var url = $"{NaverApiBaseUrl}?query=test&display=1";
            var request = new HttpRequestMessage(HttpMethod.Get, url);
            request.Headers.Add("X-Naver-Client-Id", settings.NaverClientId);
            request.Headers.Add("X-Naver-Client-Secret", settings.NaverClientSecret);

            var response = await _httpClient.SendAsync(request);
            return response.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }

    public async Task<string?> DownloadCoverImageAsync(string imageUrl, string fileName)
    {
        if (string.IsNullOrWhiteSpace(imageUrl))
            return null;

        try
        {
            // 이미지 저장 폴더 설정
            var appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            var imagesFolder = Path.Combine(appDataPath, "PersonalLibraryManager", "Images");

            if (!Directory.Exists(imagesFolder))
                Directory.CreateDirectory(imagesFolder);

            // 이미지 다운로드
            var imageBytes = await _httpClient.GetByteArrayAsync(imageUrl);

            // 확장자 결정 (URL 또는 기본 jpg)
            var extension = ".jpg";
            if (imageUrl.Contains(".png", StringComparison.OrdinalIgnoreCase))
                extension = ".png";
            else if (imageUrl.Contains(".gif", StringComparison.OrdinalIgnoreCase))
                extension = ".gif";

            // 파일명에서 유효하지 않은 문자 제거
            var safeFileName = string.Join("_", fileName.Split(Path.GetInvalidFileNameChars()));
            var filePath = Path.Combine(imagesFolder, $"{safeFileName}_{DateTime.Now:yyyyMMddHHmmss}{extension}");

            await File.WriteAllBytesAsync(filePath, imageBytes);

            return filePath;
        }
        catch
        {
            return null;
        }
    }

    private static BookSearchResult ConvertToSearchResult(NaverBookItem item)
    {
        // HTML 태그 제거 (<b>, </b> 등)
        var title = RemoveHtmlTags(item.Title ?? string.Empty);
        var description = RemoveHtmlTags(item.Description ?? string.Empty);

        // 저자: ^ 구분자로 여러 저자 구분됨 -> 쉼표로 변환
        var authors = (item.Author ?? string.Empty).Replace("^", ", ").Trim();
        if (authors.EndsWith(","))
            authors = authors[..^1].Trim();

        // ISBN 처리: 공백으로 구분된 경우 13자리 ISBN 우선
        var isbn = string.Empty;
        if (!string.IsNullOrWhiteSpace(item.Isbn))
        {
            var isbns = item.Isbn.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            isbn = isbns.FirstOrDefault(i => i.Length == 13) ?? isbns.FirstOrDefault() ?? string.Empty;
        }

        // 출판일 파싱: YYYYMMDD 형식
        DateTime? publicationDate = null;
        if (!string.IsNullOrWhiteSpace(item.Pubdate) && item.Pubdate.Length == 8)
        {
            if (DateTime.TryParseExact(item.Pubdate, "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsed))
                publicationDate = parsed;
        }

        // 할인가 파싱
        int? salePrice = null;
        if (!string.IsNullOrWhiteSpace(item.Discount) && int.TryParse(item.Discount, out var discount))
            salePrice = discount;

        return new BookSearchResult
        {
            Title = title,
            Authors = authors,
            Publisher = item.Publisher ?? string.Empty,
            ISBN = isbn,
            PublicationDate = publicationDate,
            ThumbnailUrl = item.Image ?? string.Empty,
            Description = description,
            Price = null, // 네이버 API에는 정가 없음
            SalePrice = salePrice,
            Url = item.Link ?? string.Empty,
            Translators = string.Empty, // 네이버 API에는 번역자 정보 없음
            Status = string.Empty // 네이버 API에는 판매상태 없음
        };
    }

    /// <summary>
    /// HTML 태그 제거
    /// </summary>
    private static string RemoveHtmlTags(string input)
    {
        if (string.IsNullOrEmpty(input))
            return string.Empty;

        return HtmlTagRegex().Replace(input, string.Empty);
    }

    [GeneratedRegex("<[^>]+>")]
    private static partial Regex HtmlTagRegex();
}
