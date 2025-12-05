# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## 프로젝트 개요

**Personal Library Manager** - .NET 8.0 WPF 기반 개인 도서 관리 애플리케이션

## 기술 스택

- **프레임워크**: .NET 8.0
- **UI**: WPF (Windows Presentation Foundation)
- **아키텍처**: MVVM (Model-View-ViewModel)
- **데이터베이스**: SQLite, SQL Server, PostgreSQL, MySQL (다중 DB 지원)
- **ORM**: Entity Framework Core 8.0
- **DI**: .NET Generic Host Builder
- **MVVM**: CommunityToolkit.Mvvm 8.4.0
- **HTTP 통신**: Microsoft.Extensions.Http (카카오/네이버 API 연동)

## 빌드 및 실행 명령어

```bash
# 프로젝트 디렉토리로 이동
cd PersonalLibraryManager

# 프로젝트 빌드
dotnet build

# 애플리케이션 실행
dotnet run
```

## 아키텍처

```
PersonalLibraryManager/
├── Models/          - 데이터 엔티티 (Book, Category, Publisher, ReadingStatus, DatabaseSettings)
├── DataAccess/      - EF Core DbContext 및 Repository 패턴
├── Services/        - 비즈니스 로직 (Export, Statistics, Settings, BookSearch)
├── ViewModels/      - MVVM ViewModel 클래스
├── Views/           - XAML UI 정의
├── Converters/      - WPF Value Converters
└── Images/          - 표지 이미지 저장 폴더
```

### 계층 간 의존성

```
View → ViewModel → Service/Repository → DbContext → Database
```

- **View**: XAML 바인딩으로 ViewModel 연결
- **ViewModel**: CommunityToolkit.Mvvm의 ObservableObject, RelayCommand 사용
- **Repository**: 비동기 CRUD 작업 (async/await 필수)
- **Service**: 통계, 내보내기/가져오기, 도서 검색 API 기능
- **DbContext**: 동적 데이터베이스 프로바이더 선택

## 주요 기능

### 도서 관리
1. **도서 CRUD** - 추가, 조회, 수정, 삭제
2. **검색** - 제목, 저자, ISBN 검색
3. **정렬** - 제목, 저자, 출판일, 평점순
4. **필터링** - 카테고리, 평점, 읽음 상태별
5. **읽음 상태** - 읽을예정/읽는중/읽음

### 도서 목록 표시
6. **리스트 뷰** - DataGrid 형태 표시
7. **카드/그리드 뷰** - 표지 이미지 갤러리 형태 표시 (토글 가능)

### 데이터 관리
8. **통계** - 총 도서 수, 카테고리별/출판사별 통계
9. **내보내기/가져오기** - CSV, JSON 형식
10. **배치 가져오기** - 텍스트 파일에서 제목 목록으로 일괄 등록
11. **표지 이미지** - 이미지 저장 및 표시

### 외부 API 연동
12. **카카오 책 검색 API** - 도서 정보 자동 입력
13. **네이버 책 검색 API** - 대체 검색 API 지원

### 다중 데이터베이스 지원
14. **SQLite** - 기본 로컬 파일 DB
15. **SQL Server** - Microsoft SQL Server 연결
16. **PostgreSQL** - PostgreSQL 서버 연결
17. **MySQL** - MySQL/MariaDB 서버 연결

## 개발 규칙

### 필수 패턴
- 모든 데이터베이스 작업은 **비동기 메서드** 사용 (Task 반환)
- ViewModel은 **생성자 주입**으로 Repository/Service 수신
- UI 바인딩은 **[ObservableProperty]** 및 **[RelayCommand]** 활용

### DI 등록 가이드 (App.xaml.cs)
- `LibraryContext`: AddDbContext (동적 프로바이더 선택)
- `IBookRepository`, `ICategoryRepository`, `IPublisherRepository`: AddTransient
- `IExportService`, `IStatisticsService`, `IBookSearchService`: AddTransient
- `ISettingsService`: AddSingleton
- `MainViewModel`: AddSingleton
- `BookDetailViewModel`, `SettingsViewModel`, `BatchImportViewModel`: AddTransient (Factory 패턴)
- `MainWindow`: AddSingleton

### 시드 데이터
- **카테고리**: 소설, 기술/IT, 자기계발, 경제/경영, 인문, 과학, 에세이, 만화, 기타
- **출판사**: 민음사, 문학동네, 한빛미디어, 위키북스, 길벗

## UI 테마

### 다크 테마 색상
| 요소 | 색상 |
|------|------|
| Primary | `#6366F1` (인디고) |
| Accent | `#22D3EE` (시안) |
| Success | `#10B981` (녹색) |
| Danger | `#EF4444` (빨간색) |
| 배경 (Dark) | `#0F172A` |
| 배경 (Medium) | `#1E293B` |
| 텍스트 (Primary) | `#F8FAFC` |

### 커스텀 윈도우
- 모든 윈도우는 `WindowStyle="None"` 적용
- 커스텀 타이틀바 (드래그, 최소화, 최대화, 닫기)
- `ResizeMode="CanResizeWithGrip"` 적용

## NuGet 패키지

```xml
<PackageReference Include="CommunityToolkit.Mvvm" Version="8.4.0" />
<PackageReference Include="Microsoft.EntityFrameworkCore.Sqlite" Version="8.0.11" />
<PackageReference Include="Microsoft.EntityFrameworkCore.SqlServer" Version="8.0.11" />
<PackageReference Include="Npgsql.EntityFrameworkCore.PostgreSQL" Version="8.0.11" />
<PackageReference Include="Pomelo.EntityFrameworkCore.MySql" Version="8.0.2" />
<PackageReference Include="Microsoft.Extensions.Hosting" Version="8.0.1" />
<PackageReference Include="Microsoft.Extensions.Http" Version="8.0.1" />
```
