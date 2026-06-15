
using fourfit.Domain.Entities;
using fourfit.Domain.Intefaces;
using fourfit.Infra.Data.Contexto;
using fourfit.Repositories.Repository.Base;
using Microsoft.EntityFrameworkCore;

namespace fourfit.Repositories.Repository
{
    public class AgendamentosRepository : BaseRepository<Agendamentos>, IAgendamentosRepository
    {
        private readonly DataContexto _dataContexto;

        public AgendamentosRepository(DataContexto dataContexto) : base(dataContexto)
        {
            _dataContexto = dataContexto;
        }

        public async Task<IEnumerable<Agendamentos>> GetStatus(int ClienteId, int statusId)
        {
           var resultado = await _dataContexto.Set<Agendamentos>()
                .Where(x=>x.ClienteAcademiaId == ClienteId 
                &&  x.StatusId == statusId).ToListAsync();
            if (resultado != null && resultado.Any())
            {
                return resultado;
            }
            else
            {
                return Enumerable.Empty<Agendamentos>();

            }
        }
    }
}
