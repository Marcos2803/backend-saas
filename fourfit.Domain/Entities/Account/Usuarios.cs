
using Microsoft.AspNetCore.Identity;

namespace fourfit.Domain.Entities.Account
{
    public class Usuarios: IdentityUser
    {
        public DateTime DataCadastro { get; set; }
        public string? PrimeiroNome { get; set; }
        public string? UltimoNome { get;set; }
        public int TipoContaId { get; set; }
        public int? EmpresaId { get; set; }
        public int? EstabelecimentoId { get; set; }
        public bool isDeletado { get; set; }
        public TipoConta? TipoConta { get; set; }
        public ICollection<Profiles>? Profiles {get; set; } 
        public int? GenerosId { get; set; }
        public Generos? Generos { get; set; }

        public ICollection<ClienteSistemaUsuarios>? ClienteSistemaUsuarios { get; set; }
        public ICollection<UsuarioEstabelecimento>? UsuarioEstabelecimentos { get; set; }
        public ICollection<TipoUsuario>? TipoUsuario { get; set; }
        public Empresas? Empresas { get; set; }
        public Funcionarios? Funcionarios { get; set; }
        public ClientesAcademia? ClientesAcademia { get; set; }
    }
}
