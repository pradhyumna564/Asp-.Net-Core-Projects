using Entities;
using Microsoft.EntityFrameworkCore;
using Repositaries;
using RepositaryContracts;
using Reppositary;
using ServiceContract;
using ServiceContract.DTO;
using ServiceContract.Enums;
using Services;
using System;
using System.Collections.Generic;
using Xunit;
using Xunit.Abstractions;

namespace CRUDTests
{
    public class PersonServiceTests
    {
        public IPersonService _personService;
        public ICountriesService _countriesService;
        public ITestOutputHelper _testOutputHelper;

        public PersonServiceTests(ITestOutputHelper testOutputHelper)
        {
            var dbContext = new ApplicationDbContext(new DbContextOptionsBuilder<ApplicationDbContext>().Options);
            ICountriesRepositary repository = new CountriesRepositary(dbContext);  // Create repository first
            _countriesService = new CountriesService(repository);  // Pass repository to service

            IPersonRepositary personRepository = new PersonRepositary(dbContext);
            _personService = new PersonService(personRepository, _countriesService);
            _testOutputHelper = testOutputHelper;
        }

        async Task<List<PersonResponse>> AddPersonDetails()
        {
            CountryAddRequest? _countryAddRequest1 = new CountryAddRequest() { CountryName = "India" };
            CountryAddRequest? _countryAddRequest2 = new CountryAddRequest() { CountryName = "Japan" };

            CountryResponse country_response_1 = await _countriesService.AddCountry(_countryAddRequest1);
            CountryResponse country_response_2 = await _countriesService.AddCountry(_countryAddRequest2);

            PersonAddRequest person_request_1 = new PersonAddRequest() { PersonName = "Smith", Email = "smith@example.com", Gender = GenderOptions.Male, Address = "address of smith", CountryID = country_response_1.CountryID, DateOfBirth = DateTime.Parse("2002-05-06"), ReceiveNewsLetters = true };

            PersonAddRequest person_request_2 = new PersonAddRequest() { PersonName = "Mary", Email = "mary@example.com", Gender = GenderOptions.Female, Address = "address of mary", CountryID = country_response_2.CountryID, DateOfBirth = DateTime.Parse("2000-02-02"), ReceiveNewsLetters = false };

            PersonAddRequest person_request_3 = new PersonAddRequest() { PersonName = "Rahman", Email = "rahman@example.com", Gender = GenderOptions.Male, Address = "address of rahman", CountryID = country_response_2.CountryID, DateOfBirth = DateTime.Parse("1999-03-03"), ReceiveNewsLetters = true };

            List<PersonAddRequest> person_requests = new List<PersonAddRequest>() { person_request_1, person_request_2, person_request_3 };

            List<PersonResponse> person_response_list_from_add = new List<PersonResponse>();

            foreach (var personrequest in person_requests)
            {
                person_response_list_from_add.Add(await     _personService.AddPerson(personrequest));
            }

            return person_response_list_from_add;
        }

        //1. check person is null
        //2. check person name is null
        //3. proper person details

        [Fact]
        public async Task AddPerson_IsNull()
        {
            PersonAddRequest? personAddRequest = null;
            await Assert.ThrowsAsync<ArgumentNullException>(async() =>
            {
                //Act
                await _personService.AddPerson(personAddRequest);
            });
        }

        [Fact]
        public async Task AddPerson_NameIsNull()
        {
            PersonAddRequest? personAddRequest = new PersonAddRequest() { PersonName = null };

            await Assert.ThrowsAsync<ArgumentException>(async () =>
            {
                //Act
                await _personService.AddPerson(personAddRequest);
            });
        }

        [Fact]
        public async Task AddPerson_ProperDetails()
        {
            PersonAddRequest? personAddRequest = new PersonAddRequest()
            {
                PersonName = "John Doe",
                Email = "john.doe@example.com",
                Address = "123 Main St",
                CountryID = new Guid(),
                DateOfBirth = DateTime.Parse("2000-01-01"),
                Gender = GenderOptions.Male,
                ReceiveNewsLetters = true
            };

            PersonResponse person_response_from_add = await _personService.AddPerson(personAddRequest);
            List<PersonResponse> responseList = await _personService.GetAllPersons();

            Assert.True(person_response_from_add.PersonID != Guid.Empty);

            Assert.Contains(person_response_from_add, responseList);
        }

        [Fact]
        public async Task GetPersonById_IsNull()
        {
            Guid? personId = null;
            await Assert.ThrowsAsync<ArgumentNullException>(async () =>
            {
                //Act
                await _personService.GetPersonById(personId);
            });
        }

        [Fact]
        public async Task GetPersonById_ValidId()
        {
            //Arrange
            Guid? personId = Guid.NewGuid();
            PersonResponse? person = await _personService.GetPersonById(personId);
            Assert.Null(person);
        }

