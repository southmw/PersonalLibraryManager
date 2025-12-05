using System.Collections.Specialized;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using PersonalLibraryManager.Models;
using PersonalLibraryManager.ViewModels;

namespace PersonalLibraryManager.Views;

public partial class BatchImportWindow : Window
{
    public BatchImportWindow()
    {
        InitializeComponent();
        Loaded += OnLoaded;
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        // 로그 메시지 자동 스크롤
        if (DataContext is BatchImportViewModel viewModel)
        {
            viewModel.LogMessages.CollectionChanged += LogMessages_CollectionChanged;
        }
    }

    private void LogMessages_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (e.Action == NotifyCollectionChangedAction.Add && LogListBox.Items.Count > 0)
        {
            LogListBox.ScrollIntoView(LogListBox.Items[^1]);
        }
    }

    private void SearchResultItem_DoubleClick(object sender, MouseButtonEventArgs e)
    {
        if (sender is ListBoxItem item && item.DataContext is BookSearchResult result)
        {
            if (DataContext is BatchImportViewModel viewModel)
            {
                viewModel.SelectResultCommand.Execute(result);
            }
        }
    }

    protected override void OnClosed(EventArgs e)
    {
        if (DataContext is BatchImportViewModel viewModel)
        {
            viewModel.LogMessages.CollectionChanged -= LogMessages_CollectionChanged;
        }
        base.OnClosed(e);
    }

    private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ClickCount == 2)
            MaximizeButton_Click(sender, e);
        else
            DragMove();
    }

    private void MinimizeButton_Click(object sender, RoutedEventArgs e)
    {
        WindowState = WindowState.Minimized;
    }

    private void MaximizeButton_Click(object sender, RoutedEventArgs e)
    {
        WindowState = WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;
    }

    private void CloseButton_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
}
