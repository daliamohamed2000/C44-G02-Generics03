namespace AdvancedCS3
{
    internal class StringComparer : IComparer<String>
    {
        public int Compare(string? x, string? y) => y?.CompareTo(x) ?? -1;
    }
}
