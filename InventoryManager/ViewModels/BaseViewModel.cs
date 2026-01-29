using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace InventoryManager.ViewModels
{
    public abstract class BaseViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        protected virtual bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
        {
            if (EqualityComparer<T>.Default.Equals(field, value))
                return false;

            field = value;
            OnPropertyChanged(propertyName);
            return true;
        }

        private bool _isBusy;
        public bool IsBusy
        {
            get => _isBusy;
            set => SetProperty(ref _isBusy, value);
        }

        private string _busyMessage = "Loading...";
        public string BusyMessage
        {
            get => _busyMessage;
            set => SetProperty(ref _busyMessage, value);
        }

        private string? _errorMessage;
        public string? ErrorMessage
        {
            get => _errorMessage;
            set => SetProperty(ref _errorMessage, value);
        }

        private string? _successMessage;
        public string? SuccessMessage
        {
            get => _successMessage;
            set => SetProperty(ref _successMessage, value);
        }

        protected void ClearMessages()
        {
            ErrorMessage = null;
            SuccessMessage = null;
        }

        protected void ShowError(string message)
        {
            ErrorMessage = message;
            SuccessMessage = null;
        }

        protected void ShowSuccess(string message)
        {
            SuccessMessage = message;
            ErrorMessage = null;
        }

        protected async Task ExecuteAsync(Func<Task> operation, string? busyMessage = null)
        {
            if (IsBusy)
                return;

            try
            {
                IsBusy = true;
                if (!string.IsNullOrEmpty(busyMessage))
                    BusyMessage = busyMessage;

                ClearMessages();
                await operation();
            }
            catch (Exception ex)
            {
                ShowError($"An error occurred: {ex.Message}");
            }
            finally
            {
                IsBusy = false;
            }
        }

        protected async Task<T?> ExecuteAsync<T>(Func<Task<T>> operation, string? busyMessage = null)
        {
            if (IsBusy)
                return default(T);

            try
            {
                IsBusy = true;
                if (!string.IsNullOrEmpty(busyMessage))
                    BusyMessage = busyMessage;

                ClearMessages();
                return await operation();
            }
            catch (Exception ex)
            {
                ShowError($"An error occurred: {ex.Message}");
                return default(T);
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}