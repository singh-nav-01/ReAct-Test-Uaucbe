namespace Petronas.Domain.Helpers
{
    public class ColorHelper
    {
        private readonly string[] _colors =
        {
            "#478EC7",
            "#D7561F",
            "#769810",
            "#DEE439",
            "#5FBE41",
            "#0C4383",
            "#F5832B",
            "#EDEF00",
            "#0C87C9",
            "#AD2A15",
            "#E6F2FA",
            "#AEBF47",
            "#FF5555",
            "#5555FF",
            "#55FF55",
            "#FFFF55",
            "#FF55FF",
            "#55FFFF",
            "#FFAFAF",
            "#808080",
        };

        private int Index { get; set; }

        public ColorHelper()
        {
            Index = 0;
        }

        public string NextColor()
        {
            if (Index >= _colors.Length)
            {
                return null;
            }

            var color = _colors[Index];
            Index++;

            return color;
        }
    }
}
