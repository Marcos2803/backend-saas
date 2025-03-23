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
            //DEV
            optionsBuilder.UseSqlServer("Data Source=172.21.169.36,1401; Initial Catalog=DbAlcateiaBarbearias; User ID=sa;Password=@Lab2025;Trust Server Certificate=True");
            //PROD
            //optionsBuilder.UseSqlServer("Data Source=hd2.nspmanaged.com,1435;Initial Catalog=DbAlcateiaBarbearia;User ID=DbAlcateiaBarbearia;Password=@LemosAlcateia2025;Trust Server Certificate=True");

            return new DataContexto(optionsBuilder.Options);
        }
    }
}
