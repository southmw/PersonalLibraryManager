using System.IO;
using System.Text.Json;
using PersonalLibraryManager.Models;

namespace PersonalLibraryManager.Services;

/// <summary>
/// 설정 서비스 구현 - JSON 파일로 설정 저장/로드
/// </summary>
public class SettingsService : ISettingsService
{
    private readonly string _settingsFilePath;
    private AppSettings _currentSettings;
    private static readonly JsonSerializerOptions _jsonOptions = new()
    {
        WriteIndented = true
    };

    public SettingsService()
    {
        // %APPDATA%/PersonalLibraryManager/settings.json
        var appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        var appFolder = Path.Combine(appDataPath, "PersonalLibraryManager");

        // 폴더가 없으면 생성
        if (!Directory.Exists(appFolder))
        {
            Directory.CreateDirectory(appFolder);
        }

        _settingsFilePath = Path.Combine(appFolder, "settings.json");
        _currentSettings = LoadSettings();
    }

    public AppSettings GetSettings()
    {
        return _currentSettings;
    }

    public async Task SaveSettingsAsync(AppSettings settings)
    {
        _currentSettings = settings;
        var json = JsonSerializer.Serialize(settings, _jsonOptions);
        await File.WriteAllTextAsync(_settingsFilePath, json);
    }

    public bool HasKakaoApiKey()
    {
        return !string.IsNullOrWhiteSpace(_currentSettings.KakaoRestApiKey);
    }

    public bool HasNaverApiKey()
    {
        return !string.IsNullOrWhiteSpace(_currentSettings.NaverClientId) &&
               !string.IsNullOrWhiteSpace(_currentSettings.NaverClientSecret);
    }

    public bool HasSelectedApiKey()
    {
        return _currentSettings.SelectedApiProvider switch
        {
            BookSearchApiProvider.Kakao => HasKakaoApiKey(),
            BookSearchApiProvider.Naver => HasNaverApiKey(),
            _ => false
        };
    }

    public BookSearchApiProvider GetSelectedApiProvider()
    {
        return _currentSettings.SelectedApiProvider;
    }

    private AppSettings LoadSettings()
    {
        try
        {
            if (File.Exists(_settingsFilePath))
            {
                var json = File.ReadAllText(_settingsFilePath);
                return JsonSerializer.Deserialize<AppSettings>(json) ?? new AppSettings();
            }
        }
        catch
        {
            // 파일 읽기 실패 시 기본 설정 반환
        }

        return new AppSettings();
    }
}
