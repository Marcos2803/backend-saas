using Microsoft.EntityFrameworkCore;

namespace fourfit.Domain.Entities
{
    [Keyless]
    public class ClienteSistemaResultadoDashboards
    {
        public int ClientesAtivos { get; set; }
        public int ClientesInativos { get; set; }
        public int TotalClientes { get; set; }
    }
}
