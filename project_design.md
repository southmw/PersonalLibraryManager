## 📋 Project Design Document: 개인 도서 관리 프로그램

### 1. 개요 (Overview)

본 프로젝트는 .NET 8.0 WPF 환경에서 **다중 데이터베이스**를 지원하는 개인 도서 관리 애플리케이션입니다.

  * **프로젝트 이름:** Personal Library Manager (개인 도서 관리자)
  * **기술 스택:**
      * 프레임워크: .NET 8.0
      * UI 기술: WPF (Windows Presentation Foundation)
      * 아키텍처 패턴: MVVM (Model-View-ViewModel)
      * MVVM 라이브러리: CommunityToolkit.Mvvm 8.4.0
      * 데이터베이스: SQLite, SQL Server, PostgreSQL, MySQL (Entity Framework Core 8.0)
      * 의존성 주입: .NET Generic Host Builder
      * HTTP 통신: Microsoft.Extensions.Http (카카오/네이버 API 연동)

-----

### 2. 주요 기능

| 기능 | 설명 |
| :--- | :--- |
| **도서 CRUD** | 도서 추가, 조회, 수정, 삭제 |
| **검색** | 제목, 저자, ISBN으로 실시간 검색 |
| **정렬** | 제목, 저자, 출판일, 평점순 (오름차순/내림차순) |
| **필터링** | 카테고리별, 평점별, 읽음 상태별 필터 |
| **리스트/카드 뷰** | 도서 목록을 리스트 또는 카드(갤러리) 형태로 표시 |
| **통계** | 총 도서 수, 카테고리별/출판사별/평점별 통계 |
| **내보내기/가져오기** | CSV, JSON 형식 지원 |
| **배치 가져오기** | 텍스트 파일에서 제목 목록으로 일괄 등록 |
| **표지 이미지** | 도서 표지 이미지 저장 및 표시 |
| **읽음 상태 관리** | 읽을예정, 읽는중, 읽음 상태 관리 |
| **카테고리 관리** | 카테고리 추가, 수정, 삭제 |
| **출판사 관리** | 출판사 추가, 수정, 삭제 |
| **도서 검색 API** | 카카오/네이버 책 검색 API로 도서 정보 자동 입력 |
| **다중 DB 지원** | SQLite, SQL Server, PostgreSQL, MySQL 선택 가능 |
| **설정 관리** | API 키, 데이터베이스 연결 설정 관리 |

-----

### 3. 아키텍처 및 패턴

애플리케이션의 **확장성**과 **유지보수성**을 위해 **MVVM(Model-View-ViewModel) 패턴** 및 **의존성 주입(DI)**을 적용합니다.

| 계층 | 역할 | 주요 기술 |
| :--- | :--- | :--- |
| **View (UI)** | 사용자 인터페이스 정의 (XAML) 및 이벤트 바인딩 | WPF, XAML |
| **ViewModel** | View에 바인딩할 데이터(속성) 및 로직(커맨드) 제공 | CommunityToolkit.Mvvm, `[ObservableProperty]`, `[RelayCommand]` |
| **Service** | 비즈니스 로직 (통계, 내보내기/가져오기, 도서 검색) | C#, 비동기 패턴 |
| **Model/Entity** | 데이터베이스 스키마 및 비즈니스 객체 정의 | C# POCO, EF Core Annotations |
| **DataAccess** | 데이터베이스 접근 로직 캡슐화 (Repository 패턴) | C#, EF Core (SQLite, SqlServer, Npgsql, Pomelo.MySql) |

-----

### 4. 프로젝트 폴더 구조

