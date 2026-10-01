using Entities;
using System.Linq.Expressions;

namespace RepositaryContracts
{
    public interface IPersonRepositary
    {
        /// <summary>
        ///     Gets all countries from the data source.
        /// </summary>
        /// <param name="country"></param>
        /// <returns>country</returns>
        Task<Person> AddPerson(Person person);

        /// <summary>
        ///    Gets all countries from the data source.
        /// </summary>
        /// <returns>List of countries</returns>
        public Task<List<Person>> GetAllPersons();

        /// <summary>
        ///   Gets a country by its ID from the data source.
        /// </summary>
        /// <param name="countryID"></param>
        /// <returns>Country or null if not found</returns>
        Task<Person?> GetPersonByPersonID(Guid? countryID);


        /// <summary>
        /// Returns all person objects based on the given expression
        /// </summary>
        /// <param name="predicate">LINQ expression to check</param>
        /// <returns>All matching persons with given condition</returns>
        Task<List<Person>> GetFilteredPersons(Expression<Func<Person, bool>> predicate);


        /// <summary>
        /// Deletes a person object based on the person id
        /// </summary>
        /// <param name="personID">Person ID (guid) to search</param>
        /// <returns>Returns true, if the deletion is successful; otherwise false</returns>
        Task<bool> DeletePersonByPersonID(Guid personID);


        /// <summary>
        /// Updates a person object (person name and other details) based on the given person id
        /// </summary>
        /// <param name="person">Person object to update</param>
        /// <returns>Returns the updated person object</returns>
        Task<Person> UpdatePerson(Person person);

    }
}
