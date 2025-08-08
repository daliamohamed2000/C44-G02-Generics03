namespace AdvancedCS3
{
    internal class StringEqualityComparer : IEqualityComparer<string>
    {
        public new bool Equals(object? x, object? y)
        {
            string? X = x as string;
            string? Y = y as string;
            return X?.ToLower().Equals(Y?.ToLower()) ?? false;
        }

        public int GetHashCode(object obj)
        {
            string? value = obj as string;
            return value?.ToLower().GetHashCode() ?? throw new ArgumentException("object is not a string");
        }

        bool IEqualityComparer<string>.Equals(string? x, string? y)
        {
            return x?.ToLower().Equals(y?.ToLower()) ?? false;
        }

        int IEqualityComparer<string>.GetHashCode(string obj)
        {
            return obj.ToLower().GetHashCode();
        }
    }
}
