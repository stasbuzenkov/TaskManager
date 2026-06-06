using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace TaskManager
{
    public class TaskViewModel : INotifyPropertyChanged
    {
        private string _newTaskText;

        public ObservableCollection<TaskItem> Tasks { get; set; }

        public string NewTaskText
        {
            get => _newTaskText;
            set
            {
                _newTaskText = value;
                OnPropertyChanged();
            }
        }

        public int TotalTasks => Tasks.Count;

        public int ActiveTasks
        {
            get
            {
                int count = 0;
                foreach (var task in Tasks)
                {
                    if (!task.IsCompleted) count++;
                }
                return count;
            }
        }

        public int CompletedTasks
        {
            get
            {
                int count = 0;
                foreach (var task in Tasks)
                {
                    if (task.IsCompleted) count++;
                }
                return count;
            }
        }

        public ICommand AddTaskCommand { get; }
        public ICommand DeleteTaskCommand { get; }

        public TaskViewModel()
        {
            Tasks = new ObservableCollection<TaskItem>();
            AddTaskCommand = new RelayCommand(AddTask);
            DeleteTaskCommand = new RelayCommand(DeleteTask);
        }

        private void AddTask(object parameter)
        {
            if (string.IsNullOrWhiteSpace(NewTaskText))
                return;

            TaskItem newTask = new TaskItem(NewTaskText);
            newTask.PropertyChanged += (s, e) => UpdateStatistics();
            Tasks.Add(newTask);
            NewTaskText = string.Empty;
            UpdateStatistics();
        }

        private void DeleteTask(object parameter)
        {
            if (parameter is TaskItem task)
            {
                task.PropertyChanged -= (s, e) => UpdateStatistics();
                Tasks.Remove(task);
                UpdateStatistics();
            }
        }

        private void UpdateStatistics()
        {
            OnPropertyChanged(nameof(TotalTasks));
            OnPropertyChanged(nameof(ActiveTasks));
            OnPropertyChanged(nameof(CompletedTasks));
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}