using Microsoft.EntityFrameworkCore.Migrations;

namespace Produtos.Migrations.Seeder
{
    public class StartSeeder : ISeeder
    {
        public void Seed(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@$"
                INSERT INTO category (name, uid) VALUES
                ('Eletrônicos', '{Guid.NewGuid()}'),
                ('Roupas', '{Guid.NewGuid()}'),
                ('Alimentos', '{Guid.NewGuid()}'),
                ('Móveis', '{Guid.NewGuid()}'),
                ('Beleza e Cuidados Pessoais', '{Guid.NewGuid()}'),
                ('Esportes e Lazer', '{Guid.NewGuid()}'),
                ('Livros e Papelaria', '{Guid.NewGuid()}'),
                ('Brinquedos', '{Guid.NewGuid()}');
            ");
        }
    }
}
