using System.IO;

namespace AsteroidFactory.Simulation;

public enum CommandType : byte { Place = 1, Remove = 2 }

/// <summary>
/// The only way players change the factory. Commands go to the host, which stamps them
/// with a tick and broadcasts them, so every peer applies the same commands on the same tick.
/// </summary>
public readonly record struct SimCommand(CommandType Type, int PlayerId, GridPos Pos, BuildingKind Kind, Dir Facing)
{
    public static SimCommand Place(int player, GridPos pos, BuildingKind kind, Dir facing) =>
        new(CommandType.Place, player, pos, kind, facing);

    public static SimCommand Remove(int player, GridPos pos) =>
        new(CommandType.Remove, player, pos, default, default);

    public void Write(BinaryWriter w)
    {
        w.Write((byte)Type); w.Write(PlayerId);
        w.Write(Pos.X); w.Write(Pos.Z);
        w.Write((byte)Kind); w.Write((byte)Facing);
    }

    public static SimCommand Read(BinaryReader r) =>
        new((CommandType)r.ReadByte(), r.ReadInt32(), new GridPos(r.ReadInt32(), r.ReadInt32()),
            (BuildingKind)r.ReadByte(), (Dir)r.ReadByte());

    public byte[] ToBytes()
    {
        using var ms = new MemoryStream();
        using (var w = new BinaryWriter(ms)) Write(w);
        return ms.ToArray();
    }

    public static SimCommand FromBytes(byte[] data)
    {
        using var r = new BinaryReader(new MemoryStream(data));
        return Read(r);
    }
}
