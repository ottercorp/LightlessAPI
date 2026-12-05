using MessagePack;

namespace LightlessSync.API.Dto.User;

/// <summary> Identifies one instance for temporary syncing </summary>
[MessagePackObject]
public readonly record struct NearbySyncLocation(
    [property: Key(0)] ushort TerritoryId,
    [property: Key(1)] ushort WorldId,
    [property: Key(2)] byte InstanceId)
{
    public const int MaxObservedPeers = 100;

    [IgnoreMember]
    public bool IsValid => WorldId != 0 && InstanceId <= 9 && NearbySyncTerritories.IsSupported(TerritoryId);
}
