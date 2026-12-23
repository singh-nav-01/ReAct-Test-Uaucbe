using System.Collections;
using System.Collections.Generic;

namespace Petronas.Core.Helpers
{
    public static class CollectionExtensions
    {
        public static void MustNotNull(this ICollection<string> list, object o, string message)
        {
            if (o == null)
            {
                list.Add(message);
            }
        }

        public static void MustNotEmpty(this ICollection<string> list, ICollection o, string message)
        {
            if (o == null || o.Count == 0)
            {
                list.Add(message);
            }
        }

        //we expect the list to contain 1 and exactly 1 data
        public static void MustNotDuplicate(this ICollection<string> list, ICollection o, string message)
        {
            if (o.Count > 1)
            {
                list.Add(message);
            }
        }
    }
}