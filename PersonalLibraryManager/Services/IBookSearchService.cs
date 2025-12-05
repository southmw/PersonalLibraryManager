using PersonalLibraryManager.Models;

namespace PersonalLibraryManager.Services;

/// <summary>
/// 도서 검색 서비스 인터페이스
/// </summary>
public interface IBookSearchService
{
    /// <summary>
    /// 제목으로 도서를 검색합니다
    /// </summary>
    /// <param name="title">검색할 제목</param>
    /// <param name="maxResults">최대 결과 수 (기본 10)</param>
    /// <returns>검색 결과 목록</returns>
    Task<List<BookSearchResult>> SearchByTitleAsync(string title, int maxResults = 10);

    /// <summary>
    /// ISBN으로 도서를 검색합니다
    /// </summary>
    /// <param name="isbn">ISBN 번호</param>
    /// <returns>검색 결과 (없으면 null)</returns>
    Task<BookSearchResult?> SearchByIsbnAsync(string isbn);

    /// <summary>
    /// API 연결을 테스트합니다
    /// </summary>
    /// <returns>연결 성공 여부</returns>
    Task<bool> TestConnectionAsync();

    /// <summary>
    /// 이미지 URL에서 이미지를 다운로드하여 로컬에 저장합니다
    /// </summary>
    /// <param name="imageUrl">이미지 URL</param>
    /// <param name="fileName">저장할 파일명 (확장자 제외)</param>
    /// <returns>저장된 파일 경로</returns>
    Task<string?> DownloadCoverImageAsync(string imageUrl, string fileName);
}
