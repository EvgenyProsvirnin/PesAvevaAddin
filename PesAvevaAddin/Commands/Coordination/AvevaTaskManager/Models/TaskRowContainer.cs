using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace PesAvevaAddin.Commands.Coordination.AvevaTaskManager.Models
{
    public class TaskRowContainer : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private int _taskId = 0;
        public int TaskId
        {
            get { return _taskId; }
            set 
            {
                if (_taskId == value) return;
                _taskId = value; 
                OnPropertyChanged(); 
            }
        }

        private DateTime _dateCreate = DateTime.Now;
        public DateTime DateCreate
        {
            get { return _dateCreate; }
            set
            {
                if (_dateCreate == value) return;
                _dateCreate = value;
                OnPropertyChanged();
            }
        }

        private DateTime _dateChange = DateTime.Now;
        public DateTime DateChange
        {
            get { return _dateChange; }
            set
            {
                if (_dateChange == value) return;
                _dateChange = value;
                OnPropertyChanged();
            }
        }

        private bool _isActive = false;
        public bool IsActive
        {
            get { return _isActive; }
            set
            {
                if (_isActive == value) return;
                _isActive = value;
                OnPropertyChanged();
            }
        }

        private string _description = string.Empty;
        public string Description
        {
            get { return _description; }
            set
            {
                if (_description == value) return;
                _description = value;
                OnPropertyChanged();
            }
        }

        private int[] _elementReference = null;
        public int[] ElementReference
        {
            get { return _elementReference; }
            set
            {
                if (_elementReference == value) return;
                _elementReference = value;
                OnPropertyChanged();
            }
        }
    }
}
