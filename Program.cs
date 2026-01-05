public abstract class Program : IDictionary
{
    protected Dictionary<string, List<string>> data = new();

    public abstract void Add(string word, string translation);

    public string[] Translate(string word)
        => data.ContainsKey(word) ? data[word].ToArray() : [];
}
