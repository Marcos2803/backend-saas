namespace fourfit.Core.Auth.Contracts
{
    public sealed class MembershipContextPreferenceDto
    {
        public int? ActiveEmpresaId { get; init; }
        public int? ActiveEstabelecimentoId { get; init; }
        public string? ActiveProfile { get; init; }
    }
}
