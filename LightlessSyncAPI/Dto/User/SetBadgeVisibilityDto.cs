using MessagePack;

namespace LightlessSync.API.Dto.User;

[MessagePackObject(keyAsPropertyName: true)]
public record SetBadgeVisibilityDto(string BadgeKey, bool Visible);
