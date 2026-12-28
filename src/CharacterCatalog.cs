namespace CatCursor.Windows;

public static class CharacterCatalog
{
    public static readonly string[] Characters =
    {
        "Midnight", "Marmalade", "Tuxedo", "Calico", "Siamese", "Smoke",
        "Fox", "Bunny", "Bear", "Puppy", "Santa Paws", "Emoji"
    };

    public static readonly string[] SupportedLanguages = { "en", "zh-Hans", "fr", "ja", "es" };

    public static string NormalizeCharacter(string input)
    {
        foreach (var item in Characters)
        {
            if (item.Equals(input.Trim(), StringComparison.OrdinalIgnoreCase))
                return item;
        }
        return "Midnight";
    }
}
