namespace PersonalLibraryManager.Models;

/// <summary>
/// 애플리케이션 설정 모델
/// </summary>
public class AppSettings
{
    /// <summary>
    /// 카카오 REST API 키
    /// </summary>
    public string KakaoRestApiKey { get; set; } = string.Empty;

    /// <summary>
    /// 네이버 Client ID
    /// </summary>
    public string NaverClientId { get; set; } = string.Empty;

    /// <summary>
    /// 네이버 Client Secret
    /// </summary>
    public string NaverClientSecret { get; set; } = string.Empty;

    /// <summary>
    /// 선택된 API 제공자
    /// </summary>
    public BookSearchApiProvider SelectedApiProvider { get; set; } = BookSearchApiProvider.Kakao;

    /// <summary>
    /// 데이터베이스 설정
    /// </summary>
    public DatabaseSettings DatabaseSettings { get; set; } = new();
}
