using Entities;
using ServiceContract.Enums;
using System;
using System.ComponentModel.DataAnnotations;

namespace ServiceContract.DTO
{
    public class PersonAddRequest
    {
        [Required(ErrorMessage = "Person Name can't be blank")]
        public string? PersonName { get; set; }

        [Required(ErrorMessage = "Email can't be blank")]
        [EmailAddress(ErrorMessage = "Email value should be a valid email")]
        public string? Email { get; set; }

        public string? PhoneNumber { get; set; }
        public DateTime? DateofBirth { get; set; }
        public GenderOptions? Gender { get; set; }
        public string? Address { get; set; }
        public Guid CountryId { get; set; }
        public bool ReceiveNewsLetter { get; set; }

        public Person ToAddPersonRequest()
        {
            Person person = new Person()
            {
                PersonName = PersonName,
                Email = Email,
                PhoneNumber = PhoneNumber,
                DateOfBirth = DateofBirth,
                Gender = Gender.ToString(),
                Address = Address,
                CountryID = CountryId,
                ReceiveNewsLetters = ReceiveNewsLetter,
            };
            return person;
        }
    }
}
