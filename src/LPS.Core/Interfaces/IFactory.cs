namespace LPS.Core.Interfaces
{
    public interface IFactory<out TOut>
    {
        TOut CreateItem();
        TOut CreateItem(params object[] args);
    }

    public interface IFactory<in TIn, out TOut>
    {
        TOut Create(TIn item);
    }
}
