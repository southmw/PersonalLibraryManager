using System;
using System.Windows;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using PersonalLibraryManager.DataAccess;
using PersonalLibraryManager.Models;
using PersonalLibraryManager.Services;
using PersonalLibraryManager.ViewModels;
using PersonalLibraryManager.Views;

namespace PersonalLibraryManager;

public partial class App : Application
{
    private readonly IHost _host;

    public App()
    {
        // 설정 서비스 먼저 생성하여 DB 설정 로드
        var settingsService = new SettingsService();
        var dbSettings = settingsService.GetSettings().DatabaseSettings;

        _host = Host.CreateDefaultBuilder()
            .ConfigureServices((context, services) =>
            {
                // DbContext 등록 (동적 프로바이더 선택)
                services.AddDbContext<LibraryContext>(options =>
                    ConfigureDatabase(options, dbSettings));

                // Repository 등록
                services.AddTransient<IBookRepository, BookRepository>();
                services.AddTransient<ICategoryRepository, CategoryRepository>();
                services.AddTransient<IPublisherRepository, PublisherRepository>();

                // Service 등록
                services.AddTransient<IExportService, ExportService>();
                services.AddTransient<IStatisticsService, StatisticsService>();
                services.AddSingleton<ISettingsService>(settingsService);

                // 도서 검색 서비스 등록 (Proxy 패턴)
                services.AddHttpClient<KakaoBookSearchService>();
                services.AddHttpClient<NaverBookSearchService>();
                services.AddTransient<KakaoBookSearchService>();
                services.AddTransient<NaverBookSearchService>();
                services.AddSingleton<IBookSearchService, BookSearchServiceProxy>();

                // ViewModel 등록
                services.AddSingleton<MainViewModel>();
                services.AddTransient<BookDetailViewModel>();
                services.AddTransient<CategoryManageViewModel>();
                services.AddTransient<PublisherManageViewModel>();
                services.AddTransient<SettingsViewModel>();
                services.AddTransient<BatchImportViewModel>();
                services.AddSingleton<Func<BookDetailViewModel>>(sp =>
                    () => sp.GetRequiredService<BookDetailViewModel>());
                services.AddSingleton<Func<CategoryManageViewModel>>(sp =>
                    () => sp.GetRequiredService<CategoryManageViewModel>());
                services.AddSingleton<Func<PublisherManageViewModel>>(sp =>
                    () => sp.GetRequiredService<PublisherManageViewModel>());
                services.AddSingleton<Func<SettingsViewModel>>(sp =>
                    () => sp.GetRequiredService<SettingsViewModel>());
                services.AddSingleton<Func<BatchImportViewModel>>(sp =>
                    () => sp.GetRequiredService<BatchImportViewModel>());

                // View 등록
                services.AddSingleton<MainWindow>();
            })
            .Build();
    }

    /// <summary>
    /// 설정에 따라 데이터베이스 프로바이더 구성
    /// </summary>
    private static void ConfigureDatabase(DbContextOptionsBuilder options, DatabaseSettings settings)
    {
        var connectionString = settings.BuildConnectionString();

        switch (settings.Provider)
        {
            case DatabaseProvider.SqlServer:
                options.UseSqlServer(connectionString);
                break;
            case DatabaseProvider.PostgreSQL:
                options.UseNpgsql(connectionString);
                break;
            case DatabaseProvider.MySQL:
                var serverVersion = ServerVersion.AutoDetect(connectionString);
                options.UseMySql(connectionString, serverVersion);
                break;
            default: // SQLite
                options.UseSqlite(connectionString);
                break;
        }
    }

    protected override async void OnStartup(StartupEventArgs e)
    {
        await _host.StartAsync();

        // 데이터베이스 마이그레이션 및 생성
        using (var scope = _host.Services.CreateScope())
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<LibraryContext>();
            await dbContext.Database.EnsureCreatedAsync();
        }

        // 메인 윈도우 실행
        var mainWindow = _host.Services.GetRequiredService<MainWindow>();
        mainWindow.Show();

        base.OnStartup(e);
    }

    protected override async void OnExit(ExitEventArgs e)
    {
        await _host.StopAsync();
        _host.Dispose();
        base.OnExit(e);
    }
}
