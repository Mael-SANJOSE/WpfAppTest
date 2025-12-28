using Azure;

namespace WpfAppTest.Core.Models
{
    public class Contact : ModelBase
    {        
        public int Id { get; set; }

        private string _firstname = "Veuillez saisir un prénom";
        public string Firstname
        {
            get => _firstname;
            set
            {
                _firstname = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(FullName));
                ValidateFirstname();
            }
        }

        private string _lastname = "Veuillez saisir un nom";
        public string Lastname
        {
            get => _lastname;
            set
            {
                _lastname = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(FullName));
                ValidateLastname();
            }
        }

        public string FullName => $"{_firstname} {_lastname}";

        private void ValidateFirstname()
        {
            ClearErrors(nameof(Firstname));
            if (string.IsNullOrWhiteSpace(Firstname))
                AddError(nameof(Firstname), "Le prénom est requis");
            else if (Firstname.Length < 1)
                AddError(nameof(Firstname), "Le prénom doit contenir au moins 1 caractère");
            else if (Firstname.Length > 50)
                AddError(nameof(Firstname), "Le prénom doit contenir au maximum 50 caractères");
        }

        private void ValidateLastname()
        {
            ClearErrors(nameof(Lastname));
            if (string.IsNullOrWhiteSpace(Lastname))
                AddError(nameof(Lastname), "Le nom est requis");
            else if (Lastname.Length < 1)
                AddError(nameof(Lastname), "Le nom doit contenir au moins 1 caractère");
            else if (Lastname.Length > 50)
                AddError(nameof(Lastname), "Le nom doit contenir au maximum 50 caractères");
        }
    }
}
