using Hangfire.Annotations;
using Hangfire.Dashboard;

namespace alcateirasolucoesemtecnlogia.HangFire.Filter
{
    public class HangfireAuthorizationFilter : IDashboardAuthorizationFilter
    {
        public bool Authorize([NotNull] DashboardContext context)
        {
            throw new NotImplementedException();
        }
    }
}
