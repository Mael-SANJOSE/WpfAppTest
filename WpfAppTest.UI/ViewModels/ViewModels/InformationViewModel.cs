using System.Windows.Input;
using WpfAppTest.UI.Services.Interfaces;

namespace WpfAppTest.UI.ViewModels.ViewModels
{
    public class InformationViewModel : ViewModelBase
    {
        private readonly IDialogService _dialogService;
        public ICommand OKCommand { get; }

        public InformationViewModel(string title, string message, IDialogService dialogService)
        {
            Title = title;
            Message = message;

            _dialogService = dialogService;

            OKCommand = new RelayCommand(CloseWindow);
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

        private void CloseWindow()
        {
            _dialogService.CloseDialog(this);
        }
    }
}
