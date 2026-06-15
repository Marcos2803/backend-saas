
using fourfit.Domain.Entities.Account;
using fourfit.HangFire.Interfaces;
using fourfit.Infra.Data.Contexto;
using Microsoft.EntityFrameworkCore;

namespace fourfit.HangFire.Servicos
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
