using System.Windows.Input;
using WpfAppTest.Core.FunctionalServices.ContactService;
using WpfAppTest.Core.FunctionalServices.ContactService.Enums;
using WpfAppTest.Core.Models;
using WpfAppTest.UI.Enums;
using WpfAppTest.UI.Messages;
using WpfAppTest.UI.Services.Interfaces;
using WpfAppTest.UI.ViewModels.Interfaces;

namespace WpfAppTest.UI.ViewModels.ViewModels
{
    public class ContactDetailViewModel : ViewModelBase, INavigable
    {
        private readonly IContactService _contactService;
        private readonly INavigationService _navigationService;
        private readonly IMessengerService _messengerService;
        private readonly IDialogService _dialogService;

        private string _beforeUpdateContactFullName;

        private ScreenMode ScreenMode { get; set; }
        public ICommand SaveCommand { get; }

       

        public ContactDetailViewModel(
            IContactService contactService,
            INavigationService navigationService,
            IMessengerService messengerService,
            IDialogService dialogService)
        {
            _contactService = contactService;
            _navigationService = navigationService;
            _messengerService = messengerService;
            _dialogService = dialogService;

            SaveCommand = new RelayCommand(Save);
        }

        private async void Save()
        {
            if (ScreenMode == ScreenMode.Creation)
            {
                // Affichage de la fenêtre de confirmation
                ConfirmationViewModel confirmationViewModel = new ConfirmationViewModel(@"Ajouter un nouveau contact ?", $@"Voulez-vous réellement ajouter le nouveau contact {Contact.Firstname} {Contact.Lastname} ?", _dialogService);
                bool? showDialogResult = _dialogService.ShowDialog(confirmationViewModel);

                if (showDialogResult.HasValue && showDialogResult.Value)
                {
                    CreateStatus createAsyncReturn = await _contactService.CreateAsync(Contact);

                    if (createAsyncReturn == CreateStatus.AlreadyExists)
                    {
                        InformationViewModel informationViewModel = new InformationViewModel(@"Contact déjà existant", $@"Le contact {Contact.Firstname} {Contact.Lastname} existe déjà", _dialogService);
                        _dialogService.ShowDialog(informationViewModel);
                    }
                    else
                    {
                        // Envoyer un message pour notifier les autres vues
                        _messengerService.Send(new ContactSavedMessage(Contact));

                        NavigateBack();
                    }
                }
            }
            else
            {
                // Affichage de la fenêtre de confirmation
                ConfirmationViewModel confirmationViewModel = new ConfirmationViewModel(@"Modifier le contact ?", $@"Voulez-vous réellement modifier le contact {_beforeUpdateContactFullName} ?", _dialogService);
                bool? showDialogResult = _dialogService.ShowDialog(confirmationViewModel);

                if (showDialogResult.HasValue && showDialogResult.Value)
                {
                    UpdateStatus updateAsyncReturn = await _contactService.Update(Contact);

                    if (updateAsyncReturn == UpdateStatus.AlreadyExists)
                    {
                        InformationViewModel informationViewModel = new InformationViewModel(@"Contact déjà existant", $@"Le contact {Contact.Firstname} {Contact.Lastname} existe déjà", _dialogService);
                        _dialogService.ShowDialog(informationViewModel);
                    }
                    else
                    { 
                        // Envoyer un message pour notifier les autres vues
                        _messengerService.Send(new ContactSavedMessage(Contact));

                        NavigateBack();
                    }
                }
            }
        }

        public void OnNavigatedTo(params object[] parameters)
        {
            if (parameters.Length > 0 && parameters[0] is ScreenMode)
                ScreenMode = (ScreenMode)parameters[0];

            switch (ScreenMode)
            {
                case ScreenMode.Modification:
                    Contact contact = (Contact)parameters[1];

                    // Mode édition
                    Contact = contact;
                    _beforeUpdateContactFullName = contact.FullName;
                    Title = $"Modifier {contact.FullName}";

                    break;

                default:
                    // Mode création
                    Contact = new Contact();
                    Title = "Nouveau contact";

                    break;
            }
        }

        private void NavigateBack()
        {
            _navigationService.NavigateTo<ContactListViewModel>();
        }

        private Contact _contact;

        public Contact Contact
        {
            get => _contact;
            set
            {
                _contact = value;
                OnPropertyChanged();
            }
        }

        private string _title;

        public string Title
        {
            get => _title;
            set
            {
                _title = value;
                OnPropertyChanged();
            }
        }
    }
}
