using System;
using System.Collections.Generic;
using System.Linq;

namespace Petronas.UAUCFakeData.Extensions
{
    public static class ListExtensions
    {
        public static List<T> RandomSmallList<T>(this IEnumerable<T> original, Random random)
        {
            int countItem = original.Count();
            return original.OrderBy(x => random.NextDouble()).Take(random.Next(countItem / 3, countItem)).ToList();
        }
    }
}
