using Microsoft.EntityFrameworkCore.Migrations;

namespace Produtos.Migrations.Seeder
{
    public interface ISeeder
    {
        public void Seed(MigrationBuilder migrationBuilder);
    }
}
