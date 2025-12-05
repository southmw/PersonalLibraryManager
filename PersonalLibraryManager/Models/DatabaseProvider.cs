namespace PersonalLibraryManager.Models;

/// <summary>
/// 지원하는 데이터베이스 유형
/// </summary>
public enum DatabaseProvider
{
    SQLite,
    SqlServer,
    PostgreSQL,
    MySQL
}

/// <summary>
/// 데이터베이스 제공자 선택 아이템
/// </summary>
public record DatabaseProviderItem(string DisplayName, DatabaseProvider Provider);
