using System.Collections.ObjectModel;
using System.Windows.Input;
using TaskManagerApp.Models;
using TaskManagerApp.Views;

namespace TaskManagerApp.ViewModels;

public class TaskListViewModel : BaseViewModel
{
    private ObservableCollection<TaskItem> _allTasks = new();
    private ObservableCollection<TaskItem> _tasks = new();
    private TaskItem? _selectedTask;
    private string _searchText = string.Empty;
    private string _filterStatus = "Все";

    public ObservableCollection<TaskItem> Tasks
    {
        get => _tasks;
        set => SetProperty(ref _tasks, value);
    }

    public TaskItem? SelectedTask
    {
        get => _selectedTask;
        set => SetProperty(ref _selectedTask, value);
    }

    public string SearchText
    {
        get => _searchText;
        set
        {
            SetProperty(ref _searchText, value);
            ApplyFilter();
        }
    }

    public string FilterStatus
    {
        get => _filterStatus;
        set
        {
            SetProperty(ref _filterStatus, value);
            ApplyFilter();
        }
    }

    public ICommand LoadTasksCommand { get; }
    public ICommand SelectTaskCommand { get; }
    public ICommand AddTaskCommand { get; }
    public ICommand FilterAllCommand { get; }
    public ICommand FilterActiveCommand { get; }
    public ICommand FilterCompletedCommand { get; }

    public TaskListViewModel()
    {
        LoadTasksCommand = new Command(LoadTasks);
        SelectTaskCommand = new Command<TaskItem>(async (task) => await OnTaskSelected(task));
        AddTaskCommand = new Command(async () => await OnAddTask());
        FilterAllCommand = new Command(() => FilterStatus = "Все");
        FilterActiveCommand = new Command(() => FilterStatus = "Активные");
        FilterCompletedCommand = new Command(() => FilterStatus = "Завершённые");

        LoadTasks();
    }

    private void LoadTasks()
    {
        IsBusy = true;

        _allTasks = new ObservableCollection<TaskItem>
        {
            new()
            {
                Id = 1, Title = "Изучить MVVM паттерн",
                Description = "Прочитать документацию по Model-View-ViewModel и реализовать пример с INotifyPropertyChanged и ICommand.",
                DueDate = new DateTime(2026, 4, 5), IsCompleted = false, Priority = "Высокий"
            },
            new()
            {
                Id = 2, Title = "Сделать домашнее задание",
                Description = "Решить задачи по алгоритмам: сортировка, поиск, рекурсия. Отправить решения до дедлайна.",
                DueDate = new DateTime(2026, 4, 2), IsCompleted = true, Priority = "Высокий"
            },
            new()
            {
                Id = 3, Title = "Купить продукты",
                Description = "Молоко, хлеб, яйца, сыр, овощи для салата, куриное филе.",
                DueDate = new DateTime(2026, 3, 31), IsCompleted = false, Priority = "Средний"
            },
            new()
            {
                Id = 4, Title = "Подготовить презентацию",
                Description = "Создать слайды для выступления по кроссплатформенной разработке на .NET MAUI.",
                DueDate = new DateTime(2026, 4, 10), IsCompleted = false, Priority = "Высокий"
            },
            new()
            {
                Id = 5, Title = "Записаться к врачу",
                Description = "Позвонить в поликлинику и записаться на плановый осмотр к терапевту.",
                DueDate = new DateTime(2026, 4, 7), IsCompleted = false, Priority = "Средний"
            },
            new()
            {
                Id = 6, Title = "Прочитать книгу",
                Description = "Дочитать «Чистый код» Роберта Мартина — осталось 3 главы.",
                DueDate = new DateTime(2026, 4, 15), IsCompleted = false, Priority = "Низкий"
            },
            new()
            {
                Id = 7, Title = "Оплатить коммунальные услуги",
                Description = "Оплатить счета за электричество, воду и интернет через личный кабинет.",
                DueDate = new DateTime(2026, 4, 1), IsCompleted = true, Priority = "Средний"
            },
            new()
            {
                Id = 8, Title = "Тренировка в зале",
                Description = "Выполнить программу: жим лёжа, приседания, становая тяга, подтягивания.",
                DueDate = new DateTime(2026, 3, 31), IsCompleted = false, Priority = "Низкий"
            },
        };

        ApplyFilter();
        IsBusy = false;
    }

    private void ApplyFilter()
    {
        var filtered = _allTasks.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(SearchText))
        {
            var search = SearchText.ToLower();
            filtered = filtered.Where(t =>
                t.Title.ToLower().Contains(search) ||
                t.Description.ToLower().Contains(search));
        }

        filtered = FilterStatus switch
        {
            "Активные" => filtered.Where(t => !t.IsCompleted),
            "Завершённые" => filtered.Where(t => t.IsCompleted),
            _ => filtered
        };

        Tasks = new ObservableCollection<TaskItem>(filtered);
    }

    private async Task OnTaskSelected(TaskItem? task)
    {
        if (task == null) return;

        var parameters = new Dictionary<string, object>
        {
            { "TaskItem", task }
        };

        await Shell.Current.GoToAsync(nameof(TaskDetailPage), parameters);
        SelectedTask = null;
    }

    private async Task OnAddTask()
    {
        var newTask = new TaskItem
        {
            Id = _allTasks.Count + 1,
            Title = "Новая задача",
            Description = "Описание новой задачи",
            DueDate = DateTime.Now.AddDays(7),
            Priority = "Средний"
        };

        var parameters = new Dictionary<string, object>
        {
            { "TaskItem", newTask },
            { "IsNew", true }
        };

        await Shell.Current.GoToAsync(nameof(TaskDetailPage), parameters);
    }

    public void RefreshList()
    {
        ApplyFilter();
    }

    public void AddTask(TaskItem task)
    {
        _allTasks.Add(task);
        ApplyFilter();
    }
}
