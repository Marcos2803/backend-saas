using fourfit.Domain.Entities.Account;
using fourfit.Domain.Enumerables;

namespace fourfit.Domain.Entities
{
    public class Visitante
    {
        public long Id { get; set; }
        public string Nome { get; private set; } = string.Empty;
        public string Telefone { get; private set; } = string.Empty;
        public string? Email { get; private set; }
        public string? Documento { get; private set; }
        public int EmpresaId { get; private set; }
        public Empresas? Empresa { get; set; }
        public int EstabelecimentoId { get; private set; }
        public Estabelecimentos? Estabelecimento { get; set; }
        public string Origem { get; private set; } = string.Empty;
        public int ResponsavelComercialId { get; private set; }
        public Funcionarios? ResponsavelComercial { get; set; }
        public string? Observacao { get; private set; }
        public VisitanteStatusEnum Status { get; private set; }
        public VisitanteCanalCaptacaoEnum CanalCaptacao { get; private set; }
        public string TelefoneNormalizado { get; private set; } = string.Empty;
        public string? EmailNormalizado { get; private set; }
        public string? DocumentoNormalizado { get; private set; }
        public string? UserId { get; private set; }
        public Usuarios? Usuario { get; set; }
        public long? ClienteAcademiaId { get; private set; }
        public ClientesAcademia? ClienteAcademia { get; set; }
        public long? PlanoAlunoId { get; private set; }
        public PlanoAluno? PlanoAluno { get; set; }
        public DateTime DataCriacao { get; private set; }
        public DateTime? DataAtualizacao { get; private set; }
        public DateTime? DataConversao { get; private set; }

        public void RegistrarCaptacao(
            string? nome,
            string? telefone,
            string? email,
            string? documento,
            int empresaId,
            int estabelecimentoId,
            string? origem,
            int responsavelComercialId,
            string? observacao,
            VisitanteCanalCaptacaoEnum canalCaptacao,
            string telefoneNormalizado,
            string? emailNormalizado,
            string? documentoNormalizado)
        {
            Nome = nome?.Trim() ?? string.Empty;
            Telefone = telefone?.Trim() ?? string.Empty;
            Email = string.IsNullOrWhiteSpace(email) ? null : email.Trim();
            Documento = string.IsNullOrWhiteSpace(documento) ? null : documento.Trim();
            EmpresaId = empresaId;
            EstabelecimentoId = estabelecimentoId;
            Origem = origem?.Trim() ?? string.Empty;
            ResponsavelComercialId = responsavelComercialId;
            Observacao = string.IsNullOrWhiteSpace(observacao) ? null : observacao.Trim();
            Status = VisitanteStatusEnum.Novo;
            CanalCaptacao = canalCaptacao;
            TelefoneNormalizado = telefoneNormalizado;
            EmailNormalizado = emailNormalizado;
            DocumentoNormalizado = documentoNormalizado;
            DataCriacao = DateTime.Now;
            DataAtualizacao = null;
            DataConversao = null;
        }

        public void AtualizarStatus(VisitanteStatusEnum status)
        {
            Status = status;
            DataAtualizacao = DateTime.Now;

            if (status == VisitanteStatusEnum.Convertido && !DataConversao.HasValue)
                DataConversao = DateTime.Now;
        }

        public void AtualizarObservacao(string? observacao)
        {
            Observacao = string.IsNullOrWhiteSpace(observacao) ? null : observacao.Trim();
            DataAtualizacao = DateTime.Now;
        }

        public void DefinirUsuario(string? userId)
        {
            UserId = string.IsNullOrWhiteSpace(userId) ? null : userId.Trim();
            DataAtualizacao = DateTime.Now;
        }

        public void AtualizarEmail(string? email, string? emailNormalizado)
        {
            Email = string.IsNullOrWhiteSpace(email) ? null : email.Trim();
            EmailNormalizado = string.IsNullOrWhiteSpace(emailNormalizado) ? null : emailNormalizado.Trim();
            DataAtualizacao = DateTime.Now;
        }

        public void VincularConversao(long clienteAcademiaId, long planoAlunoId, string? userId = null)
        {
            ClienteAcademiaId = clienteAcademiaId;
            PlanoAlunoId = planoAlunoId;

            if (!string.IsNullOrWhiteSpace(userId))
                UserId = userId.Trim();

            Status = VisitanteStatusEnum.Convertido;
            DataConversao = DateTime.Now;
            DataAtualizacao = DateTime.Now;
        }
    }
}
