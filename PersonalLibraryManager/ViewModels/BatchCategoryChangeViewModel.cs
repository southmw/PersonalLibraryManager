using System.Collections.Generic;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PersonalLibraryManager.Models;

namespace PersonalLibraryManager.ViewModels;

public partial class BatchCategoryChangeViewModel : ObservableObject
{
    [ObservableProperty]
    private Category? _selectedCategory;

    public List<Category> Categories { get; }
    public int SelectedBookCount { get; }
    public string SelectedCountText => $"선택된 {SelectedBookCount}권의 도서 카테고리를 변경합니다.";

    public BatchCategoryChangeViewModel(List<Category> categories, int selectedBookCount)
    {
        Categories = categories;
        SelectedBookCount = selectedBookCount;
    }

    [RelayCommand]
    private void Confirm(Window? window)
    {
        if (SelectedCategory == null)
        {
            MessageBox.Show("카테고리를 선택해주세요.", "알림", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (window != null) window.DialogResult = true;
        window?.Close();
    }

    [RelayCommand]
    private void Cancel(Window? window)
    {
        window?.Close();
    }
}
