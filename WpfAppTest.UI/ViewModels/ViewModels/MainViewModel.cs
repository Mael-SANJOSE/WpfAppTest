using WpfAppTest.UI.Services.Interfaces;

namespace WpfAppTest.UI.ViewModels.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        private readonly INavigationService _navigationService;
        private ViewModelBase _currentView;

        public ViewModelBase CurrentView
        {
            get => _currentView;
            set
            {
                _currentView = value;
                OnPropertyChanged();
            }
        }

        public MainViewModel(INavigationService navigationService)
        {
            _navigationService = navigationService;

            // S'abonner aux changements de vue
            _navigationService.CurrentViewChanged += OnCurrentViewChanged;

            // Navigation initiale
            _navigationService.NavigateTo<ContactListViewModel>();
        }

        private void OnCurrentViewChanged()
        {
            CurrentView = _navigationService.CurrentView;
        }
    }
}
