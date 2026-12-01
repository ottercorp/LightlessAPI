using LightlessSync.API.Data.Enum;
using MessagePack;

namespace LightlessSync.API.Dto.User;

[MessagePackObject(keyAsPropertyName: true)]
public record TemporarySyncClaimDto(
    TemporarySyncSource Source,
    long Revision,
    List<string> ObservedHashedCids)
{
    /// <summary> The public territory, current world, and instance for a nearby claim. </summary>
    public NearbySyncLocation? Location { get; init; }
}