```
📦 PersonalLibraryManager
 ┣ 📂 Models
 ┃ ┣ 📜 Book.cs
 ┃ ┣ 📜 Category.cs
 ┃ ┣ 📜 Publisher.cs
 ┃ ┣ 📜 ReadingStatus.cs
 ┃ ┣ 📜 AppSettings.cs              # 앱 설정 모델 (API 키, DB 설정)
 ┃ ┣ 📜 DatabaseProvider.cs         # DB 제공자 열거형
 ┃ ┣ 📜 DatabaseSettings.cs         # DB 연결 설정 모델
 ┃ ┣ 📜 ApiProvider.cs              # API 제공자 열거형 (카카오/네이버)
 ┃ ┣ 📜 BookSearchResult.cs         # 도서 검색 결과 모델
 ┃ ┗ 📜 KakaoBookResponse.cs        # 카카오 API 응답 모델
 ┣ 📂 DataAccess
 ┃ ┣ 📜 LibraryContext.cs
 ┃ ┣ 📜 IBookRepository.cs
 ┃ ┣ 📜 BookRepository.cs
 ┃ ┣ 📜 ICategoryRepository.cs
 ┃ ┣ 📜 CategoryRepository.cs
 ┃ ┣ 📜 IPublisherRepository.cs
 ┃ ┗ 📜 PublisherRepository.cs
 ┣ 📂 Services
 ┃ ┣ 📜 IStatisticsService.cs
 ┃ ┣ 📜 StatisticsService.cs
 ┃ ┣ 📜 IExportService.cs
 ┃ ┣ 📜 ExportService.cs
 ┃ ┣ 📜 ISettingsService.cs         # 설정 서비스 인터페이스
 ┃ ┣ 📜 SettingsService.cs          # JSON 파일 설정 저장/로드
 ┃ ┣ 📜 IBookSearchService.cs       # 도서 검색 서비스 인터페이스
 ┃ ┣ 📜 KakaoBookSearchService.cs   # 카카오 API 연동 구현
 ┃ ┗ 📜 NaverBookSearchService.cs   # 네이버 API 연동 구현
 ┣ 📂 ViewModels
 ┃ ┣ 📜 MainViewModel.cs            # 리스트/카드 뷰 토글 포함
 ┃ ┣ 📜 BookDetailViewModel.cs      # 도서 검색 기능 포함
 ┃ ┣ 📜 StatisticsViewModel.cs
 ┃ ┣ 📜 CategoryManageViewModel.cs
 ┃ ┣ 📜 PublisherManageViewModel.cs
 ┃ ┣ 📜 SettingsViewModel.cs        # DB 설정 포함
 ┃ ┗ 📜 BatchImportViewModel.cs     # 배치 가져오기 ViewModel
 ┣ 📂 Views
 ┃ ┣ 📜 MainWindow.xaml(.cs)        # 리스트/카드 뷰 전환 UI
 ┃ ┣ 📜 BookDetailWindow.xaml(.cs)
 ┃ ┣ 📜 StatisticsWindow.xaml(.cs)
 ┃ ┣ 📜 CategoryManageWindow.xaml(.cs)
 ┃ ┣ 📜 PublisherManageWindow.xaml(.cs)
 ┃ ┣ 📜 SettingsWindow.xaml(.cs)    # DB 설정 UI 포함
 ┃ ┣ 📜 BatchImportWindow.xaml(.cs) # 배치 가져오기 화면
 ┃ ┗ 📜 Converters.cs
 ┣ 📂 Converters
 ┃ ┣ 📜 InverseBoolConverter.cs
 ┃ ┣ 📜 InverseBoolToVisibilityConverter.cs
 ┃ ┗ 📜 BoolToVisibilityConverter.cs
 ┣ 📂 Images (표지 이미지 저장)
 ┣ 📜 App.xaml (다크 테마 스타일)
 ┗ 📜 App.xaml.cs (DI 설정, 동적 DB 구성)
```

-----

### 5. 주요 클래스 정의

#### 5.1. 데이터 모델 (`Models` 폴더)

  * **`Book.cs`**: 도서 정보를 담는 엔티티
    ```csharp
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string? Author { get; set; }
        public string? ISBN { get; set; }
        public DateTime? PublicationDate { get; set; }
        public int? Rating { get; set; } // 1~5
        public string? Memo { get; set; }
        public string? CoverImagePath { get; set; }
        public ReadingStatus ReadingStatus { get; set; }

        // Foreign Keys
        public int CategoryId { get; set; }
        public int? PublisherId { get; set; }

        // Navigation Properties
        public virtual Category Category { get; set; }
        public virtual Publisher? Publisher { get; set; }
    }
    ```

  * **`DatabaseProvider.cs`**: 데이터베이스 제공자 열거형
    ```csharp
    public enum DatabaseProvider
    {
        SQLite,
        SqlServer,
        PostgreSQL,
        MySQL
    }

    public record DatabaseProviderItem(string DisplayName, DatabaseProvider Provider);
    ```

  * **`DatabaseSettings.cs`**: 데이터베이스 연결 설정
    ```csharp
    public class DatabaseSettings
    {
        public DatabaseProvider Provider { get; set; } = DatabaseProvider.SQLite;
        public string SqliteFilePath { get; set; } = "Library.db";
        public string Server { get; set; } = string.Empty;
        public int Port { get; set; } = 0;
        public string Database { get; set; } = "PersonalLibrary";
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;

        public string BuildConnectionString() { ... }
    }
    ```

  * **`ApiProvider.cs`**: API 제공자 열거형
    ```csharp
    public enum ApiProvider
    {
        Kakao,
        Naver
    }

    public record ApiProviderItem(string DisplayName, ApiProvider Provider);
    ```

