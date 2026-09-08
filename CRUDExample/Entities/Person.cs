using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace Entities
{
    public class Person
    {
        [Key]
        public Guid PersonID { get; set; }
        [StringLength(50)]
        public string? PersonName { get; set; }
        [StringLength(50)]
        public string? Email { get; set; }
        [StringLength(50)]
        public DateTime? DateOfBirth { get; set; }
        [StringLength(50)]
        public string? Gender { get; set; }
        [StringLength(100)] 
        public string? Address { get; set; }
        public Guid? CountryID { get; set; }
        public bool ReceiveNewsLetters { get; set; }
        [StringLength(50)]
        public string? TIN { get; set; }
        [ForeignKey("CountryID")]
        public virtual Country? Country { get; set; }
    }
}
