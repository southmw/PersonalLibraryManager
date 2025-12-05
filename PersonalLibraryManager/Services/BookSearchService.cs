using System.IO;
using System.Net.Http;
using System.Net.Http.Json;
using PersonalLibraryManager.Models;

namespace PersonalLibraryManager.Services;

/// <summary>
/// 카카오 책 검색 API를 사용한 도서 검색 서비스
/// </summary>
public class KakaoBookSearchService : IBookSearchService
{
    private readonly HttpClient _httpClient;
    private readonly ISettingsService _settingsService;
    private const string KakaoApiBaseUrl = "https://dapi.kakao.com/v3/search/book";

    public KakaoBookSearchService(HttpClient httpClient, ISettingsService settingsService)
    {
        _httpClient = httpClient;
        _settingsService = settingsService;
    }

    public async Task<List<BookSearchResult>> SearchByTitleAsync(string title, int maxResults = 10)
    {
        if (string.IsNullOrWhiteSpace(title))
            return new List<BookSearchResult>();

        var apiKey = _settingsService.GetSettings().KakaoRestApiKey;
        if (string.IsNullOrWhiteSpace(apiKey))
            throw new InvalidOperationException("카카오 API 키가 설정되지 않았습니다. 설정에서 API 키를 입력해주세요.");

        var query = Uri.EscapeDataString(title);
        var url = $"{KakaoApiBaseUrl}?query={query}&target=title&size={maxResults}";

        var request = new HttpRequestMessage(HttpMethod.Get, url);
        request.Headers.Add("Authorization", $"KakaoAK {apiKey}");

        var response = await _httpClient.SendAsync(request);
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<KakaoBookResponse>();

        if (result?.Documents == null || result.Documents.Count == 0)
            return new List<BookSearchResult>();

        return result.Documents.Select(ConvertToSearchResult).ToList();
    }

    public async Task<BookSearchResult?> SearchByIsbnAsync(string isbn)
    {
        if (string.IsNullOrWhiteSpace(isbn))
            return null;

        var apiKey = _settingsService.GetSettings().KakaoRestApiKey;
        if (string.IsNullOrWhiteSpace(apiKey))
            throw new InvalidOperationException("카카오 API 키가 설정되지 않았습니다. 설정에서 API 키를 입력해주세요.");

        // ISBN에서 하이픈 제거
        var cleanIsbn = isbn.Replace("-", "").Trim();
        var query = Uri.EscapeDataString(cleanIsbn);
        var url = $"{KakaoApiBaseUrl}?query={query}&target=isbn&size=1";

        var request = new HttpRequestMessage(HttpMethod.Get, url);
        request.Headers.Add("Authorization", $"KakaoAK {apiKey}");

        var response = await _httpClient.SendAsync(request);
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<KakaoBookResponse>();

        if (result?.Documents == null || result.Documents.Count == 0)
            return null;

        return ConvertToSearchResult(result.Documents[0]);
    }

    public async Task<bool> TestConnectionAsync()
    {
        try
        {
            var apiKey = _settingsService.GetSettings().KakaoRestApiKey;
            if (string.IsNullOrWhiteSpace(apiKey))
                return false;

            // 간단한 테스트 검색
            var url = $"{KakaoApiBaseUrl}?query=test&size=1";
            var request = new HttpRequestMessage(HttpMethod.Get, url);
            request.Headers.Add("Authorization", $"KakaoAK {apiKey}");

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

    private static BookSearchResult ConvertToSearchResult(KakaoBookDocument doc)
    {
        // ISBN 처리: 공백으로 구분된 경우 13자리 ISBN 우선
        var isbn = string.Empty;
        if (!string.IsNullOrWhiteSpace(doc.Isbn))
        {
            var isbns = doc.Isbn.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            // 13자리 ISBN 우선 선택
            isbn = isbns.FirstOrDefault(i => i.Length == 13) ?? isbns.FirstOrDefault() ?? string.Empty;
        }

        // 출판일 파싱
        DateTime? publicationDate = null;
        if (!string.IsNullOrWhiteSpace(doc.Datetime))
        {
            if (DateTime.TryParse(doc.Datetime, out var parsed))
                publicationDate = parsed;
        }

        return new BookSearchResult
        {
            Title = doc.Title ?? string.Empty,
            Authors = doc.Authors != null ? string.Join(", ", doc.Authors) : string.Empty,
            Publisher = doc.Publisher ?? string.Empty,
            ISBN = isbn,
            PublicationDate = publicationDate,
            ThumbnailUrl = doc.Thumbnail ?? string.Empty,
            Description = doc.Contents ?? string.Empty,
            Price = doc.Price > 0 ? doc.Price : null,
            SalePrice = doc.SalePrice > 0 ? doc.SalePrice : null,
            Url = doc.Url ?? string.Empty,
            Translators = doc.Translators != null ? string.Join(", ", doc.Translators) : string.Empty,
            Status = doc.Status ?? string.Empty
        };
    }
}
