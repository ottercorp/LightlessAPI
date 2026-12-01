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
    public bool IsValid => WorldId != 0 && InstanceId <= 9 && IsPublicCity(TerritoryId);

    /// <summary> Matches city territories by game data row ID </summary>
    public static bool IsPublicCity(ushort territoryId)
        => territoryId is >= 128 and <= 133 // Limsa Lominsa, Ul'dah, and Gridania
            or 418 or 419 or 478 or 886 // Ishgard, Idyllshire, and the Firmament
            or 628 or 635 // Kugane and Rhalgr's Reach
            or 819 or 820 // The Crystarium and Eulmore
            or 962 or 963 // Old Sharlayan and Radz-at-Han
            or 1185 or 1186; // Tuliyollal and Solution Nine
}
