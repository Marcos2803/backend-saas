using Microsoft.Extensions.Logging;

namespace fourfit.Core.LegacyCompatibility
{
    public sealed class LegacyCompatibilityInstrumentation : ILegacyCompatibilityInstrumentation
    {
        private readonly ILogger<LegacyCompatibilityInstrumentation> _logger;

        public LegacyCompatibilityInstrumentation(ILogger<LegacyCompatibilityInstrumentation> logger)
        {
            _logger = logger;
        }

        public void TrackAlunoContratoFallbackUsed(
            long clienteAcademiaId,
            int empresaId,
            int estabelecimentoId,
            long? planoAlunoId,
            string? fonteContrato)
        {
            _logger.LogInformation(
                "LegacyCompatibility fallback de contrato usado. Flag={Flag} ClienteAcademiaId={ClienteAcademiaId} EmpresaId={EmpresaId} EstabelecimentoId={EstabelecimentoId} PlanoAlunoId={PlanoAlunoId} FonteContrato={FonteContrato}",
                LegacyCompatibilityOptions.AlunoContratoReadFallbackEnabledKey,
                clienteAcademiaId,
                empresaId,
                estabelecimentoId,
                planoAlunoId,
                fonteContrato);
        }

        public void TrackAlunoContratoFallbackSuppressed(
            long clienteAcademiaId,
            int empresaId,
            int estabelecimentoId,
            long? planoAlunoId)
        {
            _logger.LogWarning(
                "LegacyCompatibility fallback de contrato bloqueado por flag OFF. Flag={Flag} ClienteAcademiaId={ClienteAcademiaId} EmpresaId={EmpresaId} EstabelecimentoId={EstabelecimentoId} PlanoAlunoId={PlanoAlunoId}",
                LegacyCompatibilityOptions.AlunoContratoReadFallbackEnabledKey,
                clienteAcademiaId,
                empresaId,
                estabelecimentoId,
                planoAlunoId);
        }

        public void TrackPlanoAlunoCurrentPlanRead(
            bool enabled,
            bool selfService,
            string? userId,
            string? email,
            int? activeEmpresaId,
            int? activeEstabelecimentoId)
        {
            _logger.LogInformation(
                "LegacyCompatibility currentPlan legado acessado. Flag={Flag} Enabled={Enabled} SelfService={SelfService} UserId={UserId} Email={Email} ActiveEmpresaId={ActiveEmpresaId} ActiveEstabelecimentoId={ActiveEstabelecimentoId}",
                LegacyCompatibilityOptions.PlanoAlunoCurrentPlanReadEnabledKey,
                enabled,
                selfService,
                userId,
                email,
                activeEmpresaId,
                activeEstabelecimentoId);
        }

        public void TrackPlanoAlunoStatusUpdate(
            long planoAlunoId,
            string? statusPlano,
            bool? congelado,
            string? userId,
            int? activeEmpresaId,
            int? activeEstabelecimentoId)
        {
            _logger.LogInformation(
                "LegacyCompatibility endpoint legado de atualizacao de status acionado. PlanoAlunoId={PlanoAlunoId} StatusPlano={StatusPlano} Congelado={Congelado} UserId={UserId} ActiveEmpresaId={ActiveEmpresaId} ActiveEstabelecimentoId={ActiveEstabelecimentoId}",
                planoAlunoId,
                statusPlano,
                congelado,
                userId,
                activeEmpresaId,
                activeEstabelecimentoId);
        }

        public void TrackHistoricoPlanoAlunoWrite(long planoAlunoId, string acao, bool enabled)
        {
            if (enabled)
            {
                _logger.LogInformation(
                    "LegacyCompatibility dual-write em HistoricoPlanoAluno executado. Flag={Flag} PlanoAlunoId={PlanoAlunoId} Acao={Acao}",
                    LegacyCompatibilityOptions.HistoricoPlanoAlunoWriteEnabledKey,
                    planoAlunoId,
                    acao);
                return;
            }

            _logger.LogWarning(
                "LegacyCompatibility dual-write em HistoricoPlanoAluno ignorado por flag OFF. Flag={Flag} PlanoAlunoId={PlanoAlunoId} Acao={Acao}",
                LegacyCompatibilityOptions.HistoricoPlanoAlunoWriteEnabledKey,
                planoAlunoId,
                acao);
        }

        public void TrackFinanceiroBridgeByPlanoAluno(bool enabled, IReadOnlyCollection<long> contaReceberIds)
        {
            if (contaReceberIds.Count == 0)
            {
                return;
            }

            var contas = string.Join(",", contaReceberIds.Take(10));
            if (enabled)
            {
                _logger.LogInformation(
                    "LegacyCompatibility ponte financeira por PlanoAluno observada. Flag={Flag} Count={Count} ContaReceberIds={ContaReceberIds}",
                    LegacyCompatibilityOptions.FinanceiroBridgeByPlanoAlunoEnabledKey,
                    contaReceberIds.Count,
                    contas);
                return;
            }

            _logger.LogWarning(
                "LegacyCompatibility ponte financeira por PlanoAluno desligada com titulos residuais. Flag={Flag} Count={Count} ContaReceberIds={ContaReceberIds}",
                LegacyCompatibilityOptions.FinanceiroBridgeByPlanoAlunoEnabledKey,
                contaReceberIds.Count,
                contas);
        }
    }
}
