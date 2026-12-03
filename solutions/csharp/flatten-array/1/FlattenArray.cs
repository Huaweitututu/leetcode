using System;
using System.Collections;

public static class FlattenArray
{
    public static IEnumerable Flatten(IEnumerable input)
    {
        foreach (var item in input)
        {
            if (item is null)
            {
                continue;
            }

            if (item is IEnumerable nested && item is not string)
            {
                foreach (var nestedItem in Flatten(nested))
                {
                    yield return nestedItem;
                }
            }
            else
            {
                yield return item;
            }
        }
    }
}