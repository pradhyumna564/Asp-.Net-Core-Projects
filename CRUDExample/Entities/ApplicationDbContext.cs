using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace Entities
{
    public class ApplicationDbContext : DbContext
    {
        public DbSet<Country> Countries { get; set; }
        public DbSet<Person> Persons { get; set; }

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Country>().ToTable("Countries");
            modelBuilder.Entity<Person>().ToTable("Persons");

            var countriesJson = File.ReadAllText("countries.json");
            var countries = JsonSerializer.Deserialize<List<Country>>(countriesJson);

            foreach (var country in countries)
            {
                modelBuilder.Entity<Country>().HasData(country);
            }

            var personsJson = File.ReadAllText("persons.json");
            var persons = JsonSerializer.Deserialize<List<Person>>(personsJson);
            foreach (var person in persons)
            {
                modelBuilder.Entity<Person>().HasData(person);
            }

            modelBuilder.Entity<Person>().Property(p => p.TIN).HasColumnName("TaxIdentificationNumber")
                                                        .HasColumnType("varchar(50)").HasDefaultValue("ABC12345");

            modelBuilder.Entity<Person>().ToTable(t=>t.HasCheckConstraint("CHK_TIN", "len([TaxIdentificationNumber]) = 8"));
        }

        public List<Person> sp_GetAllPersons()
        {
            return Persons.FromSqlRaw("EXECUTE dbo.GetAllPersons").ToList();
        }

        public int sp_InsertPerson(Person person)
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@PersonID", person.PersonID),
                new SqlParameter("@PersonName", person.PersonName),
                new SqlParameter("@Email", person.Email),
                new SqlParameter("@DateOfBirth", person.DateOfBirth),
                new SqlParameter("@Gender", person.Gender),
                new SqlParameter("@Address", person.Address),
                new SqlParameter("@CountryID", person.CountryID),
                new SqlParameter("@ReceiveNewsLetters", person.ReceiveNewsLetters)
            };

            return Database.ExecuteSqlRaw("EXECUTE [dbo].[InsertPerson] @PersonID, @PersonName, @Email, @DateOfBirth, @Gender, @Address, @CountryID, @ReceiveNewsLetters", parameters);
        }
    }
}
