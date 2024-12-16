using alcateiasolucoesemtecnoliga.Infra.Data.Contexto;
using alcateiasolucoesemtecnologia.Domain.Entities.Account;
using alcateiasolucoesemtecnologia.Domain.Intefaces;
using alcateirasolucoesemtecnlogia.HangFire.Interfaces;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace alcateirasolucoesemtecnlogia.HangFire.Servicos
{
    public class TipoContaServices : ITipoContaServices
    {
        private readonly DataContexto _dataContexto;

        public TipoContaServices(DataContexto dataContexto)
        {
            _dataContexto = dataContexto;
        }
        public async Task<IEnumerable<TipoConta>> BuscarTipoConta()
        {
            try
            {
                var resultado = await _dataContexto.TipoConta.ToListAsync();
                if (resultado != null)
                {
                    // Lógica adicional, se necessário
                    return resultado;
                }
                else
                {
                    return Enumerable.Empty<TipoConta>();
                }
            }
            catch (Exception ex)
            {

                Console.WriteLine($"Erro ao buscar mensalidades vencidas: {ex.Message}");
                throw;
            }
        }
    }
}
