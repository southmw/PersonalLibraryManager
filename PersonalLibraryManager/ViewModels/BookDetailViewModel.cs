using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Win32;
using PersonalLibraryManager.DataAccess;
using PersonalLibraryManager.Models;
using PersonalLibraryManager.Services;

namespace PersonalLibraryManager.ViewModels;

public partial class BookDetailViewModel : ObservableObject
{
    private readonly IBookSearchService _bookSearchService;
    private readonly ISettingsService _settingsService;
    private readonly IPublisherRepository _publisherRepository;

    [ObservableProperty]
    private Book _currentBook = new();

    [ObservableProperty]
    private ObservableCollection<Category> _categories = new();

    [ObservableProperty]
    private ObservableCollection<Publisher> _publishers = new();

    [ObservableProperty]
    private Category? _selectedCategory;

    [ObservableProperty]
    private Publisher? _selectedPublisher;

    [ObservableProperty]
    private string _windowTitle = "도서 추가";

    [ObservableProperty]
    private bool _isEditMode;

    // 검색 관련 속성
    [ObservableProperty]
    private bool _isSearching;

    [ObservableProperty]
    private string _searchStatus = string.Empty;

    [ObservableProperty]
    private ObservableCollection<BookSearchResult> _searchResults = new();

    [ObservableProperty]
    private BookSearchResult? _selectedSearchResult;

    [ObservableProperty]
    private bool _showSearchResults;

    public BookDetailViewModel(
        IBookSearchService bookSearchService,
        ISettingsService settingsService,
        IPublisherRepository publisherRepository)
    {
        _bookSearchService = bookSearchService;
        _settingsService = settingsService;
        _publisherRepository = publisherRepository;
    }

    public List<ReadingStatus> ReadingStatusOptions { get; } = new()
    {
        ReadingStatus.Unread,
        ReadingStatus.Reading,
        ReadingStatus.Completed
    };

    public List<int> RatingOptions { get; } = new() { 1, 2, 3, 4, 5 };

    public void Initialize(Book? book, List<Category> categories, List<Publisher> publishers)
    {
        Categories = new ObservableCollection<Category>(categories);
        Publishers = new ObservableCollection<Publisher>(publishers);

        if (book != null)
        {
            IsEditMode = true;
            WindowTitle = "도서 편집";
            CurrentBook = new Book
            {
                Id = book.Id,
                Title = book.Title,
                Author = book.Author,
                ISBN = book.ISBN,
                PublicationDate = book.PublicationDate,
                Rating = book.Rating,
                Memo = book.Memo,
                CoverImagePath = book.CoverImagePath,
                ReadingStatus = book.ReadingStatus,
                CategoryId = book.CategoryId,
                PublisherId = book.PublisherId,
                Description = book.Description,
                Price = book.Price,
                SalePrice = book.SalePrice,
                BookUrl = book.BookUrl,
                Translator = book.Translator,
                Status = book.Status
            };

            SelectedCategory = categories.Find(c => c.Id == book.CategoryId);
            SelectedPublisher = publishers.Find(p => p.Id == book.PublisherId);
        }
        else
        {
            IsEditMode = false;
            WindowTitle = "도서 추가";
            CurrentBook = new Book
            {
                ReadingStatus = ReadingStatus.Unread
            };

            if (categories.Count > 0)
            {
                SelectedCategory = categories[0];
            }
        }
    }

    partial void OnSelectedCategoryChanged(Category? value)
    {
        if (value != null)
        {
            CurrentBook.CategoryId = value.Id;
        }
    }

    partial void OnSelectedPublisherChanged(Publisher? value)
    {
        CurrentBook.PublisherId = value?.Id;
    }

