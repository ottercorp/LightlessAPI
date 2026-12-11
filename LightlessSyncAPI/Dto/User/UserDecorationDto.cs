using LightlessSync.API.Data;
using MessagePack;

namespace LightlessSync.API.Dto.User;

[MessagePackObject(keyAsPropertyName: true)]
public record UserDecorationDto(UserData User)
{
    public BadgePreferenceDto[]? BadgePreferences { get; init; }
}
