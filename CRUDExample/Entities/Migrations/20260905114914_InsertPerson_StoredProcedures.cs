using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Entities.Migrations
{
    /// <inheritdoc />
    public partial class InsertPerson_StoredProcedures : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {

            string sp_InsertPersons = @"
                CREATE PROCEDURE [dbo].[InsertPerson]
                (@PersonID uniqueidentifier, @PersonName nvarchar(50), @Email nvarchar(50), @DateOfBirth datetime, @Gender nvarchar(50), @Address nvarchar(100), @CountryID uniqueidentifier, @ReceiveNewsLetters bit)
                AS
                BEGIN
                    INSERT INTO [dbo].[Persons](PersonID, PersonName, Email, DateOfBirth, Gender, Address, CountryID, ReceiveNewsLetters)
                    VALUES (@PersonID, @PersonName, @Email, @DateOfBirth, @Gender, @Address, @CountryID, @ReceiveNewsLetters);
                END";
            migrationBuilder.Sql(sp_InsertPersons);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            string sp_DropInsertPerson = @"
                DROP PROCEDURE IF EXISTS [dbo].[InsertPerson];";
            migrationBuilder.Sql(sp_DropInsertPerson);
        }
    }
}
