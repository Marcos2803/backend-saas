
using fourfit.Infra.Data.Contexto;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace gestao.EpiData.Factory
{
    public class Factory : IDesignTimeDbContextFactory<DataContexto>
    {
        public DataContexto CreateDbContext(string[] args)
        {
            var connectionstring = "Data Source=localhost,1433;Initial Catalog=DbFourFit;User ID=sa;Password=@Lab12366;TrustServerCertificate=True;Encrypt=False";
           // var connectionstring = "Data Source=31.97.31.198,1401;Initial Catalog=DbFourFit;User ID=sa;Password=Lab@2025;TrustServerCertificate=True";
            var optionBulder = new DbContextOptionsBuilder<DataContexto>();
            optionBulder.UseSqlServer(connectionstring);
            return new DataContexto(optionBulder.Options);
        }
    }
}
