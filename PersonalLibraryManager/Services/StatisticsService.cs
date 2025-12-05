using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PersonalLibraryManager.DataAccess;
using PersonalLibraryManager.Models;

namespace PersonalLibraryManager.Services;

public class StatisticsService : IStatisticsService
{
    private readonly LibraryContext _context;

    public StatisticsService(LibraryContext context)
    {
        _context = context;
    }

    public async Task<BookStatistics> GetStatisticsAsync()
    {
        var statistics = new BookStatistics
        {
            TotalBooks = await GetTotalBooksCountAsync(),
            AverageRating = await GetAverageRatingAsync(),
            BooksByCategory = await GetBooksByCategoryCountAsync(),
            BooksByPublisher = await GetBooksByPublisherCountAsync(),
            BooksByReadingStatus = await GetBooksByReadingStatusCountAsync(),
            BooksByRating = await GetBooksByRatingCountAsync()
        };

        return statistics;
    }

    public async Task<int> GetTotalBooksCountAsync()
    {
        return await _context.Books.CountAsync();
    }

    public async Task<double> GetAverageRatingAsync()
    {
        var booksWithRating = await _context.Books
            .Where(b => b.Rating.HasValue)
            .ToListAsync();

        if (!booksWithRating.Any())
            return 0;

        return booksWithRating.Average(b => b.Rating!.Value);
    }

    public async Task<Dictionary<string, int>> GetBooksByCategoryCountAsync()
    {
        return await _context.Books
            .Include(b => b.Category)
            .GroupBy(b => b.Category.Name)
            .Select(g => new { Category = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.Category, x => x.Count);
    }

    public async Task<Dictionary<string, int>> GetBooksByPublisherCountAsync()
    {
        return await _context.Books
            .Include(b => b.Publisher)
            .Where(b => b.Publisher != null)
            .GroupBy(b => b.Publisher!.Name)
            .Select(g => new { Publisher = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.Publisher, x => x.Count);
    }

    public async Task<Dictionary<ReadingStatus, int>> GetBooksByReadingStatusCountAsync()
    {
        var result = new Dictionary<ReadingStatus, int>
        {
            { ReadingStatus.Unread, 0 },
            { ReadingStatus.Reading, 0 },
            { ReadingStatus.Completed, 0 }
        };

        var counts = await _context.Books
            .GroupBy(b => b.ReadingStatus)
            .Select(g => new { Status = g.Key, Count = g.Count() })
            .ToListAsync();

        foreach (var item in counts)
        {
            result[item.Status] = item.Count;
        }

        return result;
    }

    private async Task<Dictionary<int, int>> GetBooksByRatingCountAsync()
    {
        var result = new Dictionary<int, int>();
        for (int i = 1; i <= 5; i++)
        {
            result[i] = 0;
        }

        var counts = await _context.Books
            .Where(b => b.Rating.HasValue)
            .GroupBy(b => b.Rating!.Value)
            .Select(g => new { Rating = g.Key, Count = g.Count() })
            .ToListAsync();

        foreach (var item in counts)
        {
            result[item.Rating] = item.Count;
        }

        return result;
    }
}
