namespace Petronas.Core.ViewModel
{
    public class BaseKeyValueViewModel
    {
        public object Key { get; set; }
        public string Value { get; set; }
    }

    public class EnumViewModel
    {
        public int Key { get; set; }

        public string Value { get; set; }
    }
}