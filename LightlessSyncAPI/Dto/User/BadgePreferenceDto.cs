using MessagePack;

namespace LightlessSync.API.Dto.User;

[MessagePackObject(keyAsPropertyName: true)]
public record BadgePreferenceDto(string BadgeKey, bool Visible);
