using Unity.Netcode;
using Unity.Collections;
using System;

public struct ScoreEntry : INetworkSerializable, IEquatable<ScoreEntry>
{
    public ulong ClientId;
    public FixedString32Bytes name;
    public int score;

    public bool Equals(ScoreEntry other)
    {
        return ClientId == other.ClientId && name.Equals(other.name) && score == other.score;
    }

    public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
    {
        serializer.SerializeValue(ref ClientId);
        serializer.SerializeValue(ref name);
        serializer.SerializeValue(ref score);
    }
}