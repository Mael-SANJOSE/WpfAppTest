using System.Windows.Input;
using WpfAppTest.UI.Services.Interfaces;

namespace WpfAppTest.UI.ViewModels.ViewModels
{
    public class ConfirmationViewModel : ViewModelBase
    {
        private readonly IDialogService _dialogService;
        public ICommand NoCommand { get; }
        public ICommand YesCommand { get; }

        public ConfirmationViewModel(string title, string message, IDialogService dialogService)
        {
            Title = title;
            Message = message;

            _dialogService = dialogService;

            NoCommand = new RelayCommand(CloseWindowNoOption);
            YesCommand = new RelayCommand(CloseWindowYesOption);
        }

        private string _title = string.Empty;
        public string Title
        {
            get => _title;
            set
            {
                _title = value;
                OnPropertyChanged();
            }
        }


        private string _message = string.Empty;
        public string Message
        {
            get => _message;
            set
            {
                _message = value;
                OnPropertyChanged();
            }
        }

        private void CloseWindowNoOption()
        {
            _dialogService.CloseDialog(this, false);
        }

        private void CloseWindowYesOption()
        {
            _dialogService.CloseDialog(this, true);
        }
    }
}
