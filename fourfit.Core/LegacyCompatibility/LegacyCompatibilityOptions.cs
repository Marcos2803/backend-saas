namespace fourfit.Core.LegacyCompatibility
{
    public sealed class LegacyCompatibilityOptions
    {
        public const string SectionName = "LegacyCompatibility";
        public const string AlunoContratoReadFallbackEnabledKey = SectionName + ":AlunoContratoReadFallbackEnabled";
        public const string PlanoAlunoCurrentPlanReadEnabledKey = SectionName + ":PlanoAlunoCurrentPlanReadEnabled";
        public const string HistoricoPlanoAlunoWriteEnabledKey = SectionName + ":HistoricoPlanoAlunoWriteEnabled";
        public const string FinanceiroBridgeByPlanoAlunoEnabledKey = SectionName + ":FinanceiroBridgeByPlanoAlunoEnabled";

        public bool AlunoContratoReadFallbackEnabled { get; set; } = true;
        public bool PlanoAlunoCurrentPlanReadEnabled { get; set; } = true;
        public bool HistoricoPlanoAlunoWriteEnabled { get; set; } = true;
        public bool FinanceiroBridgeByPlanoAlunoEnabled { get; set; } = true;
    }
}
