using System;
using System.Collections.Generic;

namespace Petronas.Core.Extensions
{
    public static class ListExtensions
    {
        public static List<List<T>> SplitList<T>(this List<T> listItem, int size = 10) where T : class
        {
            var list = new List<List<T>>();

            for (int i = 0; i < listItem.Count; i += size)
            {
                list.Add(listItem.GetRange(i, Math.Min(size, listItem.Count - i)));
            }

            return list;
        }

        public static void Copy<S, D>(this List<S> listItem, List<D> listDesItem) where D : new()
        {
            foreach (var item in listItem)
            {
                var desItem = new D();
                item.Copy(desItem);
                listDesItem.Add(desItem);
            }
        }
    }
}
