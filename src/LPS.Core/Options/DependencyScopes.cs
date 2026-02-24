namespace LPS.Core.Options
{
    public enum DependencyScopes
    {
        Transient = 0,
        Request,
        Thread,
        Singleton
    }
}
