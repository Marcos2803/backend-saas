namespace fourfit.Domain.Auth.Session
{
    public interface ICurrentSessionContextAccessor
    {
        CurrentSessionContext GetCurrent();
    }
}
