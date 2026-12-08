using CommunityToolkit.Mvvm.ComponentModel;

namespace FileLibComander.App.ViewModels;

public partial class MainWindowViewModel : ObservableObject
{
    [ObservableProperty]
    private string _title = "File Lib Comander";
}
