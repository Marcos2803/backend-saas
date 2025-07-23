 using alcateiasolucoesemtecnoliga.Infra.Data.Contexto;
using alcateiasolucoesemtecnologia.Domain.Entities;
using alcateiasolucoesemtecnologia.Domain.Intefaces;
using alcateiasolucoesemtecnologia.Repositories.Repository.Base;
using Microsoft.EntityFrameworkCore;

namespace alcateiasolucoesemtecnologia.Repositories.Repository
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
                .Where(x=>x.ClienteBarbeariaId == ClienteId 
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
