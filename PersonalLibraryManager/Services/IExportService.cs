using System.Collections.Generic;
using System.Threading.Tasks;
using PersonalLibraryManager.Models;

namespace PersonalLibraryManager.Services;

public interface IExportService
{
    Task ExportToCsvAsync(IEnumerable<Book> books, string filePath);
    Task ExportToJsonAsync(IEnumerable<Book> books, string filePath);
    Task<List<Book>> ImportFromCsvAsync(string filePath);
    Task<List<Book>> ImportFromJsonAsync(string filePath);
}
