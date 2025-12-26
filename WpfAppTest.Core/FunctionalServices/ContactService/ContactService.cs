using System.Data;
using WpfAppTest.Core.FunctionalServices.ContactService.Enums;
using WpfAppTest.Core.Models;
using WpfAppTest.Data.Repositories.Interfaces.Common;
using UpdateStatus = WpfAppTest.Core.FunctionalServices.ContactService.Enums.UpdateStatus;

namespace WpfAppTest.Core.FunctionalServices.ContactService
{
    public class ContactService : IContactService
    {
        private readonly IContactRepository _repository;

        public ContactService(IContactRepository repository)
        {
            _repository = repository;
        }

        /// <summary>
        /// Create a contact
        /// </summary>
        /// <param name="contact">The contact to create</param>
        /// <returns></returns>
        public async Task<CreateStatus> CreateAsync(Contact contact)
        {
            // On contrôle que le contact n'existe pas déjà
            Data.Entities.Common.Contact? contactAlreadyExists = await _repository.GetByFirstnameAndLastnameAsync(contact.Firstname, contact.Lastname);
            if (contactAlreadyExists != null)
                return CreateStatus.AlreadyExists;

            await _repository.CreateAsync(new Data.Entities.Common.Contact() { Id = contact.Id, Firstname = contact.Firstname, Lastname = contact.Lastname });

            return CreateStatus.Success;
        }

        /// <summary>
        /// Get a contact by id
        /// </summary>
        /// <param name="id">The searched contact id</param>
        /// <returns>The contact associated to id or null if not found</returns>
        public async Task<Contact?> GetByIdAsync(int id)
        {
            Contact? contact = null;

            Data.Entities.Common.Contact? entityContact = await _repository.GetByIdAsync(id);

            if (entityContact != null)
                contact = new() { Id = entityContact.Id, Firstname = entityContact.Firstname, Lastname = entityContact.Lastname };

            return contact;
        }

        /// <summary>
        /// Get all contacts
        /// </summary>
        /// <returns>A contact list</returns>
        public async Task<List<Contact>> GetAllContactsAsync()
        {
            List<Data.Entities.Common.Contact> contacts = await _repository.GetAllAsync();

            return contacts.Select(c => new Contact { Id = c.Id, Firstname = c.Firstname, Lastname = c.Lastname }).ToList();
        }

        /// <summary>
        /// Update a contact
        /// </summary>
        /// <param name="contact">The contact to update</param>
        /// <returns></returns>
        public async Task<UpdateStatus> Update(Contact contact)
        {
            // On contrôle que le contact modifié n'existe pas déjà
            Data.Entities.Common.Contact? contactAlreadyExists = await _repository.GetByFirstnameAndLastnameAsync(contact.Firstname, contact.Lastname);
            if (contactAlreadyExists != null)
                return UpdateStatus.AlreadyExists;

            Data.Entities.Common.Contact? entityContact = await _repository.GetByIdAsync(contact.Id);

            if (entityContact != null)
            {
                entityContact.Firstname = contact.Firstname;
                entityContact.Lastname = contact.Lastname;

                await _repository.Update(entityContact);
            }

            return UpdateStatus.Success;
        }

        /// <summary>
        /// Delete a contact
        /// </summary>
        /// <param name="contact">The contact to delete</param>
        /// <returns></returns>
        public async Task Delete(Contact contact)
        {
            Data.Entities.Common.Contact? entityContact = await _repository.GetByIdAsync(contact.Id);

            if (entityContact != null)
                await _repository.Delete(entityContact);
        }
    }
}
