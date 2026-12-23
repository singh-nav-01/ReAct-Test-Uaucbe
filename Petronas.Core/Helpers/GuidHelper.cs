using System;

namespace Petronas.Core.Helpers
{
    public static class GuidHelper
    {
        public static bool CheckValidGuid(Guid? guid)
        {
            return guid.HasValue && guid.Value != Guid.Empty;
        }
    }
}