        [Fact]
        public async Task GetPersonById_GetWithValidPersonId()
        {
            //Arrange
            PersonAddRequest? addedPerson = new PersonAddRequest()
            {
                PersonName = "Jane Doe",
                Email = "jane.doe@example.com",
                Address = "456 Elm St",
                CountryID = new Guid(),
                DateOfBirth = DateTime.Parse("1995-05-15"),
                Gender = GenderOptions.Female,
                ReceiveNewsLetters = false
            };

            PersonResponse? response = await _personService.AddPerson(addedPerson);
            Guid? personId = response.PersonID;

            PersonResponse? personResponse = await _personService.GetPersonById(personId);
            Assert.NotNull(personResponse);
            Assert.Equal(personId, personResponse.PersonID);
        }

        [Fact]
        public async Task GetAllPerson_AddFewPersons()
        {

            List<PersonResponse> personresponse_from_add = await AddPersonDetails();

            List<PersonResponse> persons_list_from_list_get = await _personService.GetAllPersons();

            foreach (var persons_in_list in personresponse_from_add)
            {
                Assert.Contains(persons_in_list, persons_list_from_list_get);
            }
        }

        [Fact]
        public async Task GetFilteredPersons_EmptySearchText()
        {
            List<PersonResponse> personresponse_list_from_add = await AddPersonDetails();

            List<PersonResponse> persons_list_from_search = await _personService.GetFilteredPersons(nameof(Person.PersonName), "");

            //print persons_list_from_get
            _testOutputHelper.WriteLine("Actual:");
            foreach (PersonResponse person_response_from_get in persons_list_from_search)
            {
                _testOutputHelper.WriteLine(person_response_from_get.ToString());
            }

            foreach (PersonResponse persons_in_list in personresponse_list_from_add)
            {
                Assert.Contains(persons_in_list, persons_list_from_search);
            }
        }

        [Fact]
        public async Task GetFilteredPersons_SearchByPersonName()
        {
            List<PersonResponse> personresponse_list_from_add = await AddPersonDetails();

            List<PersonResponse> persons_list_from_search = await _personService.GetFilteredPersons(nameof(Person.PersonName), "Ra");

            //print persons_list_from_get
            _testOutputHelper.WriteLine("Actual:");
            foreach (PersonResponse person_response_from_get in persons_list_from_search)
            {
                _testOutputHelper.WriteLine(person_response_from_get.ToString());
            }

            foreach (PersonResponse persons_in_list in personresponse_list_from_add)
            {
                if (persons_in_list.PersonName != null)
                {
                    if (persons_in_list.PersonName.Contains("Ra", StringComparison.OrdinalIgnoreCase))
                    {
                        Assert.Contains(persons_in_list, persons_list_from_search);
                    }
                }
            }
        }

        [Fact]
        public async Task GetSortedPerson()
        {
            List<PersonResponse> personresponse_list_from_add = await AddPersonDetails();

            List<PersonResponse> allpersons = await _personService.GetAllPersons();

            List<PersonResponse> persons_list_from_sort = await _personService.GetSortedPersons(allpersons, nameof(Person.PersonName), SortOrderOptions.DESC);

            //print persons_list_from_get
            _testOutputHelper.WriteLine("Actual:");
            foreach (PersonResponse person_response_from_get in persons_list_from_sort)
            {
                _testOutputHelper.WriteLine(person_response_from_get.ToString());
            }

            personresponse_list_from_add = personresponse_list_from_add.OrderByDescending(temp => temp.PersonName).ToList();

            for (int i = 0; i < personresponse_list_from_add.Count; i++)
            {
                Assert.Equal(personresponse_list_from_add[i], persons_list_from_sort[i]);
            }
        }

        [Fact]
        public async Task UpdatePerson_PersonFullDetailsUpdation()
        {
            CountryAddRequest country_add_request = new CountryAddRequest() { CountryName = "UK" };
            CountryResponse country_response_from_add = await _countriesService.AddCountry(country_add_request);

            PersonAddRequest person_add_request = new PersonAddRequest() { PersonName = "John", CountryID = country_response_from_add.CountryID, Address = "Abc road", DateOfBirth = DateTime.Parse("2000-01-01"), Email = "abc@example.com", Gender = GenderOptions.Male, ReceiveNewsLetters = true };

            PersonResponse person_response_from_add = await _personService.AddPerson(person_add_request);

            PersonUpdateRequest personUpdateRequest = person_response_from_add.ToPersonUpdateRequest();
            personUpdateRequest.PersonName = "Virat";
            personUpdateRequest.Email = "Virat@email.com";

            PersonResponse person_response_from_update = await _personService.UpdatePerson(personUpdateRequest);
            PersonResponse? person_response_from_get = await _personService.GetPersonById(personUpdateRequest.PersonID);

            Assert.Equal(person_response_from_update, person_response_from_get);
        }

        [Fact]
        //If you supply an invalid PersonID, it should return false
        public async Task DeletePerson_InvalidPersonID()
        {
            //Act
            bool isDeleted = await _personService.DeletePerson(Guid.NewGuid());

            //Assert
            Assert.False(isDeleted);
        }
    }
}