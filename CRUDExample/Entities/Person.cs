using System;
namespace Entities
{
    public class Person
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
    }
}