    [RelayCommand]
    private void SelectCoverImage()
    {
        var dialog = new OpenFileDialog
        {
            Filter = "이미지 파일 (*.jpg;*.jpeg;*.png;*.gif;*.bmp)|*.jpg;*.jpeg;*.png;*.gif;*.bmp",
            Title = "표지 이미지 선택"
        };

        if (dialog.ShowDialog() == true)
        {
            try
            {
                // 이미지를 앱 로컬 폴더로 복사
                var appDataPath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "PersonalLibraryManager",
                    "Images");

                if (!Directory.Exists(appDataPath))
                {
                    Directory.CreateDirectory(appDataPath);
                }

                var fileName = $"{Guid.NewGuid()}{Path.GetExtension(dialog.FileName)}";
                var destPath = Path.Combine(appDataPath, fileName);

                File.Copy(dialog.FileName, destPath, true);
                CurrentBook.CoverImagePath = destPath;
                OnPropertyChanged(nameof(CurrentBook));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"이미지 저장 실패: {ex.Message}", "오류", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    [RelayCommand]
    private void RemoveCoverImage()
    {
        CurrentBook.CoverImagePath = null;
        OnPropertyChanged(nameof(CurrentBook));
    }

    [RelayCommand]
    private void Save(Window window)
    {
        if (string.IsNullOrWhiteSpace(CurrentBook.Title))
        {
            MessageBox.Show("제목을 입력해주세요.", "입력 오류", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (SelectedCategory == null)
        {
            MessageBox.Show("카테고리를 선택해주세요.", "입력 오류", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        CurrentBook.CategoryId = SelectedCategory.Id;
        CurrentBook.PublisherId = SelectedPublisher?.Id;

        window.DialogResult = true;
        window.Close();
    }

    [RelayCommand]
    private void Cancel(Window window)
    {
        window.DialogResult = false;
        window.Close();
    }

    [RelayCommand]
    private async Task SearchBookAsync()
    {
        if (string.IsNullOrWhiteSpace(CurrentBook.Title))
        {
            SearchStatus = "검색할 제목을 입력해주세요.";
            return;
        }

        if (!_settingsService.HasKakaoApiKey())
        {
            SearchStatus = "API 키가 설정되지 않았습니다. 설정에서 카카오 API 키를 입력해주세요.";
            MessageBox.Show("카카오 API 키가 설정되지 않았습니다.\n메뉴 > 설정에서 API 키를 입력해주세요.",
                "API 키 필요", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        IsSearching = true;
        SearchStatus = "검색 중...";
        ShowSearchResults = false;
        SearchResults.Clear();

        try
        {
            var results = await _bookSearchService.SearchByTitleAsync(CurrentBook.Title, 10);

            if (results.Count == 0)
            {
                SearchStatus = "검색 결과가 없습니다.";
                return;
            }

            foreach (var result in results)
            {
                SearchResults.Add(result);
            }

            ShowSearchResults = true;
            SearchStatus = $"{results.Count}개의 검색 결과";
        }
        catch (Exception ex)
        {
            SearchStatus = $"검색 실패: {ex.Message}";
        }
        finally
        {
            IsSearching = false;
        }
    }

    [RelayCommand]
    private async Task ApplySearchResultAsync(BookSearchResult? result)
    {
        if (result == null) return;

        // 기본 정보 적용
        CurrentBook.Title = result.Title;
        CurrentBook.Author = result.Authors;
        CurrentBook.ISBN = result.ISBN;
        CurrentBook.PublicationDate = result.PublicationDate;
        CurrentBook.Description = result.Description;
        CurrentBook.Price = result.Price;
        CurrentBook.SalePrice = result.SalePrice;
        CurrentBook.BookUrl = result.Url;
        CurrentBook.Translator = result.Translators;
        CurrentBook.Status = result.Status;

        // 출판사 처리 - 기존 출판사 중에서 찾거나 새로 생성
        if (!string.IsNullOrWhiteSpace(result.Publisher))
        {
            var existingPublisher = Publishers.FirstOrDefault(p =>
                p.Name.Equals(result.Publisher, StringComparison.OrdinalIgnoreCase));

            if (existingPublisher != null)
            {
                SelectedPublisher = existingPublisher;
            }
            else
            {
                // 새 출판사 생성 여부 확인
                var createNew = MessageBox.Show(
                    $"'{result.Publisher}' 출판사가 목록에 없습니다.\n새로 추가하시겠습니까?",
                    "출판사 추가",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (createNew == MessageBoxResult.Yes)
                {
                    var newPublisher = new Publisher { Name = result.Publisher };
                    await _publisherRepository.AddPublisherAsync(newPublisher);
                    Publishers.Add(newPublisher);
                    SelectedPublisher = newPublisher;
                }
            }
        }

        // 표지 이미지 다운로드
        if (!string.IsNullOrWhiteSpace(result.ThumbnailUrl))
        {
            SearchStatus = "표지 이미지 다운로드 중...";
            var imagePath = await _bookSearchService.DownloadCoverImageAsync(
                result.ThumbnailUrl,
                $"{result.ISBN}_{DateTime.Now:yyyyMMddHHmmss}");

            if (!string.IsNullOrWhiteSpace(imagePath))
            {
                CurrentBook.CoverImagePath = imagePath;
            }
        }

        // UI 갱신
        OnPropertyChanged(nameof(CurrentBook));
        ShowSearchResults = false;
        SearchStatus = "도서 정보가 적용되었습니다.";
    }

    partial void OnSelectedSearchResultChanged(BookSearchResult? value)
    {
        if (value != null)
        {
            ApplySearchResultCommand.Execute(value);
        }
    }

    [RelayCommand]
    private void CloseSearchResults()
    {
        ShowSearchResults = false;
        SearchResults.Clear();
        SearchStatus = string.Empty;
    }
}
