using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PersonalLibraryManager.DataAccess;
using PersonalLibraryManager.Models;

namespace PersonalLibraryManager.ViewModels;

public partial class CategoryManageViewModel : ObservableObject
{
    private readonly ICategoryRepository _categoryRepository;

    [ObservableProperty]
    private ObservableCollection<Category> _categories = new();

    [ObservableProperty]
    private Category? _selectedCategory;

    [ObservableProperty]
    private string _newCategoryName = string.Empty;

    [ObservableProperty]
    private string _newCategoryDescription = string.Empty;

    [ObservableProperty]
    private bool _isEditMode;

    [ObservableProperty]
    private string _editButtonText = "추가";

    public CategoryManageViewModel(ICategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }

    [RelayCommand]
    public async Task LoadCategoriesAsync()
    {
        var categories = await _categoryRepository.GetAllCategoriesAsync();
        Categories = new ObservableCollection<Category>(categories);
    }

    partial void OnSelectedCategoryChanged(Category? value)
    {
        if (value != null)
        {
            IsEditMode = true;
            EditButtonText = "수정";
            NewCategoryName = value.Name;
            NewCategoryDescription = value.Description ?? string.Empty;
        }
        else
        {
            ClearForm();
        }
    }

    [RelayCommand]
    private async Task SaveCategoryAsync()
    {
        if (string.IsNullOrWhiteSpace(NewCategoryName))
        {
            MessageBox.Show("카테고리 이름을 입력해주세요.", "입력 오류", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (IsEditMode && SelectedCategory != null)
        {
            SelectedCategory.Name = NewCategoryName;
            SelectedCategory.Description = NewCategoryDescription;
            await _categoryRepository.UpdateCategoryAsync(SelectedCategory);
            MessageBox.Show("카테고리가 수정되었습니다.", "수정 완료");
        }
        else
        {
            var newCategory = new Category
            {
                Name = NewCategoryName,
                Description = NewCategoryDescription
            };
            await _categoryRepository.AddCategoryAsync(newCategory);
            MessageBox.Show("카테고리가 추가되었습니다.", "추가 완료");
        }

        await LoadCategoriesAsync();
        ClearForm();
    }

    [RelayCommand]
    private async Task DeleteCategoryAsync()
    {
        if (SelectedCategory == null) return;

        var result = MessageBox.Show(
            $"'{SelectedCategory.Name}' 카테고리를 삭제하시겠습니까?\n이 카테고리에 속한 도서가 있으면 삭제할 수 없습니다.",
            "삭제 확인",
            MessageBoxButton.YesNo,
            MessageBoxImage.Question);

        if (result == MessageBoxResult.Yes)
        {
            try
            {
                await _categoryRepository.DeleteCategoryAsync(SelectedCategory.Id);
                MessageBox.Show("카테고리가 삭제되었습니다.", "삭제 완료");
                await LoadCategoriesAsync();
                ClearForm();
            }
            catch
            {
                MessageBox.Show("이 카테고리에 속한 도서가 있어 삭제할 수 없습니다.", "삭제 실패", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    [RelayCommand]
    private void ClearForm()
    {
        SelectedCategory = null;
        NewCategoryName = string.Empty;
        NewCategoryDescription = string.Empty;
        IsEditMode = false;
        EditButtonText = "추가";
    }

    [RelayCommand]
    private void Close(Window window)
    {
        window.DialogResult = true;
        window.Close();
    }
}
