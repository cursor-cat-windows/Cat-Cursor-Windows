namespace CatCursor.Windows;

public sealed record IdleToyConfig(
    string SelectedToy,
    int IdleDelaySeconds,
    bool SoundEffects,
    double ScaleFactor,
    double Opacity,
    string ToggleHotkey
)
{
    public static IdleToyConfig Create(string toy, double scale, bool sound)
    {
        var normalized = toy.Trim().ToLowerInvariant() switch
        {
            "yarn" or "mouse" or "feather" or "fish" or "surprise" or "none" => toy.Trim().ToLowerInvariant(),
            _ => "yarn",
        };
        return new IdleToyConfig(
            SelectedToy: normalized,
            IdleDelaySeconds: 5,
            SoundEffects: sound,
            ScaleFactor: Math.Clamp(scale, 0.6, 2.0),
            Opacity: 1.0,
            ToggleHotkey: "Ctrl+Alt+Shift+C"
        );
    }
}
