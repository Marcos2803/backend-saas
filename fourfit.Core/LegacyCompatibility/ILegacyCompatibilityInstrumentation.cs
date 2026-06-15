namespace fourfit.Core.LegacyCompatibility
{
    public interface ILegacyCompatibilityInstrumentation
    {
        void TrackAlunoContratoFallbackUsed(
            long clienteAcademiaId,
            int empresaId,
            int estabelecimentoId,
            long? planoAlunoId,
            string? fonteContrato);

        void TrackAlunoContratoFallbackSuppressed(
            long clienteAcademiaId,
            int empresaId,
            int estabelecimentoId,
            long? planoAlunoId);

        void TrackPlanoAlunoCurrentPlanRead(
            bool enabled,
            bool selfService,
            string? userId,
            string? email,
            int? activeEmpresaId,
            int? activeEstabelecimentoId);

        void TrackPlanoAlunoStatusUpdate(
            long planoAlunoId,
            string? statusPlano,
            bool? congelado,
            string? userId,
            int? activeEmpresaId,
            int? activeEstabelecimentoId);

        void TrackHistoricoPlanoAlunoWrite(long planoAlunoId, string acao, bool enabled);

        void TrackFinanceiroBridgeByPlanoAluno(bool enabled, IReadOnlyCollection<long> contaReceberIds);
    }
}
