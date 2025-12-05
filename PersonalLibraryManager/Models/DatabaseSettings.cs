namespace PersonalLibraryManager.Models;

/// <summary>
/// 데이터베이스 연결 설정
/// </summary>
public class DatabaseSettings
{
    /// <summary>
    /// 데이터베이스 유형
    /// </summary>
    public DatabaseProvider Provider { get; set; } = DatabaseProvider.SQLite;

    /// <summary>
    /// SQLite 파일 경로 (SQLite 전용)
    /// </summary>
    public string SqliteFilePath { get; set; } = "Library.db";

    /// <summary>
    /// 서버 주소 (SqlServer/PostgreSQL/MySQL)
    /// </summary>
    public string Server { get; set; } = "localhost";

    /// <summary>
    /// 데이터베이스 이름
    /// </summary>
    public string Database { get; set; } = "PersonalLibrary";

    /// <summary>
    /// 사용자 이름
    /// </summary>
    public string Username { get; set; } = string.Empty;

    /// <summary>
    /// 비밀번호
    /// </summary>
    public string Password { get; set; } = string.Empty;

    /// <summary>
    /// 포트 번호 (0이면 기본 포트 사용)
    /// </summary>
    public int Port { get; set; } = 0;

    /// <summary>
    /// 데이터베이스 유형별 기본 포트 반환
    /// </summary>
    public int GetDefaultPort()
    {
        return Provider switch
        {
            DatabaseProvider.SqlServer => 1433,
            DatabaseProvider.PostgreSQL => 5432,
            DatabaseProvider.MySQL => 3306,
            _ => 0
        };
    }

    /// <summary>
    /// 실제 사용할 포트 (설정된 포트 또는 기본 포트)
    /// </summary>
    public int EffectivePort => Port > 0 ? Port : GetDefaultPort();

    /// <summary>
    /// 연결 문자열 생성
    /// </summary>
    public string BuildConnectionString()
    {
        return Provider switch
        {
            DatabaseProvider.SQLite => $"Data Source={SqliteFilePath}",
            DatabaseProvider.SqlServer => BuildSqlServerConnectionString(),
            DatabaseProvider.PostgreSQL => BuildPostgreSqlConnectionString(),
            DatabaseProvider.MySQL => BuildMySqlConnectionString(),
            _ => $"Data Source={SqliteFilePath}"
        };
    }

    private string BuildSqlServerConnectionString()
    {
        var server = Port > 0 ? $"{Server},{Port}" : Server;
        return $"Server={server};Database={Database};User Id={Username};Password={Password};TrustServerCertificate=True;";
    }

    private string BuildPostgreSqlConnectionString()
    {
        var port = EffectivePort;
        return $"Host={Server};Port={port};Database={Database};Username={Username};Password={Password};";
    }

    private string BuildMySqlConnectionString()
    {
        var port = EffectivePort;
        return $"Server={Server};Port={port};Database={Database};User={Username};Password={Password};";
    }
}
