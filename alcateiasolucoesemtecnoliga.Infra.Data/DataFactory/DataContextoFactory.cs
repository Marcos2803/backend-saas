using alcateiasolucoesemtecnoliga.Infra.Data.Contexto;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace alcateiasolucoesemtecnoliga.Infra.Data.DataFactory
{
    public class DataContextoFactory : IDesignTimeDbContextFactory<DataContexto>
    {
        public DataContexto CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<DataContexto>();
            optionsBuilder.UseSqlServer("Data Source=localhost,1401; Initial Catalog=DbAlcateiaBarbearia; User ID=sa;Password=@Lab2024;Trust Server Certificate=True");

            return new DataContexto(optionsBuilder.Options);
        }
    }
}
