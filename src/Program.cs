using System.Text.Json;
using CatCursor.Windows;

var character = "Midnight";
var toy = "yarn";
var scale = 1.0;
var lang = "en";
var sound = true;

for (var i = 0; i < args.Length; i++)
{
    if (args[i] == "--character" && i + 1 < args.Length) character = args[++i];
    else if (args[i] == "--toy" && i + 1 < args.Length) toy = args[++i];
    else if (args[i] == "--scale" && i + 1 < args.Length && double.TryParse(args[++i], out var s)) scale = s;
    else if (args[i] == "--lang" && i + 1 < args.Length) lang = args[++i];
    else if (args[i] == "--mute") sound = false;
}

var profile = new
{
    app = "Cat Cursor",
    version = "v1.4",
    character = CharacterCatalog.NormalizeCharacter(character),
    language = Array.Exists(CharacterCatalog.SupportedLanguages, l => l.Equals(lang, StringComparison.OrdinalIgnoreCase)) ? lang : "en",
    idleBehavior = IdleToyConfig.Create(toy, scale, sound),
    offlineOnly = true
};

Console.WriteLine(JsonSerializer.Serialize(profile, new JsonSerializerOptions { WriteIndented = true }));
