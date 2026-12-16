using BPOR.Rms.Abstractions.Interfaces;

namespace BPOR.Rms.Abstractions.Extensions;

public static class IdExtensions
{
    public static bool RemoveWithId<T, TId>(this IList<T> list, TId id) 
        where T : IId<TId>
        where TId : IEquatable<TId>
    {
        var itemsToRemove = list.Where(i => i.Id.Equals(id)).ToArray();
        foreach (var itemToRemove in itemsToRemove)
        {
            list.Remove(itemToRemove);
        }
        return itemsToRemove.Length != 0;
    }
}