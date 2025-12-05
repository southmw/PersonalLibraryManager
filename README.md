# Personal Library Manager

개인 도서 관리를 위한 Windows 데스크톱 애플리케이션입니다.

![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?style=flat-square&logo=dotnet)
![WPF](https://img.shields.io/badge/WPF-Desktop-0078D4?style=flat-square&logo=windows)
![License](https://img.shields.io/badge/License-MIT-green?style=flat-square)

## 주요 기능

### 도서 관리
- 도서 추가, 수정, 삭제, 조회 (CRUD)
- 제목, 저자, ISBN으로 검색
- 카테고리, 평점, 읽음 상태별 필터링
- 다양한 정렬 옵션 (제목, 저자, 출판일, 평점)

### 보기 모드
- **리스트 뷰**: DataGrid 형태의 테이블 보기
- **카드 뷰**: 표지 이미지가 강조된 갤러리 형태 보기

### 도서 검색 API 연동
- **카카오 책 검색 API**: 도서 정보 자동 입력
- **네이버 책 검색 API**: 대체 검색 API 지원
- 표지 이미지 자동 다운로드

### 데이터 관리
- 통계 대시보드 (카테고리별, 출판사별, 평점별)
- CSV/JSON 내보내기 및 가져오기
- 배치 가져오기 (텍스트 파일에서 일괄 등록)

### 다중 데이터베이스 지원
- SQLite (기본, 로컬 파일)
- SQL Server
- PostgreSQL
- MySQL / MariaDB

## 스크린샷

*다크 테마 UI with 커스텀 타이틀바*

## 요구 사항

- Windows 10/11
- .NET 8.0 Runtime
- (선택) 카카오 또는 네이버 개발자 API 키

## 설치 및 실행

### 빌드 및 실행

```bash
# 저장소 클론
git clone https://github.com/yourusername/PersonalLibraryManager.git
cd PersonalLibraryManager

# 프로젝트 디렉토리로 이동
cd PersonalLibraryManager

# 빌드
dotnet build

# 실행
dotnet run
```

### 게시 (Publish)

```bash
# 단일 파일로 게시
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
```

## 설정

### API 키 설정

1. 애플리케이션 실행
2. 메뉴 > 설정 클릭
3. API 제공자 선택 (카카오 또는 네이버)
4. API 키 입력
5. "연결 테스트" 버튼으로 확인
6. 저장

#### 카카오 API 키 발급

1. [카카오 개발자 센터](https://developers.kakao.com) 접속
2. 내 애플리케이션 > 앱 추가
3. REST API 키 복사

#### 네이버 API 키 발급

1. [네이버 개발자 센터](https://developers.naver.com) 접속
2. Application > 애플리케이션 등록
3. 검색 API 선택
4. Client ID 및 Client Secret 복사

### 데이터베이스 설정

기본적으로 SQLite를 사용하며, 설정 화면에서 다른 DB로 변경할 수 있습니다.

| DB | 기본 포트 | 비고 |
|----|----------|------|
| SQLite | - | 로컬 파일 (Library.db) |
| SQL Server | 1433 | TrustServerCertificate 자동 설정 |
| PostgreSQL | 5432 | - |
| MySQL | 3306 | MariaDB 호환 |

> **참고**: 데이터베이스 변경 후 애플리케이션 재시작이 필요합니다.

## 기술 스택

| 분류 | 기술 |
|------|------|
| 프레임워크 | .NET 8.0 |
| UI | WPF (Windows Presentation Foundation) |
| 아키텍처 | MVVM (Model-View-ViewModel) |
| MVVM 라이브러리 | CommunityToolkit.Mvvm 8.4.0 |
| ORM | Entity Framework Core 8.0 |
| 의존성 주입 | .NET Generic Host Builder |
| HTTP 통신 | Microsoft.Extensions.Http |

## 프로젝트 구조

```
PersonalLibraryManager/
├── Models/          # 데이터 모델
├── DataAccess/      # EF Core DbContext, Repository
├── Services/        # 비즈니스 로직
├── ViewModels/      # MVVM ViewModel
├── Views/           # XAML UI
├── Converters/      # WPF Value Converters
└── Images/          # 표지 이미지 저장
```

## 라이선스

MIT License

## 기여

이슈 및 풀 리퀘스트를 환영합니다.

1. Fork the repository
2. Create your feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to the branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request
