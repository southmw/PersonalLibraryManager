using System.Collections.Generic;
using System.Threading.Tasks;
using PersonalLibraryManager.Models;

namespace PersonalLibraryManager.Services;

public class BookStatistics
{
    public int TotalBooks { get; set; }
    public double AverageRating { get; set; }
    public Dictionary<string, int> BooksByCategory { get; set; } = new();
    public Dictionary<string, int> BooksByPublisher { get; set; } = new();
    public Dictionary<ReadingStatus, int> BooksByReadingStatus { get; set; } = new();
    public Dictionary<int, int> BooksByRating { get; set; } = new();
}

public interface IStatisticsService
{
    Task<BookStatistics> GetStatisticsAsync();
    Task<int> GetTotalBooksCountAsync();
    Task<double> GetAverageRatingAsync();
    Task<Dictionary<string, int>> GetBooksByCategoryCountAsync();
    Task<Dictionary<string, int>> GetBooksByPublisherCountAsync();
    Task<Dictionary<ReadingStatus, int>> GetBooksByReadingStatusCountAsync();
}
