namespace LINQ.Helpers
{
	public class StringCaseInsensitiveComparer : IComparer<string>, IEqualityComparer<string>
	{
		public int Compare(string? x, string? y)
		{
			return string.Compare(x, y, StringComparison.OrdinalIgnoreCase);
		}

		public bool Equals(string? x, string? y)
		{
			return string.Equals(x, y, StringComparison.OrdinalIgnoreCase);
		}

		public int GetHashCode(string obj)
		{
			return obj?.ToLowerInvariant().GetHashCode() ?? 0;
		}
	}
}