#### 5.2. 데이터 접근 계층 (`DataAccess` 폴더)

  * **`LibraryContext.cs`**:
      * `DbContext`를 상속하며, `DbSet<Book>`, `DbSet<Category>`, `DbSet<Publisher>`를 정의
      * 시드 데이터로 기본 카테고리 및 출판사 포함
      * 동적 데이터베이스 프로바이더 선택 지원

  * **`IBookRepository.cs`**: 비동기 CRUD 인터페이스
      * `Task<List<Book>> GetAllBooksAsync()`
      * `Task<Book?> GetBookByIdAsync(int id)`
      * `Task<List<Book>> SearchBooksAsync(string searchText)`
      * `Task<List<Book>> GetBooksByCategoryAsync(int categoryId)`
      * `Task<List<Book>> GetBooksByReadingStatusAsync(ReadingStatus status)`
      * `Task AddBookAsync(Book book)`
      * `Task UpdateBookAsync(Book book)`
      * `Task DeleteBookAsync(int bookId)`

#### 5.3. 서비스 계층 (`Services` 폴더)

  * **`IBookSearchService.cs`**: 도서 검색 서비스 인터페이스
      * `Task<List<BookSearchResult>> SearchByTitleAsync(string title, int maxResults = 10)`
      * `Task<List<BookSearchResult>> SearchByIsbnAsync(string isbn)`
      * `Task<bool> TestConnectionAsync()`
      * `Task<string?> DownloadCoverImageAsync(string imageUrl, string fileName)`

  * **`KakaoBookSearchService.cs`**: 카카오 책 검색 API 구현
  * **`NaverBookSearchService.cs`**: 네이버 책 검색 API 구현

  * **`ISettingsService.cs`**: 설정 서비스 인터페이스
      * `AppSettings GetSettings()`
      * `Task SaveSettingsAsync(AppSettings settings)`
      * `bool HasApiKey()`
      * `DatabaseSettings GetDatabaseSettings()`

#### 5.4. 뷰모델 계층 (`ViewModels` 폴더)

  * **`MainViewModel.cs`**:
      * **속성**: `Books`, `SelectedBook`, `SearchText`, `SelectedCategoryFilter`, `SelectedSortOption`, `IsAscending`, `IsGridView`
      * **커맨드**: `LoadDataCommand`, `AddBookCommand`, `EditBookCommand`, `DeleteBookCommand`, `ToggleViewModeCommand`, `ShowStatisticsCommand`, `BatchImportCommand` 등

  * **`SettingsViewModel.cs`**:
      * **속성**:
        * API 설정: `SelectedApiProvider`, `KakaoApiKey`, `NaverClientId`, `NaverClientSecret`
        * DB 설정: `SelectedDatabaseProvider`, `SqliteFilePath`, `DbServer`, `DbPort`, `DbName`, `DbUsername`, `DbPassword`
        * 상태: `IsTesting`, `IsDbTesting`, `IsSaving`, `TestStatus`, `DbTestStatus`
      * **커맨드**: `SaveSettingsCommand`, `TestConnectionCommand`, `TestDatabaseConnectionCommand`, `CloseCommand`

  * **`BatchImportViewModel.cs`**:
      * **속성**: `FilePath`, `TitleCount`, `Categories`, `SelectedCategory`, `LogMessages`, `IsProcessing`, `ProgressPercentage`
      * **커맨드**: `SelectFileCommand`, `StartImportCommand`, `CancelImportCommand`, `SelectResultCommand`, `SkipCurrentCommand`

