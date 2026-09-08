using System;
using Entities;
using ServiceContract.DTO;
using ServiceContract.Enums;

namespace ServiceContract
{
    public interface IPersonService
    {
        public Task<PersonResponse> AddPerson(PersonAddRequest? request);
        public Task<List<PersonResponse>> GetAllPersons();
        public Task<PersonResponse?> GetPersonById(Guid? personId);

        /// <summary>
        /// Returns all the persons which matches with the given field
        /// </summary>
        /// <param name="searchBy"> search field for search</param>
        /// <param name="searchString">search string for search</param>
        /// <returns>returns all the matching persons</returns>
        public Task<List<PersonResponse>> GetFilteredPersons(string searchBy, string? searchString);

        /// <summary>
        /// return all the sorted persons
        /// </summary>
        /// <param name="allPersons">list of all perons</param>
        /// <param name="sortby">Name of the property (key), based on which the persons should be sorted</param>
        /// <param name="sortOrder">ASC or DES</param>
        /// <returns>Returns sorted persons as PersonResponse list</returns>
        public Task<List<PersonResponse>> GetSortedPersons(List<PersonResponse> allPersons, string sortBy, SortOrderOptions sortOrder);

        /// <summary>
        /// Updates the specified person details based on the given person ID
        /// </summary>
        /// <param name="personUpdateRequest">Person details to update, including person id</param>
        /// <returns>Returns the person response object after updation</returns>
        public Task<PersonResponse> UpdatePerson(PersonUpdateRequest? personUpdateRequest);


        /// <summary>
        /// Delete the person data based on person id
        /// </summary>
        /// <param name="personID"> delete based on personid</param>
        /// <returns>returns true if found or false id personid is not found</returns>
        public Task<bool> DeletePerson(Guid? personID);

        public Task<MemoryStream> GetPersonsCSV();

        public Task<MemoryStream> GetPersonsExcel();
    }
}
