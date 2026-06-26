using Unity.Netcode;
using Unity.Collections;
using System;

public struct ScoreEntry : INetworkSerializable, IEquatable<ScoreEntry>
{
    public ulong clientId;
    public FixedString32Bytes name;
    public int score;

    public bool Equals(ScoreEntry other)
    {
        return clientId == other.clientId && name.Equals(other.name) && score == other.score;
    }

    public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
    {
        serializer.SerializeValue(ref clientId);
        serializer.SerializeValue(ref name);
        serializer.SerializeValue(ref score);
    }
}