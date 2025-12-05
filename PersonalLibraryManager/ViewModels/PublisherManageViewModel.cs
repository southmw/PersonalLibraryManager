using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PersonalLibraryManager.DataAccess;
using PersonalLibraryManager.Models;

namespace PersonalLibraryManager.ViewModels;

public partial class PublisherManageViewModel : ObservableObject
{
    private readonly IPublisherRepository _publisherRepository;

    [ObservableProperty]
    private ObservableCollection<Publisher> _publishers = new();

    [ObservableProperty]
    private Publisher? _selectedPublisher;

    [ObservableProperty]
    private string _newPublisherName = string.Empty;

    [ObservableProperty]
    private string _newPublisherWebsite = string.Empty;

    [ObservableProperty]
    private string _newPublisherDescription = string.Empty;

    [ObservableProperty]
    private bool _isEditMode;

    [ObservableProperty]
    private string _editButtonText = "추가";

    public PublisherManageViewModel(IPublisherRepository publisherRepository)
    {
        _publisherRepository = publisherRepository;
    }

    [RelayCommand]
    public async Task LoadPublishersAsync()
    {
        var publishers = await _publisherRepository.GetAllPublishersAsync();
        Publishers = new ObservableCollection<Publisher>(publishers);
    }

    partial void OnSelectedPublisherChanged(Publisher? value)
    {
        if (value != null)
        {
            IsEditMode = true;
            EditButtonText = "수정";
            NewPublisherName = value.Name;
            NewPublisherWebsite = value.Website ?? string.Empty;
            NewPublisherDescription = value.Description ?? string.Empty;
        }
        else
        {
            ClearForm();
        }
    }

    [RelayCommand]
    private async Task SavePublisherAsync()
    {
        if (string.IsNullOrWhiteSpace(NewPublisherName))
        {
            MessageBox.Show("출판사 이름을 입력해주세요.", "입력 오류", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (IsEditMode && SelectedPublisher != null)
        {
            SelectedPublisher.Name = NewPublisherName;
            SelectedPublisher.Website = string.IsNullOrWhiteSpace(NewPublisherWebsite) ? null : NewPublisherWebsite;
            SelectedPublisher.Description = string.IsNullOrWhiteSpace(NewPublisherDescription) ? null : NewPublisherDescription;
            await _publisherRepository.UpdatePublisherAsync(SelectedPublisher);
            MessageBox.Show("출판사가 수정되었습니다.", "수정 완료");
        }
        else
        {
            var newPublisher = new Publisher
            {
                Name = NewPublisherName,
                Website = string.IsNullOrWhiteSpace(NewPublisherWebsite) ? null : NewPublisherWebsite,
                Description = string.IsNullOrWhiteSpace(NewPublisherDescription) ? null : NewPublisherDescription
            };
            await _publisherRepository.AddPublisherAsync(newPublisher);
            MessageBox.Show("출판사가 추가되었습니다.", "추가 완료");
        }

        await LoadPublishersAsync();
        ClearForm();
    }

    [RelayCommand]
    private async Task DeletePublisherAsync()
    {
        if (SelectedPublisher == null) return;

        var result = MessageBox.Show(
            $"'{SelectedPublisher.Name}' 출판사를 삭제하시겠습니까?",
            "삭제 확인",
            MessageBoxButton.YesNo,
            MessageBoxImage.Question);

        if (result == MessageBoxResult.Yes)
        {
            try
            {
                await _publisherRepository.DeletePublisherAsync(SelectedPublisher.Id);
                MessageBox.Show("출판사가 삭제되었습니다.", "삭제 완료");
                await LoadPublishersAsync();
                ClearForm();
            }
            catch
            {
                MessageBox.Show("삭제 중 오류가 발생했습니다.", "삭제 실패", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    [RelayCommand]
    private void ClearForm()
    {
        SelectedPublisher = null;
        NewPublisherName = string.Empty;
        NewPublisherWebsite = string.Empty;
        NewPublisherDescription = string.Empty;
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
