namespace fourfit.Domain.Enumerables
{
    public enum PartnerOperationDecisionType
    {
        Unknown = 0,
        Applied = 1,
        Blocked = 2,
        IgnoredIdempotent = 3,
        IgnoredConfiguration = 4,
        IgnoredNotMapped = 5,
        Evaluated = 6,
        TechnicalFailure = 7
    }
}