#### 5.5. UI 계층 (`Views` 폴더)

  * **`MainWindow.xaml`**:
      * `DataGrid`로 도서 목록 표시 (리스트 뷰)
      * `ListBox` + `WrapPanel`로 카드/갤러리 뷰 표시
      * 리스트/카드 뷰 전환 버튼 (☰/⊞)
      * 검색, 필터, 정렬 UI 컨트롤
      * 커스텀 타이틀바 (드래그, 최소화, 최대화, 닫기)

  * **`SettingsWindow.xaml`**:
      * API 제공자 선택 (카카오/네이버)
      * 카카오 API 키 입력
      * 네이버 API Client ID/Secret 입력
      * 데이터베이스 유형 선택 (SQLite/SqlServer/PostgreSQL/MySQL)
      * SQLite 파일 경로 설정
      * 서버 DB 연결 정보 (서버, 포트, DB명, 사용자명, 비밀번호)
      * API 연결 테스트 / DB 연결 테스트 버튼

  * **`BatchImportWindow.xaml`**:
      * 텍스트 파일 선택
      * 카테고리 선택
      * 진행 로그 표시
      * 검색 결과 선택 패널
      * 진행률 표시 (성공/건너뜀/실패 카운트)
      * 커스텀 타이틀바

-----

### 6. UI 테마

#### 다크 테마 (App.xaml 전역 스타일)

| 요소 | 색상 |
|------|------|
| Primary | `#6366F1` (인디고) |
| Primary Hover | `#818CF8` |
| Accent | `#22D3EE` (시안) |
| Success | `#10B981` (녹색) |
| Danger | `#EF4444` (빨간색) |
| 배경 (Dark) | `#0F172A` |
| 배경 (Medium) | `#1E293B` |
| 배경 (Light) | `#334155` |
| 테두리 | `#475569` |
| 텍스트 (Primary) | `#F8FAFC` |
| 텍스트 (Secondary) | `#94A3B8` |
| 텍스트 (Muted) | `#64748B` |

#### 버튼 스타일
- `ModernButton`: 기본 Primary 색상
- `SuccessButton`: 녹색 (추가/저장용)
- `DangerButton`: 빨간색 (삭제용)
- `SecondaryButton`: 회색 배경 (취소/닫기용)
- `TitleBarButton`: 타이틀바 버튼 (최소화/최대화)
- `TitleBarCloseButton`: 타이틀바 닫기 버튼 (호버 시 빨간색)

#### 커스텀 윈도우
- 모든 윈도우에 `WindowStyle="None"` 적용
- 커스텀 타이틀바 (드래그 이동, 더블클릭 최대화)
- `AllowsTransparency="True"` + `Background="Transparent"` 적용
- `ResizeMode="CanResizeWithGrip"` 적용

-----

### 7. 의존성 주입 (DI) 설정

`App.xaml.cs`에서 .NET Generic Host Builder를 사용하여 모든 서비스와 뷰모델을 등록합니다.

```csharp
// 동적 데이터베이스 프로바이더 선택
services.AddDbContext<LibraryContext>((sp, options) =>
{
    ConfigureDatabase(options, dbSettings);
});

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
```

-----

### 8. NuGet 패키지

```xml
<PackageReference Include="CommunityToolkit.Mvvm" Version="8.4.0" />
<PackageReference Include="Microsoft.EntityFrameworkCore.Sqlite" Version="8.0.11" />
<PackageReference Include="Microsoft.EntityFrameworkCore.SqlServer" Version="8.0.11" />
<PackageReference Include="Npgsql.EntityFrameworkCore.PostgreSQL" Version="8.0.11" />
<PackageReference Include="Pomelo.EntityFrameworkCore.MySql" Version="8.0.2" />
<PackageReference Include="Microsoft.EntityFrameworkCore.Tools" Version="8.0.11" />
<PackageReference Include="Microsoft.Extensions.Hosting" Version="8.0.1" />
<PackageReference Include="Microsoft.Extensions.Http" Version="8.0.1" />
```

-----

### 9. 시드 데이터

#### 기본 카테고리
- 소설, 기술/IT, 자기계발, 경제/경영, 인문, 과학, 에세이, 만화, 기타

#### 샘플 출판사
- 민음사, 문학동네, 한빛미디어, 위키북스, 길벗

-----

### 10. 빌드 및 실행

```bash
# 프로젝트 디렉토리로 이동
cd PersonalLibraryManager

# 빌드
dotnet build

# 실행
dotnet run
```

-----

### 11. 구현 완료 상태

