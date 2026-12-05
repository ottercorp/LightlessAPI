using MessagePack;

namespace LightlessSync.API.Dto.Files;

/// <summary> A range offered for one encoded XUBC7 archive. Route indexes refer to the containing download. </summary>
[MessagePackObject]
public sealed partial record Xubc7MipArchiveDto(
    [property: Key(0)] string WireBlake3,
    [property: Key(1)] long EncodedSize,
    [property: Key(2)] int RawSize,
    [property: Key(3)] int Width,
    [property: Key(4)] int Height,
    [property: Key(5)] int MipCount,
    [property: Key(6)] Xubc7MipCutoffDto[] Cutoffs,
    [property: Key(7)] int[] DirectUrlIndexes);

/// <summary> The authenticated encoded prefix needed to decode the selected authored mip and all smaller mips. </summary>
[MessagePackObject]
public sealed partial record Xubc7MipCutoffDto(
    [property: Key(0)] int FirstMip,
    [property: Key(1)] int EncodedBytes,
    [property: Key(2)] int RawBytes,
    [property: Key(3)] byte[] PrefixBlake3);
