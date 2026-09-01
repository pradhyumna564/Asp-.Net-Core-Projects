using Entities;
using ServiceContract.Enums;
using System;

namespace ServiceContract.DTO
{
    public class PersonResponse
    {
        public Guid PersonID { get; set; }
        public string? PersonName { get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public DateTime? DateofBirth { get; set; }
        public string? Gender { get; set; }
        public string? Address { get; set; }
        public Guid CountryId { get; set; }
        public bool ReceiveNewsLetter { get; set; }
        public double? Age { get; set; }
        public string? Country { get; set; }

        public override bool Equals(object? obj)
        {
            if (obj == null) return false;

            if (obj.GetType() != typeof(PersonResponse)) return false;

            PersonResponse person = (PersonResponse)obj;
            return PersonID == person.PersonID &&
                   PersonName == person.PersonName &&
                   Email == person.Email &&
                   PhoneNumber == person.PhoneNumber &&
                   DateofBirth == person.DateofBirth &&
                   Gender == person.Gender &&
                   Address == person.Address &&
                   CountryId == person.CountryId &&
                   ReceiveNewsLetter == person.ReceiveNewsLetter;
        }

        public override int GetHashCode()
        {
            return base.GetHashCode();
        }

        public override string ToString()
        {
            return $"Person ID: {PersonID}, Person Name: {PersonName}, Email: {Email}, Date of Birth: {DateofBirth?.ToString("dd MMM yyyy")}, Gender: {Gender}, Country ID: {CountryId}, Country: {Country}, Address: {Address}, Receive News Letters: {ReceiveNewsLetter}";
        }

        public PersonUpdateRequest ToPersonUpdateRequest()
        {
            return new PersonUpdateRequest() { PersonID = PersonID, PersonName = PersonName, Email = Email, DateOfBirth = DateofBirth, Gender = (GenderOptions)Enum.Parse(typeof(GenderOptions), Gender, true), Address = Address, CountryId = CountryId, ReceiveNewsLetter = ReceiveNewsLetter };
        }
    }

    public static class PersonReponseExtensions
    {
        public static PersonResponse ToPersonResponse(this Person person)
        {
            return new PersonResponse
            {
                PersonID = person.PersonID,
                PersonName = person.PersonName,
                Email = person.Email,
                PhoneNumber = person.PhoneNumber,
                DateofBirth = person.DateOfBirth,
                Gender = person.Gender,
                Address = person.Address,
                CountryId = person.CountryID,
                ReceiveNewsLetter = person.ReceiveNewsLetters,
                Age = person.DateOfBirth.HasValue?(DateTime.Now-person.DateOfBirth.Value).TotalDays / 365.25 : null
            };
        }
    }
}