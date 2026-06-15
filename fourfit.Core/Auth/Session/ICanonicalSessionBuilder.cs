using fourfit.Core.Auth.Contracts;
using fourfit.Domain.Auth.Session;

namespace fourfit.Core.Auth.Session
{
    public interface ICanonicalSessionBuilder
    {
        CanonicalSessionEnvelopeDto BuildFromMembership(MembershipSnapshotDto membership);
        CanonicalSessionEnvelopeDto BuildFromCurrentSession(CurrentSessionContext currentSession);
    }
}
