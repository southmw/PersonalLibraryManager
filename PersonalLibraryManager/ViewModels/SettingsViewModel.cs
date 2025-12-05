using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using PersonalLibraryManager.Models;
using PersonalLibraryManager.Services;

namespace PersonalLibraryManager.ViewModels;

public partial class SettingsViewModel : ObservableObject
{
    private readonly ISettingsService _settingsService;
    private readonly IBookSearchService _bookSearchService;

    [ObservableProperty]
    private string _kakaoApiKey = string.Empty;

    [ObservableProperty]
    private string _naverClientId = string.Empty;

    [ObservableProperty]
    private string _naverClientSecret = string.Empty;

    [ObservableProperty]
    private ApiProviderItem _selectedApiProvider = null!;

    [ObservableProperty]
    private string _testStatus = string.Empty;

    [ObservableProperty]
    private bool _isTesting;

    [ObservableProperty]
    private bool _isSaving;

    // 데이터베이스 설정
    [ObservableProperty]
    private DatabaseProviderItem _selectedDatabaseProvider = null!;

    [ObservableProperty]
    private string _sqliteFilePath = "Library.db";

    [ObservableProperty]
    private string _dbServer = "localhost";

    [ObservableProperty]
    private string _dbPort = string.Empty;

    [ObservableProperty]
    private string _dbName = "PersonalLibrary";

    [ObservableProperty]
    private string _dbUsername = string.Empty;

    [ObservableProperty]
    private string _dbPassword = string.Empty;

    [ObservableProperty]
    private string _dbTestStatus = string.Empty;

    [ObservableProperty]
    private bool _isDbTesting;

    /// <summary>
    /// SQLite 선택 여부
    /// </summary>
    public bool IsSQLite => SelectedDatabaseProvider?.Provider == DatabaseProvider.SQLite;

    /// <summary>
    /// 서버 DB 선택 여부 (SqlServer/PostgreSQL/MySQL)
    /// </summary>
    public bool IsServerDatabase => SelectedDatabaseProvider?.Provider != DatabaseProvider.SQLite;

    /// <summary>
    /// API 제공자 선택 목록
    /// </summary>
    public List<ApiProviderItem> ApiProviderItems { get; } = new()
    {
        new ApiProviderItem("카카오", BookSearchApiProvider.Kakao),
        new ApiProviderItem("네이버", BookSearchApiProvider.Naver)
    };

    /// <summary>
    /// 데이터베이스 제공자 선택 목록
    /// </summary>
    public List<DatabaseProviderItem> DatabaseProviderItems { get; } = new()
    {
        new DatabaseProviderItem("SQLite (기본)", DatabaseProvider.SQLite),
        new DatabaseProviderItem("SQL Server", DatabaseProvider.SqlServer),
        new DatabaseProviderItem("PostgreSQL", DatabaseProvider.PostgreSQL),
        new DatabaseProviderItem("MySQL", DatabaseProvider.MySQL)
    };

    public SettingsViewModel(ISettingsService settingsService, IBookSearchService bookSearchService)
    {
        _settingsService = settingsService;
        _bookSearchService = bookSearchService;

        // 기존 설정 로드
        var settings = _settingsService.GetSettings();
        KakaoApiKey = settings.KakaoRestApiKey;
        NaverClientId = settings.NaverClientId;
        NaverClientSecret = settings.NaverClientSecret;
        SelectedApiProvider = ApiProviderItems.First(x => x.Provider == settings.SelectedApiProvider);

        // 데이터베이스 설정 로드
        var dbSettings = settings.DatabaseSettings;
        SelectedDatabaseProvider = DatabaseProviderItems.First(x => x.Provider == dbSettings.Provider);
        SqliteFilePath = dbSettings.SqliteFilePath;
        DbServer = dbSettings.Server;
        DbPort = dbSettings.Port > 0 ? dbSettings.Port.ToString() : string.Empty;
        DbName = dbSettings.Database;
        DbUsername = dbSettings.Username;
        DbPassword = dbSettings.Password;
    }

    partial void OnSelectedDatabaseProviderChanged(DatabaseProviderItem value)
    {
        OnPropertyChanged(nameof(IsSQLite));
        OnPropertyChanged(nameof(IsServerDatabase));

        // 기본 포트 설정
        if (string.IsNullOrEmpty(DbPort) && value != null)
        {
            DbPort = value.Provider switch
            {
                DatabaseProvider.SqlServer => "1433",
                DatabaseProvider.PostgreSQL => "5432",
                DatabaseProvider.MySQL => "3306",
                _ => string.Empty
            };
        }
    }

