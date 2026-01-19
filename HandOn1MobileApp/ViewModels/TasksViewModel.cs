using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HandOn1MobileApp.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Text;

namespace HandOn1MobileApp.ViewModels
{
    public partial class TasksViewModel : ObservableObject
    {
        public ObservableCollection<TaskItem> Tasks { get; } = new();

        [ObservableProperty]
        private string newTaskTitle = string.Empty;

        // Nhận SelectedItem từ CollectionView (Mode=OneWayToSource)
        [ObservableProperty]
        private TaskItem? selectedTask;

        // Thống kê dạng computed property (MultiBinding sẽ dùng)
        public int TotalCount => Tasks.Count;
        public int CompletedCount => Tasks.Count(t => t.IsCompleted);

        public TasksViewModel()
        {
            Tasks.CollectionChanged += Tasks_CollectionChanged;
        }

        private void Tasks_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            if (e.NewItems != null)
            {
                foreach (TaskItem item in e.NewItems)
                    item.PropertyChanged += TaskItem_PropertyChanged;
            }

            if (e.OldItems != null)
            {
                foreach (TaskItem item in e.OldItems)
                    item.PropertyChanged -= TaskItem_PropertyChanged;
            }

            RaiseStatsChanged();
        }

        private void TaskItem_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(TaskItem.IsCompleted))
                RaiseStatsChanged();
        }

        private void RaiseStatsChanged()
        {
            OnPropertyChanged(nameof(TotalCount));
            OnPropertyChanged(nameof(CompletedCount));
        }

        private bool CanAddTask() => !string.IsNullOrWhiteSpace(NewTaskTitle);

        partial void OnNewTaskTitleChanged(string value)
            => AddTaskCommand.NotifyCanExecuteChanged();

        // Command Add task (Command binding)
        // Nhận parameter từ x:Reference (Button.CommandParameter lấy từ Entry.Text)
        [RelayCommand(CanExecute = nameof(CanAddTask))]
        private void AddTask(string? titleFromEntry)
        {
            var title = (titleFromEntry ?? NewTaskTitle ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(title))
                return;

            Tasks.Add(new TaskItem { Title = title, IsCompleted = false });

            NewTaskTitle = string.Empty;
            // Stats auto update nhờ CollectionChanged
        }

        // (Thêm để minh hoạ RelativeSource từ ItemTemplate gọi về ViewModel)
        [RelayCommand]
        private void RemoveTask(TaskItem? task)
        {
            if (task is null) return;
            Tasks.Remove(task);
        }
    }
}
