using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Win32;
using PersonalLibraryManager.DataAccess;
using PersonalLibraryManager.Models;
using PersonalLibraryManager.Services;

namespace PersonalLibraryManager.ViewModels;

public partial class BatchImportViewModel : ObservableObject
{
    private readonly IBookSearchService _bookSearchService;
    private readonly IBookRepository _bookRepository;
    private readonly IPublisherRepository _publisherRepository;
    private readonly ISettingsService _settingsService;

    private CancellationTokenSource? _cancellationTokenSource;
    private TaskCompletionSource<BookSearchResult?>? _selectionCompletionSource;
    private List<string> _titleList = new();
    private List<Book> _existingBooks = new();

    [ObservableProperty]
    private ObservableCollection<Category> _categories = new();

    [ObservableProperty]
    private Category? _selectedCategory;

    [ObservableProperty]
    private string _filePath = string.Empty;

    [ObservableProperty]
    private int _titleCount;

    [ObservableProperty]
    private ObservableCollection<BookSearchResult> _searchResults = new();

    [ObservableProperty]
    private BookSearchResult? _selectedSearchResult;

    [ObservableProperty]
    private ObservableCollection<string> _logMessages = new();

    [ObservableProperty]
    private string _currentTitle = string.Empty;

    [ObservableProperty]
    private int _currentIndex;

    [ObservableProperty]
    private int _totalCount;

    [ObservableProperty]
    private int _successCount;

    [ObservableProperty]
    private int _skipCount;

    [ObservableProperty]
    private int _errorCount;

    [ObservableProperty]
    private bool _isProcessing;

    [ObservableProperty]
    private bool _isWaitingForSelection;

    [ObservableProperty]
    private bool _canStart;

    [ObservableProperty]
    private string _progressText = "0 / 0";

    [ObservableProperty]
    private double _progressPercentage;

    public BatchImportViewModel(
        IBookSearchService bookSearchService,
        IBookRepository bookRepository,
        IPublisherRepository publisherRepository,
        ISettingsService settingsService)
    {
        _bookSearchService = bookSearchService;
        _bookRepository = bookRepository;
        _publisherRepository = publisherRepository;
        _settingsService = settingsService;
    }

    public void Initialize(List<Category> categories)
    {
        Categories = new ObservableCollection<Category>(categories);
        if (categories.Count > 0)
        {
            SelectedCategory = categories[0];
        }

        LogMessages.Clear();
        AddLog("배치 가져오기 준비 완료");
        AddLog("텍스트 파일을 선택하고 카테고리를 지정한 후 '가져오기 시작'을 클릭하세요.");
    }

    private void AddLog(string message)
    {
        var timestamp = DateTime.Now.ToString("HH:mm:ss");
        Application.Current.Dispatcher.Invoke(() =>
        {
            LogMessages.Add($"[{timestamp}] {message}");
        });
    }

    private void UpdateCanStart()
    {
        CanStart = !string.IsNullOrWhiteSpace(FilePath) &&
                   File.Exists(FilePath) &&
                   SelectedCategory != null &&
                   TitleCount > 0 &&
                   !IsProcessing;
    }

    partial void OnFilePathChanged(string value) => UpdateCanStart();
    partial void OnSelectedCategoryChanged(Category? value) => UpdateCanStart();
    partial void OnTitleCountChanged(int value) => UpdateCanStart();
    partial void OnIsProcessingChanged(bool value) => UpdateCanStart();

    [RelayCommand]
    private async Task SelectFileAsync()
    {
        var dialog = new OpenFileDialog
        {
            Filter = "텍스트 파일 (*.txt)|*.txt|모든 파일 (*.*)|*.*",
            Title = "도서 제목 목록 파일 선택"
        };

        if (dialog.ShowDialog() == true)
        {
            FilePath = dialog.FileName;
            AddLog($"파일 선택됨: {Path.GetFileName(FilePath)}");

            try
            {
                var lines = await File.ReadAllLinesAsync(FilePath);
                _titleList = lines
                    .Where(line => !string.IsNullOrWhiteSpace(line))
                    .Select(line => line.Trim())
                    .ToList();

                TitleCount = _titleList.Count;
                TotalCount = TitleCount;
                AddLog($"총 {TitleCount}개의 제목을 읽었습니다.");
            }
            catch (Exception ex)
            {
                AddLog($"파일 읽기 실패: {ex.Message}");
                TitleCount = 0;
            }
        }
    }

