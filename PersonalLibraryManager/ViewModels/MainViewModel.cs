using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Win32;
using PersonalLibraryManager.DataAccess;
using PersonalLibraryManager.Models;
using PersonalLibraryManager.Services;

namespace PersonalLibraryManager.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly IBookRepository _bookRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly IPublisherRepository _publisherRepository;
    private readonly IExportService _exportService;
    private readonly IStatisticsService _statisticsService;
    private readonly Func<BookDetailViewModel> _bookDetailViewModelFactory;
    private readonly Func<CategoryManageViewModel> _categoryManageViewModelFactory;
    private readonly Func<PublisherManageViewModel> _publisherManageViewModelFactory;
    private readonly Func<SettingsViewModel> _settingsViewModelFactory;
    private readonly Func<BatchImportViewModel> _batchImportViewModelFactory;

    private List<Book> _allBooks = new();

    [ObservableProperty]
    private ObservableCollection<Book> _books = new();

    [ObservableProperty]
    private Book? _selectedBook;

    private ObservableCollection<Book> _selectedBooks = new();
    public ObservableCollection<Book> SelectedBooks
    {
        get => _selectedBooks;
        set => SetProperty(ref _selectedBooks, value);
    }

    public bool HasMultipleSelection => SelectedBooks.Count > 1;

    [ObservableProperty]
    private ObservableCollection<Category> _categories = new();

    [ObservableProperty]
    private ObservableCollection<Publisher> _publishers = new();

    [ObservableProperty]
    private string _searchText = string.Empty;

    [ObservableProperty]
    private Category? _selectedCategoryFilter;

    [ObservableProperty]
    private ReadingStatus? _selectedReadingStatusFilter;

    [ObservableProperty]
    private int? _selectedRatingFilter;

    [ObservableProperty]
    private string _selectedSortOption = "제목";

    [ObservableProperty]
    private bool _isAscending = true;

    [ObservableProperty]
    private bool _isGridView = false;

    public List<string> SortOptions { get; } = new() { "제목", "저자", "출판일", "평점" };
    public List<int?> RatingOptions { get; } = new() { null, 1, 2, 3, 4, 5 };
    public List<ReadingStatus?> ReadingStatusOptions { get; } = new() { null, ReadingStatus.Unread, ReadingStatus.Reading, ReadingStatus.Completed };

    public MainViewModel(
        IBookRepository bookRepository,
        ICategoryRepository categoryRepository,
        IPublisherRepository publisherRepository,
        IExportService exportService,
        IStatisticsService statisticsService,
        Func<BookDetailViewModel> bookDetailViewModelFactory,
        Func<CategoryManageViewModel> categoryManageViewModelFactory,
        Func<PublisherManageViewModel> publisherManageViewModelFactory,
        Func<SettingsViewModel> settingsViewModelFactory,
        Func<BatchImportViewModel> batchImportViewModelFactory)
    {
        _bookRepository = bookRepository;
        _categoryRepository = categoryRepository;
        _publisherRepository = publisherRepository;
        _exportService = exportService;
        _statisticsService = statisticsService;
        _bookDetailViewModelFactory = bookDetailViewModelFactory;
        _categoryManageViewModelFactory = categoryManageViewModelFactory;
        _publisherManageViewModelFactory = publisherManageViewModelFactory;
        _settingsViewModelFactory = settingsViewModelFactory;
        _batchImportViewModelFactory = batchImportViewModelFactory;
    }

    [RelayCommand]
    private async Task LoadDataAsync()
    {
        var categories = await _categoryRepository.GetAllCategoriesAsync();
        Categories = new ObservableCollection<Category>(categories);

        var publishers = await _publisherRepository.GetAllPublishersAsync();
        Publishers = new ObservableCollection<Publisher>(publishers);

        await LoadBooksAsync();
    }

    [RelayCommand]
    private async Task LoadBooksAsync()
    {
        _allBooks = await _bookRepository.GetAllBooksAsync();
        ApplyFiltersAndSort();
    }

    partial void OnSearchTextChanged(string value) => ApplyFiltersAndSort();
    partial void OnSelectedCategoryFilterChanged(Category? value) => ApplyFiltersAndSort();
    partial void OnSelectedReadingStatusFilterChanged(ReadingStatus? value) => ApplyFiltersAndSort();
    partial void OnSelectedRatingFilterChanged(int? value) => ApplyFiltersAndSort();
    partial void OnSelectedSortOptionChanged(string value) => ApplyFiltersAndSort();
    partial void OnIsAscendingChanged(bool value) => ApplyFiltersAndSort();

    private void ApplyFiltersAndSort()
    {
        var filtered = _allBooks.AsEnumerable();

        // 검색 필터
        if (!string.IsNullOrWhiteSpace(SearchText))
        {
            var search = SearchText.ToLower();
            filtered = filtered.Where(b =>
                b.Title.ToLower().Contains(search) ||
                (b.Author?.ToLower().Contains(search) ?? false) ||
                (b.ISBN?.ToLower().Contains(search) ?? false));
        }

        // 카테고리 필터
        if (SelectedCategoryFilter != null)
        {
            filtered = filtered.Where(b => b.CategoryId == SelectedCategoryFilter.Id);
        }

        // 읽음 상태 필터
        if (SelectedReadingStatusFilter.HasValue)
        {
            filtered = filtered.Where(b => b.ReadingStatus == SelectedReadingStatusFilter.Value);
        }

        // 평점 필터
        if (SelectedRatingFilter.HasValue)
        {
            filtered = filtered.Where(b => b.Rating == SelectedRatingFilter.Value);
        }

        // 정렬
        filtered = SelectedSortOption switch
        {
            "저자" => IsAscending
                ? filtered.OrderBy(b => b.Author)
                : filtered.OrderByDescending(b => b.Author),
            "출판일" => IsAscending
                ? filtered.OrderBy(b => b.PublicationDate)
                : filtered.OrderByDescending(b => b.PublicationDate),
            "평점" => IsAscending
                ? filtered.OrderBy(b => b.Rating)
                : filtered.OrderByDescending(b => b.Rating),
            _ => IsAscending
                ? filtered.OrderBy(b => b.Title)
                : filtered.OrderByDescending(b => b.Title)
        };

        Books = new ObservableCollection<Book>(filtered);
    }

    [RelayCommand]
    private void ClearFilters()
    {
        SearchText = string.Empty;
        SelectedCategoryFilter = null;
        SelectedReadingStatusFilter = null;
        SelectedRatingFilter = null;
        SelectedSortOption = "제목";
        IsAscending = true;
    }

    [RelayCommand]
    private void ToggleSortDirection()
    {
        IsAscending = !IsAscending;
    }

    [RelayCommand]
    private void ToggleViewMode()
    {
        IsGridView = !IsGridView;
    }

    [RelayCommand]
    private async Task AddBookAsync()
    {
        var viewModel = _bookDetailViewModelFactory();
        viewModel.Initialize(null, Categories.ToList(), Publishers.ToList());

        var window = new Views.BookDetailWindow { DataContext = viewModel };
        if (window.ShowDialog() == true && viewModel.CurrentBook != null)
        {
            await _bookRepository.AddBookAsync(viewModel.CurrentBook);
            await LoadBooksAsync();
        }
    }

    [RelayCommand]
    private async Task EditBookAsync()
    {
        if (SelectedBook == null) return;

        var viewModel = _bookDetailViewModelFactory();
        viewModel.Initialize(SelectedBook, Categories.ToList(), Publishers.ToList());

        var window = new Views.BookDetailWindow { DataContext = viewModel };
        if (window.ShowDialog() == true && viewModel.CurrentBook != null)
        {
            await _bookRepository.UpdateBookAsync(viewModel.CurrentBook);
            await LoadBooksAsync();
        }
    }

    [RelayCommand]
    private async Task DeleteBookAsync()
    {
        if (SelectedBook == null) return;

        var result = System.Windows.MessageBox.Show(
            $"'{SelectedBook.Title}'을(를) 삭제하시겠습니까?",
            "삭제 확인",
            System.Windows.MessageBoxButton.YesNo,
            System.Windows.MessageBoxImage.Question);

        if (result == System.Windows.MessageBoxResult.Yes)
        {
            await _bookRepository.DeleteBookAsync(SelectedBook.Id);
            await LoadBooksAsync();
        }
    }

    [RelayCommand]
    private async Task ShowStatisticsAsync()
    {
        var statistics = await _statisticsService.GetStatisticsAsync();
        var viewModel = new StatisticsViewModel(statistics);
        var window = new Views.StatisticsWindow { DataContext = viewModel };
        window.ShowDialog();
    }

    [RelayCommand]
    private async Task ManageCategoriesAsync()
    {
        var viewModel = _categoryManageViewModelFactory();
        var window = new Views.CategoryManageWindow(viewModel);
        window.ShowDialog();
        await LoadDataAsync(); // 카테고리 변경 후 데이터 새로고침
    }

    [RelayCommand]
    private async Task ManagePublishersAsync()
    {
        var viewModel = _publisherManageViewModelFactory();
        var window = new Views.PublisherManageWindow(viewModel);
        window.ShowDialog();
        await LoadDataAsync(); // 출판사 변경 후 데이터 새로고침
    }

    [RelayCommand]
    private void OpenSettings()
    {
        var viewModel = _settingsViewModelFactory();
        var window = new Views.SettingsWindow(viewModel);
        window.ShowDialog();
    }

    [RelayCommand]
    private async Task ExportToCsvAsync()
    {
        var dialog = new SaveFileDialog
        {
            Filter = "CSV 파일 (*.csv)|*.csv",
            DefaultExt = ".csv",
            FileName = $"books_export_{DateTime.Now:yyyyMMdd}"
        };

        if (dialog.ShowDialog() == true)
        {
            await _exportService.ExportToCsvAsync(_allBooks, dialog.FileName);
            System.Windows.MessageBox.Show("CSV 파일로 내보내기가 완료되었습니다.", "내보내기 완료");
        }
    }

    [RelayCommand]
    private async Task ExportToJsonAsync()
    {
        var dialog = new SaveFileDialog
        {
            Filter = "JSON 파일 (*.json)|*.json",
            DefaultExt = ".json",
            FileName = $"books_export_{DateTime.Now:yyyyMMdd}"
        };

        if (dialog.ShowDialog() == true)
        {
            await _exportService.ExportToJsonAsync(_allBooks, dialog.FileName);
            System.Windows.MessageBox.Show("JSON 파일로 내보내기가 완료되었습니다.", "내보내기 완료");
        }
    }

    [RelayCommand]
    private async Task ImportFromCsvAsync()
    {
        var dialog = new OpenFileDialog
        {
            Filter = "CSV 파일 (*.csv)|*.csv"
        };

        if (dialog.ShowDialog() == true)
        {
            try
            {
                var books = await _exportService.ImportFromCsvAsync(dialog.FileName);
                foreach (var book in books)
                {
                    await _bookRepository.AddBookAsync(book);
                }
                await LoadBooksAsync();
                System.Windows.MessageBox.Show($"{books.Count}권의 도서를 가져왔습니다.", "가져오기 완료");
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"가져오기 실패: {ex.Message}", "오류", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }
        }
    }

    [RelayCommand]
    private async Task ImportFromJsonAsync()
    {
        var dialog = new OpenFileDialog
        {
            Filter = "JSON 파일 (*.json)|*.json"
        };

        if (dialog.ShowDialog() == true)
        {
            try
            {
                var books = await _exportService.ImportFromJsonAsync(dialog.FileName);
                foreach (var book in books)
                {
                    await _bookRepository.AddBookAsync(book);
                }
                await LoadBooksAsync();
                System.Windows.MessageBox.Show($"{books.Count}권의 도서를 가져왔습니다.", "가져오기 완료");
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"가져오기 실패: {ex.Message}", "오류", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }
        }
    }

    [RelayCommand]
    private async Task BatchImportAsync()
    {
        var viewModel = _batchImportViewModelFactory();
        viewModel.Initialize(Categories.ToList());

        var window = new Views.BatchImportWindow { DataContext = viewModel };
        window.Owner = System.Windows.Application.Current.MainWindow;
        window.ShowDialog();

        await LoadBooksAsync(); // 창 닫힌 후 목록 새로고침
    }

    /// <summary>
    /// DataGrid의 SelectionChanged 이벤트에서 호출
    /// </summary>
    public void UpdateSelectedBooks(System.Collections.IList selectedItems)
    {
        SelectedBooks.Clear();
        foreach (Book book in selectedItems)
        {
            SelectedBooks.Add(book);
        }
        OnPropertyChanged(nameof(HasMultipleSelection));
    }

    [RelayCommand]
    private async Task BatchChangeCategoryAsync()
    {
        if (SelectedBooks.Count == 0) return;

        var viewModel = new BatchCategoryChangeViewModel(Categories.ToList(), SelectedBooks.Count);
        var window = new Views.BatchCategoryChangeWindow { DataContext = viewModel };
        window.Owner = System.Windows.Application.Current.MainWindow;

        if (window.ShowDialog() == true && viewModel.SelectedCategory != null)
        {
            foreach (var book in SelectedBooks)
            {
                book.CategoryId = viewModel.SelectedCategory.Id;
                book.Category = viewModel.SelectedCategory;
            }
            await _bookRepository.UpdateBooksAsync(SelectedBooks.ToList());
            await LoadBooksAsync();

            System.Windows.MessageBox.Show(
                $"{SelectedBooks.Count}권의 도서 카테고리가 '{viewModel.SelectedCategory.Name}'(으)로 변경되었습니다.",
                "변경 완료",
                System.Windows.MessageBoxButton.OK,
                System.Windows.MessageBoxImage.Information);
        }
    }
}
