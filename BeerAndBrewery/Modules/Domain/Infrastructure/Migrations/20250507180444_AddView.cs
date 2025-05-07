using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BeerAndBrewery.Modules.Domain.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddView : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                CREATE VIEW OldBrewers AS
                SELECT * FROM Brewer b WHERE b.Age > 60 
                AND EXISTS ( SELECT 1 FROM HeadBrewer h WHERE h.PersonId = b.PersonId )
                WITH CHECK OPTION;
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP VIEW OldBrewers");
        }
    }
}