    [RelayCommand]
    private async Task StartImportAsync()
    {
        if (!CanStart) return;

        if (!_settingsService.HasKakaoApiKey())
        {
            AddLog("오류: 카카오 API 키가 설정되지 않았습니다.");
            MessageBox.Show("카카오 API 키가 설정되지 않았습니다.\n메뉴 > 설정에서 API 키를 입력해주세요.",
                "API 키 필요", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        IsProcessing = true;
        _cancellationTokenSource = new CancellationTokenSource();

        SuccessCount = 0;
        SkipCount = 0;
        ErrorCount = 0;
        CurrentIndex = 0;

        AddLog("=== 배치 가져오기 시작 ===");

        // 기존 도서 목록 로드 (중복 체크용)
        _existingBooks = await _bookRepository.GetAllBooksAsync();
        var existingPublishers = await _publisherRepository.GetAllPublishersAsync();

        try
        {
            for (int i = 0; i < _titleList.Count; i++)
            {
                if (_cancellationTokenSource.Token.IsCancellationRequested)
                {
                    AddLog("가져오기가 취소되었습니다.");
                    break;
                }

                CurrentIndex = i + 1;
                CurrentTitle = _titleList[i];
                UpdateProgress();

                AddLog($"[{CurrentIndex}/{TotalCount}] '{CurrentTitle}' 처리 중...");

                // 중복 체크
                if (_existingBooks.Any(b => b.Title.Equals(CurrentTitle, StringComparison.OrdinalIgnoreCase)))
                {
                    AddLog($"  → 중복으로 건너뜀 (이미 등록된 도서)");
                    SkipCount++;
                    continue;
                }

                // API 검색
                List<BookSearchResult> results;
                try
                {
                    results = await _bookSearchService.SearchByTitleAsync(CurrentTitle, 10);
                }
                catch (Exception ex)
                {
                    AddLog($"  → 검색 실패: {ex.Message}");
                    ErrorCount++;
                    continue;
                }

                if (results.Count == 0)
                {
                    AddLog($"  → 검색 결과 없음");
                    ErrorCount++;
                    continue;
                }

                BookSearchResult? selectedResult;

                if (results.Count == 1)
                {
                    // 결과가 1개면 자동 선택
                    selectedResult = results[0];
                    AddLog($"  → 자동 선택: {selectedResult.Title} ({selectedResult.Authors})");
                }
                else
                {
                    // 결과가 여러 개면 사용자 선택 대기
                    AddLog($"  → {results.Count}개의 검색 결과 - 선택 대기 중...");
                    selectedResult = await WaitForUserSelectionAsync(results);

                    if (selectedResult == null)
                    {
                        AddLog($"  → 사용자가 건너뜀");
                        SkipCount++;
                        continue;
                    }

                    AddLog($"  → 선택됨: {selectedResult.Title} ({selectedResult.Authors})");
                }

                // Book 엔티티 생성 및 저장
                try
                {
                    var book = await CreateBookFromSearchResultAsync(selectedResult, existingPublishers);
                    await _bookRepository.AddBookAsync(book);
                    _existingBooks.Add(book); // 중복 체크 목록에 추가

                    AddLog($"  → 등록 완료!");
                    SuccessCount++;
                }
                catch (Exception ex)
                {
                    AddLog($"  → 저장 실패: {ex.Message}");
                    ErrorCount++;
                }

                // API 호출 간 딜레이 (너무 빠른 연속 호출 방지)
                await Task.Delay(300, _cancellationTokenSource.Token);
            }
        }
        catch (OperationCanceledException)
        {
            AddLog("가져오기가 취소되었습니다.");
        }
        finally
        {
            IsProcessing = false;
            IsWaitingForSelection = false;
            _cancellationTokenSource?.Dispose();
            _cancellationTokenSource = null;

            AddLog("=== 배치 가져오기 완료 ===");
            AddLog($"결과: 성공 {SuccessCount}권, 건너뜀 {SkipCount}권, 실패 {ErrorCount}권");

            MessageBox.Show($"배치 가져오기 완료\n\n성공: {SuccessCount}권\n건너뜀: {SkipCount}권\n실패: {ErrorCount}권",
                "완료", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }

    private async Task<BookSearchResult?> WaitForUserSelectionAsync(List<BookSearchResult> results)
    {
        _selectionCompletionSource = new TaskCompletionSource<BookSearchResult?>();

        await Application.Current.Dispatcher.InvokeAsync(() =>
        {
            SearchResults.Clear();
            foreach (var result in results)
            {
                SearchResults.Add(result);
            }
            IsWaitingForSelection = true;
        });

        var selected = await _selectionCompletionSource.Task;

        await Application.Current.Dispatcher.InvokeAsync(() =>
        {
            IsWaitingForSelection = false;
            SearchResults.Clear();
        });

        return selected;
    }

    [RelayCommand]
    private void SelectResult(BookSearchResult? result)
    {
        _selectionCompletionSource?.TrySetResult(result);
    }

    [RelayCommand]
    private void SkipCurrent()
    {
        _selectionCompletionSource?.TrySetResult(null);
    }

    [RelayCommand]
    private void CancelImport()
    {
        _cancellationTokenSource?.Cancel();
        _selectionCompletionSource?.TrySetCanceled();
    }

    [RelayCommand]
    private void Close(Window window)
    {
        if (IsProcessing)
        {
            var result = MessageBox.Show("가져오기가 진행 중입니다. 취소하시겠습니까?",
                "확인", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                CancelImport();
            }
            else
            {
                return;
            }
        }

        window.Close();
    }

    private void UpdateProgress()
    {
        ProgressText = $"{CurrentIndex} / {TotalCount}";
        ProgressPercentage = TotalCount > 0 ? (double)CurrentIndex / TotalCount * 100 : 0;
    }

    private async Task<Book> CreateBookFromSearchResultAsync(BookSearchResult result, List<Publisher> existingPublishers)
    {
        var book = new Book
        {
            Title = result.Title,
            Author = result.Authors,
            ISBN = result.ISBN,
            PublicationDate = result.PublicationDate,
            Description = result.Description,
            Price = result.Price,
            SalePrice = result.SalePrice,
            BookUrl = result.Url,
            Translator = result.Translators,
            Status = result.Status,
            ReadingStatus = ReadingStatus.Unread,
            CategoryId = SelectedCategory!.Id
        };

        // 출판사 처리
        if (!string.IsNullOrWhiteSpace(result.Publisher))
        {
            var publisher = existingPublishers.FirstOrDefault(p =>
                p.Name.Equals(result.Publisher, StringComparison.OrdinalIgnoreCase));

            if (publisher != null)
            {
                book.PublisherId = publisher.Id;
            }
            else
            {
                // 새 출판사 생성
                var newPublisher = new Publisher { Name = result.Publisher };
                await _publisherRepository.AddPublisherAsync(newPublisher);
                existingPublishers.Add(newPublisher);
                book.PublisherId = newPublisher.Id;
            }
        }

        // 표지 이미지 다운로드
        if (!string.IsNullOrWhiteSpace(result.ThumbnailUrl))
        {
            try
            {
                var imagePath = await _bookSearchService.DownloadCoverImageAsync(
                    result.ThumbnailUrl,
                    $"{result.ISBN}_{DateTime.Now:yyyyMMddHHmmss}");

                if (!string.IsNullOrWhiteSpace(imagePath))
                {
                    book.CoverImagePath = imagePath;
                }
            }
            catch
            {
                // 이미지 다운로드 실패는 무시
            }
        }

        return book;
    }
}