| 항목 | 상태 |
| :--- | :--- |
| 프로젝트 초기 설정 (.NET 8.0) | ✅ 완료 |
| Models (Book, Category, Publisher, ReadingStatus) | ✅ 완료 |
| Models (DatabaseProvider, DatabaseSettings, ApiProvider) | ✅ 완료 |
| DataAccess (LibraryContext, Repositories) | ✅ 완료 |
| Services (Statistics, Export) | ✅ 완료 |
| Services (KakaoBookSearch, NaverBookSearch) | ✅ 완료 |
| ViewModels (Main, BookDetail, Statistics) | ✅ 완료 |
| ViewModels (CategoryManage, PublisherManage, Settings) | ✅ 완료 |
| ViewModels (BatchImport) | ✅ 완료 |
| Views (MainWindow - 리스트/카드 뷰 전환) | ✅ 완료 |
| Views (BookDetailWindow, StatisticsWindow) | ✅ 완료 |
| Views (CategoryManageWindow, PublisherManageWindow) | ✅ 완료 |
| Views (SettingsWindow - DB 설정 포함) | ✅ 완료 |
| Views (BatchImportWindow) | ✅ 완료 |
| 다크 테마 UI 적용 | ✅ 완료 |
| 커스텀 타이틀바 (모든 윈도우) | ✅ 완료 |
| DI 설정 (동적 DB 프로바이더) | ✅ 완료 |
| 카카오/네이버 책 검색 API 연동 | ✅ 완료 |
| 다중 데이터베이스 지원 (SQLite/SqlServer/PostgreSQL/MySQL) | ✅ 완료 |
| 빌드 성공 | ✅ 완료 |

-----

### 12. 도서 검색 API 연동

#### 12.1. 지원 API

| API | 엔드포인트 | 인증 |
|-----|-----------|------|
| **카카오** | `https://dapi.kakao.com/v3/search/book` | `Authorization: KakaoAK {REST_API_KEY}` |
| **네이버** | `https://openapi.naver.com/v1/search/book.json` | `X-Naver-Client-Id`, `X-Naver-Client-Secret` |

#### 12.2. 설정 파일

API 키 및 DB 설정은 JSON 파일로 로컬에 저장됩니다:
- **저장 위치**: `%APPDATA%/PersonalLibraryManager/settings.json`

```json
{
  "ApiProvider": "Kakao",
  "KakaoRestApiKey": "your-kakao-api-key",
  "NaverClientId": "your-naver-client-id",
  "NaverClientSecret": "your-naver-client-secret",
  "DatabaseSettings": {
    "Provider": "SQLite",
    "SqliteFilePath": "Library.db",
    "Server": "",
    "Port": 0,
    "Database": "PersonalLibrary",
    "Username": "",
    "Password": ""
  }
}
```

#### 12.3. 사용자 흐름

1. **최초 설정**: 메뉴 > 설정 → API 제공자 선택 → API 키 입력 → 저장
2. **도서 검색**: 도서 추가 화면 → 제목 입력 → 검색 버튼 클릭
3. **결과 선택**: 검색 결과 목록에서 원하는 책 클릭 → 자동으로 필드 채움
4. **표지 이미지**: 검색 결과 적용 시 자동으로 표지 이미지 다운로드

-----

### 13. 다중 데이터베이스 지원

#### 13.1. 지원 DB 및 기본 포트

| DB | 기본 포트 | NuGet 패키지 |
|----|----------|-------------|
| **SQLite** | - (파일) | `Microsoft.EntityFrameworkCore.Sqlite` |
| **SQL Server** | 1433 | `Microsoft.EntityFrameworkCore.SqlServer` |
| **PostgreSQL** | 5432 | `Npgsql.EntityFrameworkCore.PostgreSQL` |
| **MySQL** | 3306 | `Pomelo.EntityFrameworkCore.MySql` |

#### 13.2. 연결 문자열 예시

```
# SQLite
Data Source=Library.db

# SQL Server
Server=localhost,1433;Database=PersonalLibrary;User Id=sa;Password=xxx;TrustServerCertificate=True

# PostgreSQL
Host=localhost;Port=5432;Database=PersonalLibrary;Username=postgres;Password=xxx

# MySQL
Server=localhost;Port=3306;Database=PersonalLibrary;User=root;Password=xxx
```

#### 13.3. 주의사항

- DB 설정 변경 후 **앱 재시작 필요**
- 각 DB 프로바이더별 `EnsureCreated()` 자동 호출
- 기존 데이터 마이그레이션은 별도 기능으로 (향후 구현)
