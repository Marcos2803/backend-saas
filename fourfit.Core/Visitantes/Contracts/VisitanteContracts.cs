namespace fourfit.Core.Visitantes.Contracts
{
    public sealed class ListarVisitantesQuery
    {
        public string? Search { get; init; }
        public string? Status { get; init; }
    }

    public sealed class CadastrarVisitanteCommand
    {
        public string? Nome { get; init; }
        public string? Telefone { get; init; }
        public string? Email { get; init; }
        public string? Documento { get; init; }
        public string? Origem { get; init; }
        public int ResponsavelComercialId { get; init; }
        public string? Observacao { get; init; }
    }

    public sealed class ValidarDuplicidadeVisitanteCommand
    {
        public string? Telefone { get; init; }
        public string? Email { get; init; }
        public string? Documento { get; init; }
        public long? IgnoreVisitanteId { get; init; }
    }

    public sealed class AtualizarVisitanteStatusCommand
    {
        public string? Status { get; init; }
        public string? Observacao { get; init; }
    }

    public sealed class ConfigurarLinkPublicoVisitanteCommand
    {
        public string? OrigemPadrao { get; init; }
        public int ResponsavelComercialId { get; init; }
        public bool RegenerarToken { get; init; }
    }

    public sealed class CadastrarVisitantePublicoCommand
    {
        public string? Nome { get; init; }
        public string? Telefone { get; init; }
        public string? Email { get; init; }
        public string? Observacao { get; init; }
    }

    public sealed class VisitanteDto
    {
        public long Id { get; init; }
        public string Nome { get; init; } = string.Empty;
        public string Telefone { get; init; } = string.Empty;
        public string? Email { get; init; }
        public string? Documento { get; init; }
        public int EmpresaId { get; init; }
        public int EstabelecimentoId { get; init; }
        public string Origem { get; init; } = string.Empty;
        public int ResponsavelComercialId { get; init; }
        public string? ResponsavelComercialNome { get; init; }
        public string? Observacao { get; init; }
        public string Status { get; init; } = string.Empty;
        public string CanalCaptacao { get; init; } = string.Empty;
        public string? UserId { get; init; }
        public long? ClienteAcademiaId { get; init; }
        public long? PlanoAlunoId { get; init; }
        public DateTime DataCriacao { get; init; }
        public DateTime? DataAtualizacao { get; init; }
        public DateTime? DataConversao { get; init; }
    }

    public sealed class VisitanteDuplicidadeResultadoDto
    {
        public bool PossuiDuplicidade { get; init; }
        public IReadOnlyCollection<VisitanteDuplicidadeItemDto> Itens { get; init; } =
            Array.Empty<VisitanteDuplicidadeItemDto>();
    }

    public sealed class VisitanteLinkPublicoDto
    {
        public long Id { get; init; }
        public string Token { get; init; } = string.Empty;
        public int EmpresaId { get; init; }
        public int EstabelecimentoId { get; init; }
        public int ResponsavelComercialId { get; init; }
        public string? ResponsavelComercialNome { get; init; }
        public string OrigemPadrao { get; init; } = string.Empty;
        public bool Ativo { get; init; }
        public DateTime DataCriacao { get; init; }
        public DateTime? DataAtualizacao { get; init; }
    }

    public sealed class VisitanteFormularioPublicoDto
    {
        public string Token { get; init; } = string.Empty;
        public string EmpresaNome { get; init; } = string.Empty;
        public string EstabelecimentoNome { get; init; } = string.Empty;
        public string Origem { get; init; } = string.Empty;
        public string? ResponsavelComercialNome { get; init; }
        public bool Ativo { get; init; }
    }

    public sealed class VisitanteCaptacaoPublicaDto
    {
        public long VisitanteId { get; init; }
        public string Nome { get; init; } = string.Empty;
        public string Status { get; init; } = string.Empty;
        public string CanalCaptacao { get; init; } = string.Empty;
        public DateTime DataCriacao { get; init; }
    }

    public sealed class VisitanteDuplicidadeItemDto
    {
        public string TipoCadastro { get; init; } = string.Empty;
        public long? VisitanteId { get; init; }
        public long? ClienteAcademiaId { get; init; }
        public string Nome { get; init; } = string.Empty;
        public string? Telefone { get; init; }
        public string? Email { get; init; }
        public string? Documento { get; init; }
        public int EstabelecimentoId { get; init; }
        public string Situacao { get; init; } = string.Empty;
        public DateTime DataCadastro { get; init; }
    }
}
