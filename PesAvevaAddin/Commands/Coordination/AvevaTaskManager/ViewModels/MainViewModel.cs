using PesAvevaAddin.Commands.Coordination.AvevaTaskManager.Infrastructure.TaskServices;
using PesAvevaAddin.Commands.Coordination.AvevaTaskManager.Models;
using PesAvevaAddin.Common.Aveva.ElementSelectionServices;
using PesAvevaAddin.Common.Aveva.ElementShowServices;
using PesAvevaAddin.Common.Logging.LoggingServices;
using PesAvevaAddin.Common.Messaging.DialogServices;
using PesAvevaAddin.Common.MVVM.Commands;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace PesAvevaAddin.Commands.Coordination.AvevaTaskManager.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        #region Фильтры

        // TaskId
        private int _taskIdFilter = 0;
        public int? TaskIdFilter
        {
            get { return _taskIdFilter; }
            set
            {
                if (value == null)
                {
                    _taskIdFilter = 0;
                    OnPropertyChanged();
                    OnApplyFilter();
                    return;
                }

                if (_taskIdFilter == value) return;

                _taskIdFilter = value.Value;
                OnPropertyChanged();
                OnApplyFilter();
            }
        }

        public ButtonCommand ResetTaskIdFilterCommand { get; }


        // Даты создания
        private ObservableCollection<DateTime> _dateCreations = new ObservableCollection<DateTime>();
        public ObservableCollection<DateTime> DateCreations
        {
            get { return _dateCreations; }
            set
            {
                if (_dateCreations == value) return;

                _dateCreations = value;
                OnPropertyChanged();
            }
        }

        // Дата создания с
        private DateTime? _selectedFromDateCreation = null;
        public DateTime? SelectedFromDateCreation
        {
            get { return _selectedFromDateCreation; }
            set
            {
                if (_selectedFromDateCreation == value) return;

                _selectedFromDateCreation = value;
                OnPropertyChanged();
                OnApplyFilter();
            }
        }

        public ButtonCommand ResetFromDateCreationFilterCommand { get; }


        // Дата создания по
        private DateTime? _selectedToDateCreation = null;
        public DateTime? SelectedToDateCreation
        {
            get { return _selectedToDateCreation; }
            set
            {
                if (_selectedToDateCreation == value) return;

                _selectedToDateCreation = value;
                OnPropertyChanged();
                OnApplyFilter();
            }
        }

        public ButtonCommand ResetToDateCreationFilterCommand { get; }


        // Даты изменения
        private ObservableCollection<DateTime> _dateChanges = new ObservableCollection<DateTime>();
        public ObservableCollection<DateTime> DateChanges
        {
            get { return _dateChanges; }
            set
            {
                if (_dateChanges == value) return;

                _dateChanges = value;
                OnPropertyChanged();
            }
        }

        // Дата изменения с
        private DateTime? _selectedFromDateChange = null;
        public DateTime? SelectedFromDateChange
        {
            get { return _selectedFromDateChange; }
            set
            {
                if (_selectedFromDateChange == value) return;

                _selectedFromDateChange = value;
                OnPropertyChanged();
                OnApplyFilter();
            }
        }

        public ButtonCommand ResetFromDateChangeFilterCommand { get; }


        // Дата изменения по
        private DateTime? _selectedToDateChange = null;
        public DateTime? SelectedToDateChange
        {
            get { return _selectedToDateChange; }
            set
            {
                if (_selectedToDateChange == value) return;

                _selectedToDateChange = value;
                OnPropertyChanged();
                OnApplyFilter();
            }
        }

        public ButtonCommand ResetToDateChangeFilterCommand { get; }


        // Статусы заданий
        private ObservableCollection<bool> _taskStatuses = new ObservableCollection<bool>();
        public ObservableCollection<bool> TaskStatuses
        {
            get { return _taskStatuses; }
            set
            {
                if (_taskStatuses == value) return;

                _taskStatuses = value;
                OnPropertyChanged();
            }
        }

        private bool? _selectedTaskStatus = null;
        public bool? SelectedTaskStatus
        {
            get { return _selectedTaskStatus; }
            set
            {
                if (_selectedTaskStatus == value) return;

                _selectedTaskStatus = value;
                OnPropertyChanged();
                OnApplyFilter();
            }
        }

        public ButtonCommand ResetTaskStatusFilterCommand { get; }

        #endregion

        #region Таблица и выбранное задание

        //для хранения полного списка заданий используется _fullTaskList, TaskList используется только для вывода
        private List<TaskRowContainer> _fullTaskList = new List<TaskRowContainer>();
        private ObservableCollection<TaskRowContainer> _taskList = new ObservableCollection<TaskRowContainer>();
        public ObservableCollection<TaskRowContainer> TaskList
        {
            get { return _taskList; }
            set
            {
                if (_taskList == value) return;
                _taskList = value;
                OnPropertyChanged();
            }
        }

        public ButtonCommand UpdateTableCommand { get; }

        private TaskRowContainer _selectedTask = null;
        public TaskRowContainer SelectedTask
        {
            get { return _selectedTask; }
            set
            {
                if (_selectedTask == value) return;
                _selectedTask = value;
                OnPropertyChanged();
            }
        }

        public ButtonCommand ShowElementCommand { get; }
        public ButtonCommand CloseTaskCommand { get; }
        public ButtonCommand OpenTaskCommand { get; }


        #endregion

        #region Создание задание
        public ButtonCommand SelectModelElementCommand { get; }

        private int[] _selectedElementId = null;
        public int[] SelectedElementId
        {
            get { return _selectedElementId; }
            set
            {
                if (value == _selectedElementId) return;
                _selectedElementId = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(SelectedElementIdString));
            }
        }

        public string SelectedElementIdString
        {
            get
            {
                if (SelectedElementId?.Length == 2) return $"{SelectedElementId[0]}/{SelectedElementId[1]}";
                else return string.Empty;
            }
        }

        private string _newTaskDescription = string.Empty;
        public string NewTaskDescription
        {
            get { return _newTaskDescription; }
            set
            {
                if (_newTaskDescription == value) return;
                _newTaskDescription = value;
                OnPropertyChanged();
            }
        }

        public ButtonCommand CreateTaskCommand { get; }
        #endregion


        private readonly IDialogService _dialogService;
        private readonly ILoggingService _loggingService;
        private readonly ITaskService _taskService;
        private readonly IElementSelectionService _elementSelectionService;
        private readonly IElementShowService _elementShowService;

        public MainViewModel(IDialogService dialogService, ILoggingService loggingService, ITaskService taskService, 
            IElementSelectionService elementSelectionService, IElementShowService elementShowService)
        {
            loggingService.Log("Инициализация интерфейсов");
            _loggingService = loggingService;
            _dialogService = dialogService;
            _taskService = taskService;
            _elementSelectionService = elementSelectionService;
            _elementShowService = elementShowService;

            //кнопки для фильтров
            _loggingService.Log("Привязка кнопок сброса филтров");
            ResetTaskIdFilterCommand = new ButtonCommand(OnResetTaskIdFilter);
            ResetFromDateCreationFilterCommand = new ButtonCommand(OnResetFromDateCreationFilter);
            ResetToDateCreationFilterCommand = new ButtonCommand(OnResetToDateCreationFilter);
            ResetFromDateChangeFilterCommand = new ButtonCommand(OnResetFromDateChangeFilter);
            ResetToDateChangeFilterCommand = new ButtonCommand(OnResetToDateChangeFilter);
            ResetTaskStatusFilterCommand = new ButtonCommand(OnResetTaskStatusFilter);

            //кнопки для таблицы и выбранного задания
            _loggingService.Log("Привязка кнопок взаимодействия с таблицей");
            UpdateTableCommand = new ButtonCommand(OnUpdateTable);
            ShowElementCommand = new ButtonCommand(OnShowElement);
            CloseTaskCommand = new ButtonCommand(OnCloseTask);
            OpenTaskCommand = new ButtonCommand(OnOpenTask);

            //кнопки для создания задания
            _loggingService.Log("Привязка кнопок создания задания");
            SelectModelElementCommand = new ButtonCommand(OnSelectModelElement);
            CreateTaskCommand = new ButtonCommand(OnCreateTask);

            OnUpdateTable();

            _loggingService.Log("Инициализация закончена");
        }


        #region Методы

        //фильтры
        private void OnResetTaskIdFilter()
        {
            TaskIdFilter = 0;
        }

        private void OnResetFromDateCreationFilter()
        {
            SelectedFromDateCreation = null;
        }

        private void OnResetToDateCreationFilter()
        {
            SelectedToDateCreation = null;
        }

        private void OnResetFromDateChangeFilter()
        {
            SelectedFromDateChange = null;
        }

        private void OnResetToDateChangeFilter()
        {
            SelectedToDateChange = null;
        }

        private void OnResetTaskStatusFilter()
        {
            SelectedTaskStatus = null;
        }

        private bool _updateFilterDataActive = false;
        private void OnApplyFilter()
        {
            if (_updateFilterDataActive) return;

            var filteredTasks = _fullTaskList.Where(task =>
                
                // ID задания
                (TaskIdFilter == 0 || task.TaskId == TaskIdFilter)

                // Дата создания
                && (!SelectedFromDateCreation.HasValue ||
                    task.DateCreate.Date >= SelectedFromDateCreation.Value)

                && (!SelectedToDateCreation.HasValue ||
                    task.DateCreate.Date <= SelectedToDateCreation.Value)

                // Дата изменения
                && (!SelectedFromDateChange.HasValue ||
                    task.DateChange.Date >= SelectedFromDateChange.Value)

                && (!SelectedToDateChange.HasValue ||
                    task.DateChange.Date <= SelectedToDateChange.Value)

                // Статус задания
                && (!SelectedTaskStatus.HasValue ||
                    task.IsActive == SelectedTaskStatus.Value)
            );

            TaskList = new ObservableCollection<TaskRowContainer>(filteredTasks);
        }

        private void OnUpdateFilterData()
        {
            _updateFilterDataActive = true;

            //сохраняем выбранные значения фильтров (кроме ID)
            var dateCreateFrom = SelectedFromDateCreation;
            var dateCreateTo = SelectedToDateCreation;
            var dateChangeFrom = SelectedFromDateChange;
            var dateChangeTo = SelectedToDateChange;
            var isActive = SelectedTaskStatus;

            //сбрасываем выбранные значения (кроме ID)
            OnResetFromDateCreationFilter();
            OnResetToDateCreationFilter();
            OnResetFromDateChangeFilter();
            OnResetToDateChangeFilter();
            OnResetTaskStatusFilter();

            //обновляем списки фильтров
            DateCreations = new ObservableCollection<DateTime>(_fullTaskList.Select(elem => elem.DateCreate).Distinct().OrderBy(elem => elem).ToList());
            DateChanges = new ObservableCollection<DateTime>(_fullTaskList.Select(elem => elem.DateChange).Distinct().OrderBy(elem => elem).ToList());
            TaskStatuses = new ObservableCollection<bool>(_fullTaskList.Select(elem => elem.IsActive).Distinct().OrderBy(elem => elem).ToList());

            //возвращаем значения
            if (dateCreateFrom != null && DateCreations.Contains(dateCreateFrom.Value))
                SelectedFromDateCreation = dateCreateFrom.Value;

            if (dateCreateTo != null && DateCreations.Contains(dateCreateTo.Value))
                SelectedToDateCreation = dateCreateTo.Value;

            if (dateChangeFrom != null && DateChanges.Contains(dateChangeFrom.Value))
                SelectedFromDateChange = dateChangeFrom.Value;

            if (dateChangeTo != null && DateChanges.Contains(dateChangeTo.Value))
                SelectedToDateChange = dateChangeTo.Value;

            if (isActive != null && TaskStatuses.Contains(isActive.Value))
                SelectedTaskStatus = isActive.Value;

            _updateFilterDataActive = false;
            OnApplyFilter();
        }

        //существующие задания
        private void OnUpdateTable()
        {
            _loggingService.Log("Обновление таблицы");

            var result = _taskService.GetTasks(out List<TaskRowContainer> tasks, out string message);
            if (result)
            {
                int selectedTaskId = 0;
                if (SelectedTask != null) selectedTaskId = SelectedTask.TaskId;
                SelectedTask = null;

                _fullTaskList = tasks;
                OnUpdateFilterData();

                if (selectedTaskId != 0) SelectedTask = _fullTaskList.FirstOrDefault(elem => elem.TaskId == selectedTaskId);
                _loggingService.Log("Обновление таблицы окончено");
            }
            else
            {
                _dialogService.ShowErrorDialog("Ошибка", $"Не удалось загрузить данные о заданиях.\n{message}");
                _loggingService.Log($"Обновление таблицы окончено с ошибкой: {message}", LogLevel.Error);
                return;
            }
        }

        private void OnShowElement()
        {
            _loggingService.Log("Начат показ элемента в модели");
            if (SelectedTask == null)
            {
                _dialogService.ShowErrorDialog("Ошибка", "Вы не выбрали задание");
                _loggingService.Log("Пользователь не выбрал задание", LogLevel.Warning);
                return;
            }

            var result = _elementShowService.ShowElement(SelectedTask.ElementReference, true, true, out string message);
            if (!result)
            {
                _dialogService.ShowErrorDialog("Ошибка", $"Не удалось показать элемент.\n{message}");
                _loggingService.Log($"Не удалось показать элемент: {message}", LogLevel.Error);
                return;
            }
            _loggingService.Log("Элемент показан");
        }

        private void OnCloseTask()
        {
            _loggingService.Log("Начато закрытие задания");
            if (SelectedTask == null)
            {
                _dialogService.ShowErrorDialog("Ошибка", "Вы не выбрали задание");
                _loggingService.Log("Пользователь не выбрал задание", LogLevel.Warning);
                return;
            }

            var onRefTask = SelectedTask;
            var result = _taskService.CloseTask(ref onRefTask, out string message);

            if (!result)
            {
                _dialogService.ShowErrorDialog("Ошибка", $"Не удалось закрыть задание.\n{message}");
                _loggingService.Log($"Не удалось закрыть задание: {message}", LogLevel.Error);
                return;
            }

            _dialogService.ShowDialog("Сообщение", "Задание закрыто");
            _loggingService.Log("Задание закрыто");
            OnUpdateFilterData();
        }

        private void OnOpenTask()
        {
            _loggingService.Log("Начато открытие задания");
            if (SelectedTask == null)
            {
                _dialogService.ShowErrorDialog("Ошибка", "Вы не выбрали задание");
                _loggingService.Log("Пользователь не выбрал задание", LogLevel.Warning);
                return;
            }

            var onRefTask = SelectedTask;
            var result = _taskService.OpenTask(ref onRefTask, out string message);

            if (!result)
            {
                _dialogService.ShowErrorDialog("Ошибка", $"Не удалось открыть задание.\n{message}");
                _loggingService.Log($"Не удалось открыть задание: {message}", LogLevel.Error);
                return;
            }

            _dialogService.ShowDialog("Сообщение", "Задание открыто");
            _loggingService.Log("Задание открыто");
            OnUpdateFilterData();
        }

        //новые задания
        private void OnSelectModelElement()
        {
            _loggingService.Log("Начат выбор элемента");

            var result = _elementSelectionService.PickElement("Выберите элемент", out int[] elementReference, out string message);

            if (result == SelectionResults.Canceled)
            {
                _loggingService.Log($"Пользователь отказался от выбора элемента: {message}", LogLevel.Warning);
                return;
            }
            else if (result == SelectionResults.Error)
            {
                _dialogService.ShowErrorDialog("Ошибка", $"Не удалось выбрать элемент.\n{message}");
                _loggingService.Log($"Ошибка при выборе элемента: {message}", LogLevel.Error);
                return;
            }

            SelectedElementId = elementReference;
            _loggingService.Log("Элемент выбран");
        }

        private void OnCreateTask()
        {
            _loggingService.Log("Начато создание задания");
            if (!(SelectedElementId?.Length == 2))
            {
                _dialogService.ShowErrorDialog("Ошибка", "Вы не выбрали элемент модели");
                _loggingService.Log("Пользователь не выбрал элемент", LogLevel.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(NewTaskDescription))
            {
                _dialogService.ShowErrorDialog("Ошибка", "Вы не заполнили описание для нового задания");
                _loggingService.Log("Пользователь не заполнил описание", LogLevel.Warning);
                return;
            }

            var newTask = new TaskRowContainer()
            {
                Description = NewTaskDescription,
                ElementReference = SelectedElementId
            };

            var result = _taskService.CreateTask(newTask, out string message);

            if (!result)
            {
                _dialogService.ShowErrorDialog("Ошибка", $"Не удалось создать задание.\n {message}");
                _loggingService.Log($"Не удалось создать задание: {message}", LogLevel.Error);
                return;
            }

            _loggingService.Log("Задание создано");
            _dialogService.ShowDialog("Сообщение", "Задание создано");
            SelectedElementId = null;
            NewTaskDescription = string.Empty;
            OnUpdateTable();
        }

        #endregion
    }
}
