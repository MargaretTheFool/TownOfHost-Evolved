using Hazel;
using TOHEvolved;
using VentLib.Networking;
/// <summary>
/// Version Representing this Mod
/// </summary>
namespace TOHEvolved;
public class TOHEvolvedVersion : VentLib.Version.Version
{
    public readonly string Major;
    public readonly string Minor;
    public readonly string Patch;

    public TOHEvolvedVersion()
    {
        Major = TOHEvolved.MajorVersion;
        Minor = TOHEvolved.MinorVersion;
        Patch = TOHEvolved.PatchVersion;
    }

    internal TOHEvolvedVersion(MessageReader reader)
    {
        Major = reader.ReadString();
        Minor = reader.ReadString();
        Patch = reader.ReadString();
    }

    public override VentLib.Version.Version Read(MessageReader reader) => new TOHEvolvedVersion(reader);

    protected override void WriteInfo(MessageWriter writer)
    {
        writer.Write(Major);
        writer.Write(Minor);
        writer.Write(Patch);
    }

    public override string ToSimpleName()
    {
        return $"TOH: Evolved v{Major}.{Minor}.{Patch}";
    }

    public override string ToString() => "TOHEvolvedVersion";
}