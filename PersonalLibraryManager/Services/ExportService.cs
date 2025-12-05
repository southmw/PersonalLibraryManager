using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using PersonalLibraryManager.Models;

namespace PersonalLibraryManager.Services;

public class ExportService : IExportService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public async Task ExportToCsvAsync(IEnumerable<Book> books, string filePath)
    {
        var sb = new StringBuilder();

        // 헤더
        sb.AppendLine("Id,Title,Author,ISBN,PublicationDate,Rating,Memo,ReadingStatus,CategoryId,PublisherId,CoverImagePath");

        // 데이터
        foreach (var book in books)
        {
            var line = string.Join(",",
                book.Id,
                EscapeCsvField(book.Title),
                EscapeCsvField(book.Author ?? ""),
                EscapeCsvField(book.ISBN ?? ""),
                book.PublicationDate?.ToString("yyyy-MM-dd") ?? "",
                book.Rating?.ToString() ?? "",
                EscapeCsvField(book.Memo ?? ""),
                (int)book.ReadingStatus,
                book.CategoryId,
                book.PublisherId?.ToString() ?? "",
                EscapeCsvField(book.CoverImagePath ?? "")
            );
            sb.AppendLine(line);
        }

        await File.WriteAllTextAsync(filePath, sb.ToString(), Encoding.UTF8);
    }

    public async Task ExportToJsonAsync(IEnumerable<Book> books, string filePath)
    {
        var exportData = books.Select(b => new BookExportDto
        {
            Id = b.Id,
            Title = b.Title,
            Author = b.Author,
            ISBN = b.ISBN,
            PublicationDate = b.PublicationDate,
            Rating = b.Rating,
            Memo = b.Memo,
            ReadingStatus = b.ReadingStatus,
            CategoryId = b.CategoryId,
            PublisherId = b.PublisherId,
            CoverImagePath = b.CoverImagePath,
            CategoryName = b.Category?.Name,
            PublisherName = b.Publisher?.Name
        }).ToList();

        var json = JsonSerializer.Serialize(exportData, JsonOptions);
        await File.WriteAllTextAsync(filePath, json, Encoding.UTF8);
    }

    public async Task<List<Book>> ImportFromCsvAsync(string filePath)
    {
        var books = new List<Book>();
        var lines = await File.ReadAllLinesAsync(filePath, Encoding.UTF8);

        // 첫 번째 줄은 헤더이므로 건너뜀
        for (int i = 1; i < lines.Length; i++)
        {
            var line = lines[i];
            if (string.IsNullOrWhiteSpace(line)) continue;

            var fields = ParseCsvLine(line);
            if (fields.Count < 11) continue;

            var book = new Book
            {
                Title = fields[1],
                Author = string.IsNullOrEmpty(fields[2]) ? null : fields[2],
                ISBN = string.IsNullOrEmpty(fields[3]) ? null : fields[3],
                PublicationDate = DateTime.TryParse(fields[4], out var date) ? date : null,
                Rating = int.TryParse(fields[5], out var rating) ? rating : null,
                Memo = string.IsNullOrEmpty(fields[6]) ? null : fields[6],
                ReadingStatus = Enum.TryParse<ReadingStatus>(fields[7], out var status) ? status : ReadingStatus.Unread,
                CategoryId = int.TryParse(fields[8], out var catId) ? catId : 1,
                PublisherId = int.TryParse(fields[9], out var pubId) ? pubId : null,
                CoverImagePath = string.IsNullOrEmpty(fields[10]) ? null : fields[10]
            };

            books.Add(book);
        }

        return books;
    }

    public async Task<List<Book>> ImportFromJsonAsync(string filePath)
    {
        var json = await File.ReadAllTextAsync(filePath, Encoding.UTF8);
        var importData = JsonSerializer.Deserialize<List<BookExportDto>>(json, JsonOptions);

        if (importData == null)
            return new List<Book>();

        return importData.Select(dto => new Book
        {
            Title = dto.Title ?? "제목 없음",
            Author = dto.Author,
            ISBN = dto.ISBN,
            PublicationDate = dto.PublicationDate,
            Rating = dto.Rating,
            Memo = dto.Memo,
            ReadingStatus = dto.ReadingStatus,
            CategoryId = dto.CategoryId,
            PublisherId = dto.PublisherId,
            CoverImagePath = dto.CoverImagePath
        }).ToList();
    }

    private static string EscapeCsvField(string field)
    {
        if (field.Contains(',') || field.Contains('"') || field.Contains('\n'))
        {
            return $"\"{field.Replace("\"", "\"\"")}\"";
        }
        return field;
    }

    private static List<string> ParseCsvLine(string line)
    {
        var result = new List<string>();
        var currentField = new StringBuilder();
        bool inQuotes = false;

        for (int i = 0; i < line.Length; i++)
        {
            char c = line[i];

            if (inQuotes)
            {
                if (c == '"')
                {
                    if (i + 1 < line.Length && line[i + 1] == '"')
                    {
                        currentField.Append('"');
                        i++;
                    }
                    else
                    {
                        inQuotes = false;
                    }
                }
                else
                {
                    currentField.Append(c);
                }
            }
            else
            {
                if (c == '"')
                {
                    inQuotes = true;
                }
                else if (c == ',')
                {
                    result.Add(currentField.ToString());
                    currentField.Clear();
                }
                else
                {
                    currentField.Append(c);
                }
            }
        }

        result.Add(currentField.ToString());
        return result;
    }
}

public class BookExportDto
{
    public int Id { get; set; }
    public string? Title { get; set; }
    public string? Author { get; set; }
    public string? ISBN { get; set; }
    public DateTime? PublicationDate { get; set; }
    public int? Rating { get; set; }
    public string? Memo { get; set; }
    public ReadingStatus ReadingStatus { get; set; }
    public int CategoryId { get; set; }
    public int? PublisherId { get; set; }
    public string? CoverImagePath { get; set; }
    public string? CategoryName { get; set; }
    public string? PublisherName { get; set; }
}
