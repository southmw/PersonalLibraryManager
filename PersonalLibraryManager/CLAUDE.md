# Personal Library Manager - Claude Code 설정

## 프로젝트 개요

개인 도서 관리 WPF 애플리케이션 (.NET 10.0)

## 기술 스택

- **프레임워크**: .NET 10.0
- **UI**: WPF (Windows Presentation Foundation)
- **아키텍처**: MVVM 패턴
- **MVVM 라이브러리**: CommunityToolkit.Mvvm
- **데이터베이스**: SQLite (Entity Framework Core)
- **의존성 주입**: .NET Generic Host Builder
- **HTTP 통신**: Microsoft.Extensions.Http (카카오 API 연동)

## 프로젝트 구조

```
PersonalLibraryManager/
├── Models/
│   ├── Book.cs              # 도서 엔티티
│   ├── Category.cs          # 카테고리 엔티티
│   ├── Publisher.cs         # 출판사 엔티티
│   ├── ReadingStatus.cs     # 읽음 상태 Enum
│   ├── AppSettings.cs       # 앱 설정 모델 (API 키 등)
│   ├── BookSearchResult.cs  # 도서 검색 결과 모델
│   └── KakaoBookResponse.cs # 카카오 API 응답 모델
├── DataAccess/
│   ├── LibraryContext.cs    # EF Core DbContext
│   ├── IBookRepository.cs
│   ├── BookRepository.cs
│   ├── ICategoryRepository.cs
│   ├── CategoryRepository.cs
│   ├── IPublisherRepository.cs
│   └── PublisherRepository.cs
├── Services/
│   ├── IStatisticsService.cs
│   ├── StatisticsService.cs
│   ├── IExportService.cs
│   ├── ExportService.cs
│   ├── ISettingsService.cs      # 설정 서비스 인터페이스
│   ├── SettingsService.cs       # JSON 파일 설정 저장/로드
│   ├── IBookSearchService.cs    # 도서 검색 서비스 인터페이스
│   └── BookSearchService.cs     # 카카오 API 연동 구현
├── ViewModels/
│   ├── MainViewModel.cs
│   ├── BookDetailViewModel.cs   # 도서 검색 기능 포함
│   ├── StatisticsViewModel.cs
│   ├── CategoryManageViewModel.cs
│   ├── PublisherManageViewModel.cs
│   └── SettingsViewModel.cs     # 설정 화면 ViewModel
├── Views/
│   ├── MainWindow.xaml(.cs)
│   ├── BookDetailWindow.xaml(.cs)
│   ├── StatisticsWindow.xaml(.cs)
│   ├── CategoryManageWindow.xaml(.cs)
│   ├── PublisherManageWindow.xaml(.cs)
│   ├── SettingsWindow.xaml(.cs) # 설정 화면
│   └── Converters.cs
├── Converters/
│   └── InverseBoolConverter.cs  # bool 반전 컨버터
├── App.xaml(.cs)            # DI 설정
└── Library.db               # SQLite 데이터베이스
```

## 주요 기능

1. **도서 CRUD**: 도서 추가, 조회, 수정, 삭제
2. **검색**: 제목, 저자, ISBN으로 실시간 검색
3. **정렬**: 제목, 저자, 출판일, 평점순 (오름차순/내림차순)
4. **필터링**: 카테고리별, 평점별, 읽음 상태별 필터
5. **통계**: 총 도서 수, 카테고리별/출판사별/평점별 통계
6. **내보내기/가져오기**: CSV, JSON 형식 지원
7. **표지 이미지**: 도서 표지 이미지 저장 및 표시
8. **읽음 상태 관리**: 읽을예정, 읽는중, 읽음 상태 관리
9. **카테고리 관리**: 카테고리 추가, 수정, 삭제
10. **출판사 관리**: 출판사 추가, 수정, 삭제

## UI 테마

- **다크 테마** 적용 (App.xaml에 전역 스타일 정의)
- 색상 팔레트:
  - Primary: `#6366F1` (인디고)
  - Accent: `#22D3EE` (시안)
  - Success: `#10B981` (녹색)
  - Danger: `#EF4444` (빨간색)
  - 배경: `#0F172A` (진한 네이비) → `#1E293B` → `#334155`
  - 텍스트: `#F8FAFC` (주요) / `#94A3B8` (보조)

## 빌드 및 실행

```bash
cd PersonalLibraryManager
dotnet build
dotnet run
```

## 개발 시 주의사항

1. **CommunityToolkit.Mvvm 사용**
   - `[ObservableProperty]` 어트리뷰트로 프로퍼티 자동 생성
   - `[RelayCommand]` 어트리뷰트로 커맨드 자동 생성
   - ViewModel은 `ObservableObject` 상속, `partial class`로 선언

2. **XAML 스타일**
   - App.xaml에 전역 다크 테마 스타일 정의
   - 버튼 스타일: `ModernButton`, `SuccessButton`, `DangerButton`, `SecondaryButton`
   - ComboBox, MenuItem, DataGrid 등 커스텀 템플릿 적용

3. **.NET 10 호환성**
   - `sys:String` (mscorlib) 사용 불가 - 직접 컬렉션으로 대체
   - 최신 C# 문법 활용 가능

## 시드 데이터

- **카테고리**: 소설, 기술/IT, 자기계발, 경제/경영, 인문, 과학, 에세이, 만화, 기타
- **출판사**: 민음사, 문학동네, 한빛미디어, 위키북스, 길벗

## 구현 완료 상태

| 항목 | 상태 |
|------|------|
| 프로젝트 초기 설정 | ✅ |
| Models | ✅ |
| DataAccess | ✅ |
| Services | ✅ |
| ViewModels | ✅ |
| Views (MainWindow) | ✅ |
| Views (BookDetailWindow) | ✅ |
| Views (StatisticsWindow) | ✅ |
| Views (CategoryManageWindow) | ✅ |
| Views (PublisherManageWindow) | ✅ |
| 다크 테마 UI | ✅ |
| DI 설정 | ✅ |
| 빌드 성공 | ✅ |
