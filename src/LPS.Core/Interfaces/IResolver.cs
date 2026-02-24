namespace LPS.Core.Interfaces
{
    public interface IResolver<out T>
    {
        public T Resolve();
        public T Resolve(params object[] context);
    }
}
