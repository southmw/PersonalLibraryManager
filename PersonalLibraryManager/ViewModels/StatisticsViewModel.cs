using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Windows;
using PersonalLibraryManager.Models;
using PersonalLibraryManager.Services;

namespace PersonalLibraryManager.ViewModels;

public partial class StatisticsViewModel : ObservableObject
{
    [ObservableProperty]
    private int _totalBooks;

    [ObservableProperty]
    private double _averageRating;

    [ObservableProperty]
    private ObservableCollection<StatisticItem> _categoryStats = new();

    [ObservableProperty]
    private ObservableCollection<StatisticItem> _publisherStats = new();

    [ObservableProperty]
    private ObservableCollection<StatisticItem> _readingStatusStats = new();

    [ObservableProperty]
    private ObservableCollection<StatisticItem> _ratingStats = new();

    public StatisticsViewModel(BookStatistics statistics)
    {
        TotalBooks = statistics.TotalBooks;
        AverageRating = Math.Round(statistics.AverageRating, 2);

        CategoryStats = new ObservableCollection<StatisticItem>(
            statistics.BooksByCategory
                .OrderByDescending(x => x.Value)
                .Select(x => new StatisticItem { Name = x.Key, Count = x.Value }));

        PublisherStats = new ObservableCollection<StatisticItem>(
            statistics.BooksByPublisher
                .OrderByDescending(x => x.Value)
                .Select(x => new StatisticItem { Name = x.Key, Count = x.Value }));

        ReadingStatusStats = new ObservableCollection<StatisticItem>(
            statistics.BooksByReadingStatus.Select(x => new StatisticItem
            {
                Name = x.Key switch
                {
                    ReadingStatus.Unread => "읽을 예정",
                    ReadingStatus.Reading => "읽는 중",
                    ReadingStatus.Completed => "읽음",
                    _ => x.Key.ToString()
                },
                Count = x.Value
            }));

        RatingStats = new ObservableCollection<StatisticItem>(
            statistics.BooksByRating
                .OrderByDescending(x => x.Key)
                .Select(x => new StatisticItem { Name = $"{x.Key}점", Count = x.Value }));
    }

    [RelayCommand]
    private void Close(Window window)
    {
        window.Close();
    }
}

public class StatisticItem
{
    public string Name { get; set; } = string.Empty;
    public int Count { get; set; }
}