    [RelayCommand]
    private async Task SaveSettingsAsync()
    {
        IsSaving = true;
        try
        {
            var currentSettings = _settingsService.GetSettings();
            var dbChanged = currentSettings.DatabaseSettings.Provider != SelectedDatabaseProvider.Provider ||
                           currentSettings.DatabaseSettings.SqliteFilePath != SqliteFilePath ||
                           currentSettings.DatabaseSettings.Server != DbServer ||
                           currentSettings.DatabaseSettings.Database != DbName;

            var settings = new AppSettings
            {
                KakaoRestApiKey = KakaoApiKey.Trim(),
                NaverClientId = NaverClientId.Trim(),
                NaverClientSecret = NaverClientSecret.Trim(),
                SelectedApiProvider = SelectedApiProvider.Provider,
                DatabaseSettings = BuildDatabaseSettings()
            };

            await _settingsService.SaveSettingsAsync(settings);

            if (dbChanged)
            {
                MessageBox.Show("설정이 저장되었습니다.\n\n데이터베이스 설정이 변경되었습니다.\n변경 사항을 적용하려면 앱을 다시 시작해주세요.",
                    "저장 완료", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show("설정이 저장되었습니다.", "저장 완료", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"설정 저장 실패: {ex.Message}", "오류", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally
        {
            IsSaving = false;
        }
    }

    private DatabaseSettings BuildDatabaseSettings()
    {
        return new DatabaseSettings
        {
            Provider = SelectedDatabaseProvider.Provider,
            SqliteFilePath = SqliteFilePath,
            Server = DbServer,
            Port = int.TryParse(DbPort, out var port) ? port : 0,
            Database = DbName,
            Username = DbUsername,
            Password = DbPassword
        };
    }

    [RelayCommand]
    private async Task TestDatabaseConnectionAsync()
    {
        IsDbTesting = true;
        DbTestStatus = "연결 테스트 중...";

        try
        {
            var dbSettings = BuildDatabaseSettings();
            var connectionString = dbSettings.BuildConnectionString();

            var optionsBuilder = new DbContextOptionsBuilder<DataAccess.LibraryContext>();

            switch (dbSettings.Provider)
            {
                case DatabaseProvider.SqlServer:
                    optionsBuilder.UseSqlServer(connectionString);
                    break;
                case DatabaseProvider.PostgreSQL:
                    optionsBuilder.UseNpgsql(connectionString);
                    break;
                case DatabaseProvider.MySQL:
                    var serverVersion = ServerVersion.AutoDetect(connectionString);
                    optionsBuilder.UseMySql(connectionString, serverVersion);
                    break;
                default:
                    optionsBuilder.UseSqlite(connectionString);
                    break;
            }

            using var context = new DataAccess.LibraryContext(optionsBuilder.Options);
            var canConnect = await context.Database.CanConnectAsync();

            if (canConnect)
            {
                DbTestStatus = "연결 성공!";
            }
            else
            {
                DbTestStatus = "연결 실패. 설정을 확인해주세요.";
            }
        }
        catch (Exception ex)
        {
            DbTestStatus = $"연결 실패: {ex.Message}";
        }
        finally
        {
            IsDbTesting = false;
        }
    }

    [RelayCommand]
    private async Task TestConnectionAsync()
    {
        // 선택된 API에 따라 필수 키 확인
        if (SelectedApiProvider.Provider == BookSearchApiProvider.Kakao)
        {
            if (string.IsNullOrWhiteSpace(KakaoApiKey))
            {
                TestStatus = "카카오 REST API 키를 입력해주세요.";
                return;
            }
        }
        else
        {
            if (string.IsNullOrWhiteSpace(NaverClientId) || string.IsNullOrWhiteSpace(NaverClientSecret))
            {
                TestStatus = "네이버 Client ID와 Client Secret을 모두 입력해주세요.";
                return;
            }
        }

        IsTesting = true;
        TestStatus = "연결 테스트 중...";

        try
        {
            // 임시로 설정 저장 후 테스트
            var settings = new AppSettings
            {
                KakaoRestApiKey = KakaoApiKey.Trim(),
                NaverClientId = NaverClientId.Trim(),
                NaverClientSecret = NaverClientSecret.Trim(),
                SelectedApiProvider = SelectedApiProvider.Provider
            };
            await _settingsService.SaveSettingsAsync(settings);

            var success = await _bookSearchService.TestConnectionAsync();

            if (success)
            {
                TestStatus = $"연결 성공! {SelectedApiProvider.DisplayName} API 키가 유효합니다.";
            }
            else
            {
                TestStatus = "연결 실패. API 키를 확인해주세요.";
            }
        }
        catch (Exception ex)
        {
            TestStatus = $"테스트 실패: {ex.Message}";
        }
        finally
        {
            IsTesting = false;
        }
    }

    [RelayCommand]
    private void Close(Window? window)
    {
        window?.Close();
    }
}
