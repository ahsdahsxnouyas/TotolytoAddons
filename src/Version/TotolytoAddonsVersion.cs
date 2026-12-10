using Hazel;

namespace TotolytoAddons.Version;

/// <summary>
/// Versão do addon.
/// </summary>
public class TotolytoAddonsVersion : VentLib.Version.Version
{
    public override VentLib.Version.Version Read(MessageReader reader) => new TotolytoAddonsVersion();

    protected override void WriteInfo(MessageWriter writer)
    {
    }

    public override string ToSimpleName() => "Totolyto Addons v1.0.0";

    public override string ToString() => "TotolytoAddonsVersion";
}
