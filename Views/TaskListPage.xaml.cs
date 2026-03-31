using TaskManagerApp.ViewModels;

namespace TaskManagerApp.Views;

public partial class TaskListPage : ContentPage
{
    public TaskListPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is TaskListViewModel vm)
        {
            vm.RefreshList();
        }
    }
}
