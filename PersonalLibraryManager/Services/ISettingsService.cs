using PersonalLibraryManager.Models;

namespace PersonalLibraryManager.Services;

/// <summary>
/// 설정 서비스 인터페이스
/// </summary>
public interface ISettingsService
{
    /// <summary>
    /// 현재 설정을 가져옵니다
    /// </summary>
    AppSettings GetSettings();

    /// <summary>
    /// 설정을 저장합니다
    /// </summary>
    Task SaveSettingsAsync(AppSettings settings);

    /// <summary>
    /// 카카오 API 키가 설정되어 있는지 확인합니다
    /// </summary>
    bool HasKakaoApiKey();

    /// <summary>
    /// 네이버 API 키가 설정되어 있는지 확인합니다
    /// </summary>
    bool HasNaverApiKey();

    /// <summary>
    /// 현재 선택된 API의 키가 설정되어 있는지 확인합니다
    /// </summary>
    bool HasSelectedApiKey();

    /// <summary>
    /// 선택된 API 제공자를 가져옵니다
    /// </summary>
    BookSearchApiProvider GetSelectedApiProvider();
}
