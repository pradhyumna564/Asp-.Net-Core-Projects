using System;
using System.Collections.Generic;
using Entities;
using ServiceContract;
using ServiceContract.DTO;
using ServiceContract.Enums;
using Services;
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
            _personService = new PersonService(false);
            _countriesService = new CountriesService(false);
            _testOutputHelper = testOutputHelper;
        }

        List<PersonResponse> AddPersonDetails()
        {
            CountryAddRequest? _countryAddRequest1 = new CountryAddRequest() { CountryName = "India" };
            CountryAddRequest? _countryAddRequest2 = new CountryAddRequest() { CountryName = "Japan" };

            CountryResponse country_response_1 = _countriesService.AddCountry(_countryAddRequest1);
            CountryResponse country_response_2 = _countriesService.AddCountry(_countryAddRequest2);

            PersonAddRequest person_request_1 = new PersonAddRequest() { PersonName = "Smith", Email = "smith@example.com", Gender = GenderOptions.Male, Address = "address of smith", CountryId = country_response_1.CountryID, DateofBirth = DateTime.Parse("2002-05-06"), ReceiveNewsLetter = true };

            PersonAddRequest person_request_2 = new PersonAddRequest() { PersonName = "Mary", Email = "mary@example.com", Gender = GenderOptions.Female, Address = "address of mary", CountryId = country_response_2.CountryID, DateofBirth = DateTime.Parse("2000-02-02"), ReceiveNewsLetter = false };

            PersonAddRequest person_request_3 = new PersonAddRequest() { PersonName = "Rahman", Email = "rahman@example.com", Gender = GenderOptions.Male, Address = "address of rahman", CountryId = country_response_2.CountryID, DateofBirth = DateTime.Parse("1999-03-03"), ReceiveNewsLetter = true };

            List<PersonAddRequest> person_requests = new List<PersonAddRequest>() { person_request_1, person_request_2, person_request_3 };

            List<PersonResponse> person_response_list_from_add = new List<PersonResponse>();

            foreach (var personrequest in person_requests)
            {
                person_response_list_from_add.Add(_personService.AddPerson(personrequest));
            }

            return person_response_list_from_add;
        }

        //1. check person is null
        //2. check person name is null
        //3. proper person details

        [Fact]
        public void AddPerson_IsNull()
        {
            PersonAddRequest? personAddRequest = null;
            Assert.Throws<ArgumentNullException>(() =>
            {
                //Act
                _personService.AddPerson(personAddRequest);
            });
        }

        [Fact]
        public void AddPerson_NameIsNull()
        {
            PersonAddRequest? personAddRequest = new PersonAddRequest() { PersonName = null };

            Assert.Throws<ArgumentException>(() =>
            {
                //Act
                _personService.AddPerson(personAddRequest);
            });
        }

        [Fact]
        public void AddPerson_ProperDetails()
        {
            PersonAddRequest? personAddRequest = new PersonAddRequest()
            {
                PersonName = "John Doe",
                Email = "john.doe@example.com",
                Address = "123 Main St",
                CountryId = new Guid(),
                DateofBirth = DateTime.Parse("2000-01-01"),
                Gender = GenderOptions.Male,
                PhoneNumber = "1234567890",
                ReceiveNewsLetter = true
            };

            PersonResponse person_response_from_add = _personService.AddPerson(personAddRequest);
            List<PersonResponse> responseList = _personService.GetAllPersons();

            Assert.True(person_response_from_add.PersonID != Guid.Empty);

            Assert.Contains(person_response_from_add, responseList);
        }

        [Fact]
        public void GetPersonById_IsNull()
        {
            Guid? personId = null;
            Assert.Throws<ArgumentNullException>(() =>
            {
                //Act
                _personService.GetPersonById(personId);
            });
        }

        [Fact]
        public void GetPersonById_ValidId()
        {
            //Arrange
            Guid? personId = Guid.NewGuid();
            PersonResponse? person = _personService.GetPersonById(personId);
            Assert.Null(person);
        }

        [Fact]
        public void GetPersonById_GetWithValidPersonId()
        {
            //Arrange
            PersonAddRequest? addedPerson = new PersonAddRequest()
            {
                PersonName = "Jane Doe",
                Email = "jane.doe@example.com",
                Address = "456 Elm St",
                CountryId = new Guid(),
                DateofBirth = DateTime.Parse("1995-05-15"),
                Gender = GenderOptions.Female,
                PhoneNumber = "0987654321",
                ReceiveNewsLetter = false
            };

            PersonResponse? response = _personService.AddPerson(addedPerson);
            Guid? personId = response.PersonID;

            PersonResponse? personResponse = _personService.GetPersonById(personId);
            Assert.NotNull(personResponse);
            Assert.Equal(personId, personResponse.PersonID);
        }

        [Fact]
        public void GetAllPerson_AddFewPersons()
        {

            List<PersonResponse> personresponse_from_add = AddPersonDetails();

            List<PersonResponse> persons_list_from_list_get = _personService.GetAllPersons();

            foreach (var persons_in_list in personresponse_from_add)
            {
                Assert.Contains(persons_in_list, persons_list_from_list_get);
            }
        }

        [Fact]
        public void GetFilteredPersons_EmptySearchText()
        {
            List<PersonResponse> personresponse_list_from_add = AddPersonDetails();

            List<PersonResponse> persons_list_from_search = _personService.GetFilteredPersons(nameof(Person.PersonName), "");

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
        public void GetFilteredPersons_SearchByPersonName()
        {
            List<PersonResponse> personresponse_list_from_add = AddPersonDetails();

            List<PersonResponse> persons_list_from_search = _personService.GetFilteredPersons(nameof(Person.PersonName), "Ra");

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
        public void GetSortedPerson()
        {
            List<PersonResponse> personresponse_list_from_add = AddPersonDetails();

            List<PersonResponse> allpersons = _personService.GetAllPersons();

            List<PersonResponse> persons_list_from_sort = _personService.GetSortedPersons(allpersons, nameof(Person.PersonName), SortOrderOptions.DESC);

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
        public void UpdatePerson_PersonFullDetailsUpdation()
        {
            CountryAddRequest country_add_request = new CountryAddRequest() { CountryName = "UK" };
            CountryResponse country_response_from_add = _countriesService.AddCountry(country_add_request);

            PersonAddRequest person_add_request = new PersonAddRequest() { PersonName = "John", CountryId = country_response_from_add.CountryID, Address = "Abc road", DateofBirth = DateTime.Parse("2000-01-01"), Email = "abc@example.com", Gender = GenderOptions.Male, ReceiveNewsLetter = true };

            PersonResponse person_response_from_add = _personService.AddPerson(person_add_request);

            PersonUpdateRequest personUpdateRequest = person_response_from_add.ToPersonUpdateRequest();
            personUpdateRequest.PersonName = "Virat";
            personUpdateRequest.Email = "Virat@email.com";

            PersonResponse person_response_from_update = _personService.UpdatePerson(personUpdateRequest);
            PersonResponse? person_response_from_get = _personService.GetPersonById(personUpdateRequest.PersonID);

            Assert.Equal(person_response_from_update, person_response_from_get);
        }

        [Fact]
        //If you supply an invalid PersonID, it should return false
        public void DeletePerson_InvalidPersonID()
        {
            //Act
            bool isDeleted = _personService.DeletePerson(Guid.NewGuid());

            //Assert
            Assert.False(isDeleted);
        }
    }
}