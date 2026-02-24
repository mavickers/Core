namespace LPS.Core.Interfaces
{
    public interface ILocator<out T> : IFactory<T>, IResolver<T> { }
}
