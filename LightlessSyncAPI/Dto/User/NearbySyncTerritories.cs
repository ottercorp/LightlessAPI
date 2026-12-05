namespace LightlessSync.API.Dto.User;

public static class NearbySyncTerritories
{
    public static bool IsSupported(uint territoryId)
        => territoryId is >= 128 and <= 135
            or >= 137 and <= 142
            or >= 144 and <= 149
            or >= 151 and <= 156
            or >= 159 and <= 160
            or 167
            or >= 171 and <= 172
            or 174
            or >= 176 and <= 183
            or >= 188 and <= 196
            or 198
            or >= 204 and <= 205
            or 210
            or 212
            or >= 214 and <= 216
            or >= 219 and <= 223
            or >= 225 and <= 281
            or >= 285 and <= 331
            or 335
            or 338
            or >= 348 and <= 351
            or >= 353 and <= 370
            or >= 372 and <= 383
            or >= 387 and <= 415
            or >= 417 and <= 420
            or >= 426 and <= 433
            or >= 436 and <= 437
            or >= 439 and <= 440
            or >= 442 and <= 515
            or 517
            or >= 519 and <= 524
            or >= 529 and <= 554
            or >= 556 and <= 571
            or >= 576 and <= 607
            or >= 611 and <= 614
            or 617
            or >= 620 and <= 622
            or >= 624 and <= 625
            or >= 627 and <= 629
            or >= 633 and <= 640
            or >= 647 and <= 648
            or >= 656 and <= 659
            or >= 662 and <= 688
            or >= 690 and <= 730
            or >= 732 and <= 744
            or 746
            or >= 748 and <= 764
            or >= 768 and <= 788
            or >= 790 and <= 792
            or >= 794 and <= 834
            or >= 836 and <= 882
            or >= 884 and <= 909
            or >= 911 and <= 926
            or >= 928 and <= 929
            or >= 931 and <= 952
            or >= 954 and <= 971
            or >= 973 and <= 978
            or >= 986 and <= 998
            or >= 1000 and <= 1034
            or >= 1036 and <= 1073
            or >= 1075 and <= 1079
            or >= 1081 and <= 1089
            or >= 1091 and <= 1120
            or >= 1122 and <= 1129
            or >= 1136 and <= 1156
            or >= 1158 and <= 1174
            or >= 1176 and <= 1238
            or >= 1241 and <= 1248
            or >= 1252 and <= 1271
            or >= 1273 and <= 1301
            or >= 1303 and <= 1317
            or >= 1319 and <= 1346
            or >= 1357 and <= 1373
            or 1384;
}
