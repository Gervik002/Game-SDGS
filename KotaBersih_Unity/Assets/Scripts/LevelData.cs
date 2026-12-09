// Auto-generated level layouts. Row 0 = top of map.
using UnityEngine;

public static class LevelData
{
    public static LevelDef[] Build()
    {
        var list = new LevelDef[4];
        {
            var d = new LevelDef();
            d.id = 1; d.name = "Taman Kota"; d.subtitle = "Hijaukan kembali taman kota"; d.sdg = "SDG 11 & 15";
            d.spawn = new Vector2Int(20, 12); d.trashCount = 22; d.target = 15; d.timeLimit = 120; d.litterers = 0; d.seed = 101;
            d.rows = new string[] {
                "TTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTT",
                "TSSvvGSTSSSTSSSTSSSTSSSTSSSTSSSTSSSvvSST",
                "TSSvvGSSSSSSSSSSSSSSSSSSSSSSSSSSSSSvvSST",
                "TSSxxhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhxxSST",
                "TSSxxhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhxxSST",
                "TSSvvSSSSSSSSSSSSSSSPSSSSSSSSSSSSSSvvSST",
                "TSSvvSSGGGGGGTGGGGGGPGGGGGGGgGGGGTSvvSST",
                "TTSvvSSGTTGGGGGGTGGGPGGgGgGGGGGDDTSvvSTT",
                "TSSvvSSGGgGGWWWGGgGGPGGGGGGGGGGDDGSvvSST",
                "TSSvvSSgGGGWWWWWGGGGPGGGGGGGGGGGGGSvvSST",
                "TSSvvSSGGGWWWWWWWGGGPGGGGGGGGTTGGGSvvSST",
                "TTSvvSSTGGGWWWWWTTGGPGgGGGGGGGGGGGSvvSTT",
                "TSSvvSSgGGGGWWWGTGPPPPPGGGGGGGGGGGSvvSST",
                "TSSvvSSGGGGGGGGGGGPOOOPGGGGGGGGGGGSvvSST",
                "TSSvvSPPPPPPPPPPPPPOOOPPPPPPPPPPPPPvvSST",
                "TTSvvSSGGGGGGGGGGGPOOOPGGGGGGGGGGGSvvSTT",
                "TSSvvSSTgGGTGGGGGGPPPPPGTTGgGGTGGGSvvSST",
                "TSSvvSSGGGGGGGGGGGGGPGGGGGGgGGGGTGSvvSST",
                "TSSvvSSGGGTGTTGGTGGGPGGGGGGGGGgGGGSvvSST",
                "TTSvvSSGGGTGGGGGGGGGPGGGGGTGGGGGGGSvvSTT",
                "TSSvvSSgGTGTTGGGGTGGPGTGGGTGGGGGGGSvvSST",
                "TSSvvSSGDDGgGGTGGGGGPGGGGGGGGGgGgGSvvSST",
                "TSSvvSSTDDTGGTGGGGGGPGgGGGgGGGGGGGSvvSST",
                "TTSvvSSSSSSSSSSSSSSSPSSSSSSSSSSSSSSvvSTT",
                "TSSvvGSSSSSSSSSSSSSSSSSSSSSSSSSSSSSvvSST",
                "TSSxxhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhxxSST",
                "TSSxxhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhxxSST",
                "TSSvvSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSvvSST",
                "TSSvvSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSvvSST",
                "TTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTT",
            };
            d.loops.Add(new CarRoute(true, 2, 3.2f, new Vector2Int(3,3), new Vector2Int(36,3), new Vector2Int(36,26), new Vector2Int(3,26)));
            list[0] = d;
        }
        {
            var d = new LevelDef();
            d.id = 2; d.name = "Pasar Bersehati"; d.subtitle = "Pasar tradisional yang ramai"; d.sdg = "SDG 3 & 12";
            d.spawn = new Vector2Int(21, 14); d.trashCount = 34; d.target = 25; d.timeLimit = 150; d.litterers = 2; d.seed = 202;
            d.rows = new string[] {
                "FFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFF",
                "FSSvvSSSSSSSSDDSSSSSSSSSSSSSSSSSSSSSSSSvvSSF",
                "FSSvvSSSSSSSSDDSSSSSSSSSSSSSSSSSSSSSSSSvvSSF",
                "FSSxxhhhhhhhhhhhhhhhhxxhhhhhhhhhhhhhhhhxxSSF",
                "FSSxxhhhhhhhhhhhhhhhhxxhhhhhhhhhhhhhhhhxxSSF",
                "FSSvvSSSSSSSSSSSSSSSSvvSSSSSSSSSSSSSSSSvvSSF",
                "FSSvvSSSSSCCCCCSSSSSSvvSGGGGGGGGGGGGGGSvvSSF",
                "FSSvvSSSSSCCCCCSSSSSSvvSGGGGGGGGGGGGGGSvvSSF",
                "FSSvvSCCCSSSSSSSCCCSSvvSGGGGGGGGGGGGGGSvvSSF",
                "FSSvvSCCCSBBBBBSCCCSSvvSGGGGGGGGGTGTGGSvvSSF",
                "FSSvvSCCCSBBBBBSCCCSSvvSGCCCGGCCCGGCCCSvvSSF",
                "FSSvvSCCCSBBBBBSCCCSSvvSGCCCGGCCCGGCCCSvvSSF",
                "FSSvvSCCCSBBBBBSCCCSSvvSGGGGGGGGGGGGGGSvvSSF",
                "FSSvvSSSSSSSSSSSSSSSSvvSSSSSSSSSSSSSSSSvvSSF",
                "FSSxxhhhhhhhhhhhhhhhhxxhhhhhhhhhhhhhhhhxxSSF",
                "FSSxxhhhhhhhhhhhhhhhhxxhhhhhhhhhhhhhhhhxxSSF",
                "FSSvvSSSSSSSSSSSSSSSSvvSSSSSSSSSSSSSSSSvvSSF",
                "FSSvvSPPPPPPPPPPPPPPSvvSPPPPPPPPPPPPPPSvvSSF",
                "FSSvvSPPPPPPPPPPPPPPSvvSPPPPPPPPPPPPPPSvvSSF",
                "FSSvvSPPPPPPPPPPPPPPSvvSPPPPPPPPPPPPPPSvvSSF",
                "FSSvvSPPPPPDDPPPPPPPSvvSPPPPPPPPPDDPPPSvvSSF",
                "FSSvvSPMMPMDDMMPMMPPSvvSPMMPPPPMMDDPPPSvvSSF",
                "FSSvvSPPPPPPPPPPPPPPSvvSPPPPPPPPPPPPPPSvvSSF",
                "FSSvvSPPPPPPPPPPPPPPSvvSPPPPPPPPPPPPPPSvvSSF",
                "FSSvvSPPPPMMPMMPPPPPSvvSPPPPMMPPPPMMPPSvvSSF",
                "FSSvvSPPPPPPPPPPPPPPSvvSPPPPPPPPPPPPPPSvvSSF",
                "FSSvvSSSSSSSSSSSSSSSSvvSSSSSSSSSSSSSSSSvvSSF",
                "FSSxxhhhhhhhhhhhhhhhhxxhhhhhhhhhhhhhhhhxxSSF",
                "FSSxxhhhhhhhhhhhhhhhhxxhhhhhhhhhhhhhhhhxxSSF",
                "FSSvvSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSvvSSF",
                "FSSvvSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSvvSSF",
                "FFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFF",
            };
            d.loops.Add(new CarRoute(true, 2, 3.4f, new Vector2Int(3,3), new Vector2Int(22,3), new Vector2Int(22,17), new Vector2Int(3,17)));
            d.loops.Add(new CarRoute(true, 2, 3.4f, new Vector2Int(22,17), new Vector2Int(22,27), new Vector2Int(39,27), new Vector2Int(39,17)));
            list[1] = d;
        }
        {
            var d = new LevelDef();
            d.id = 3; d.name = "Pusat Kota"; d.subtitle = "Jantung kota yang sibuk"; d.sdg = "SDG 11 & 13";
            d.spawn = new Vector2Int(24, 18); d.trashCount = 44; d.target = 34; d.timeLimit = 170; d.litterers = 3; d.seed = 303;
            d.rows = new string[] {
                "FFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFF",
                "FSSvvSSSSSSSSSSSSvvSSSSSSSSSSSvvSSSSSSSSSSSvvSSF",
                "FSSvvSSSSSSSSSSSSvvSSSSSSSSSSSvvSSSSSSSSSSSvvSSF",
                "FSSvvSSSSSSSSSSSSvvSSSSSSSSSSSvvSSSSSSSSSSSvvSSF",
                "FDDvvSBBBBSBBBBBSvvSEEEEEESEESvvSCCCCCCSEESvvSSF",
                "FDDvvSBBBBSBBBBBSvvSEEEEEESEESvvSCCCCCCSEESvvSSF",
                "FSSvvSSSSSSSSSSSSvvSSSSSSSSSSSvvSSSSSSSSSSSvvSSF",
                "FhhxxhhhhhhhhhhhhxxhhhhhhhhhhhxxhhhhhhhhhhhxxhhF",
                "FhhxxhhhhhhhhhhhhxxhhhhhhhhhhhxxhhhhhhhhhhhxxhhF",
                "FSSvvSSSSSSSSSSSSvvSSSSSSSSSSSvvSSSSSPSSSSSvvSSF",
                "FSSvvSSSSSEEEEEESvvSPTPDDPPTPSvvSGGGGPGGGTSvvSSF",
                "FSSvvSSSSSEEEEEESvvSPPPDDPPPPSvvSGTTGPGGGTSvvSSF",
                "FSSvvSEEESSSSSSSSvvSPPPPPPPPPSvvSGGGGPGGGGSvvSSF",
                "FSSvvSEEESCCCCCCSvvSPPPOOPPPPSvvPPPPPPPPPPPvvDDF",
                "FSSvvSEEESCCCCCCSvvSPPPOOPPPPSvvSGGGGPGGGGSvvDDF",
                "FSSvvSEEESCCCCCCSvvSPPPPPPPPPSvvSGGGGPGGGGSvvSSF",
                "FSSvvSEEESCCCCCCSvvSPTPPTPPTPSvvSGGGGPGGGGSvvSSF",
                "FSSvvSSSSSSSSSSSSvvSSSSSSSSSSSvvSSSSSPSSSSSvvSSF",
                "FhhxxhhhhhhhhhhhhxxhhhhhhhhhhhxxhhhhhhhhhhhxxhhF",
                "FhhxxhhhhhhhhhhhhxxhhhhhhhhhhhxxhhhhhhhhhhhxxhhF",
                "FSSvvSSSSSSSSSSSSvvSSSSSSSSSSSvvSSSSSSSSSSSvvSSF",
                "FSSvvSSSSSSSSSSSSvvSSSSSSSSSSSvvSBBBBBBSCCSvvSSF",
                "FSSvvSSSSSSSSSSSSvvSSSSSSSSSSSvvSBBBBBBSCCSvvSSF",
                "FSSvvSBBBBSEEEEESvvSEEEESEEEESvvSSSSSSSSSSSvvSSF",
                "FSSvvSBBBBSEEEEESvvSEEEESEEEESvvSEEEEEESCCSvvSSF",
                "FSSvvSBBBBSEEEEESvvSEEEESEEEESvvSEEEEEESCCSvvSSF",
                "FSSvvSBBBBSEEEEESvvSEEEESEEEESvvSEEEEEESCCSvvSSF",
                "FSSvvSBBBBSEEEEESvvSEEEESEEEESvvSEEEEEESCCSvvSSF",
                "FSSvvSSSSSSSSSSSSvvSSSSSSSSSSSvvSSSSSSSSSSSvvSSF",
                "FhhxxhhhhhhhhhhhhxxhhhhhhhhhhhxxhhhhhhhhhhhxxhhF",
                "FhhxxhhhhhhhhhhhhxxhhhhhhhhhhhxxhhhhhhhhhhhxxhhF",
                "FSSvvDDSSSSSSSSSSvvSSSSSSSSSSSvvSSSSSSSSSSSvvSSF",
                "FSSvvDDSSSSSSSSSSvvSSSSSSSSSSSvvSSSSSSSSSSSvvSSF",
                "FFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFF",
            };
            d.loops.Add(new CarRoute(true, 3, 3.8f, new Vector2Int(3,3), new Vector2Int(44,3), new Vector2Int(44,26), new Vector2Int(3,26)));
            d.loops.Add(new CarRoute(true, 2, 3.6f, new Vector2Int(18,4), new Vector2Int(18,14), new Vector2Int(30,14), new Vector2Int(30,4)));
            d.loops.Add(new CarRoute(true, 2, 3.6f, new Vector2Int(3,14), new Vector2Int(18,14), new Vector2Int(18,26), new Vector2Int(3,26)));
            d.loops.Add(new CarRoute(true, 2, 3.6f, new Vector2Int(31,15), new Vector2Int(31,25), new Vector2Int(43,25), new Vector2Int(43,15)));
            list[2] = d;
        }
        {
            var d = new LevelDef();
            d.id = 4; d.name = "Pantai Malalayang"; d.subtitle = "Selamatkan laut dari sampah"; d.sdg = "SDG 14 & 6";
            d.spawn = new Vector2Int(24, 14); d.trashCount = 52; d.target = 40; d.timeLimit = 180; d.litterers = 4; d.seed = 404;
            d.rows = new string[] {
                "FFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFF",
                "FSSSSSSSSSSSSSSSSSSSSSSSDDSSSSSSSSSSSSSSSSSSSSSF",
                "FSSSCCCCCCSCCCCSSSSSSSSSDDSSSSSCCCCCSCCCCCCSSSSF",
                "FSSSCCCCCCSCCCCSCCCCCSSSSSSBBBSCCCCCSCCCCCCSSSSF",
                "FSSSCCCCCCSCCCCSCCCCCSSSSSSBBBSCCCCCSCCCCCCSSSSF",
                "FSSSCCCCCCSCCCCSCCCCCSSSSSSBBBSCCCCCSCCCCCCSSSSF",
                "FSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSF",
                "FSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSF",
                "FhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhF",
                "FhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhhF",
                "FSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSSF",
                "FAAAAAAAAAAAAAYAAAAAAAAAAAAAAAAAAYAAAAAAAAAAYAAF",
                "FAAAAAAAAAPPPPAAAAAAAAAAAAAAAAAAAAPPPPAAAAAAAAAF",
                "FAYAAAAAAAPPPPAAAAAAAAAAAAAAAAAAAAPPPPAAAAAAAYAF",
                "FAAAAAAAAAADDAAAAAAAAAAAAAAAAAAAAAADDAAAAYAAAAAF",
                "FAAAAAYAAAADDAYAAAAAAAAAAAAAAYAAAAADDAAAAAAAAAAF",
                "FAAAAAAAAYAAAYAAAAAAAAAAAAYAAAAAAAAAAAAYAAAAAAAF",
                "FAYAAAAAAAAAAAAAAAAAYAAAAAYAAAAAYAAAAAAYAAAAAAAF",
                "FAAAAAAAAAAAAAAAAAAAAYAAAAAAAYAAAAAAAAAAAAAAAAAF",
                "FAAAAAAAYAAAAAAAAAAYAAAAAAAAAAAAAAAAAAAAAAAAAAAF",
                "FAAAAAAAAAAAAAYAAAAAAAAAAAAAAYAYAYAAAAAAYAAYAAAF",
                "FAAAAAAAAAAAAYAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAF",
                "FAAAAAAAYAAAAAAAAAAAAAAAAAAAAAAAAAAAAAYAAAAAAAYF",
                "FAAAAAAAAAAAAAYAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAF",
                "FAAAAAAAAAAAAAAAAAAYAAAAAAAAAAAAAAAAAAAAYAAAAAAF",
                "FAAAAAAAAAAAAAAAAAAAAAPPAAAAAAAAAAAAAAAAAAAAAAAF",
                "FWWWWWWWWWWWWWWWWWWWWWPPWWWWWWWWWWWWWWWWWWWWWWWF",
                "FWWWWWWWWWWWWWWWWWWWWWPPWWWWWWWWWWWWWWWWWWWWWWWF",
                "FWWWWWWWWWWWWWWWWWWWWWPPWWWWWWWWWWWWWWWWWWWWWWWF",
                "FWWWWWWWWWWWWWWWWWWWPPPPPPWWWWWWWWWWWWWWWWWWWWWF",
                "FWWWWWWWWWWWWWWWWWWWPPPPPPWWWWWWWWWWWWWWWWWWWWWF",
                "FWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWF",
                "FWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWWF",
                "FFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFF",
            };
            d.loops.Add(new CarRoute(false, 3, 4.0f, new Vector2Int(1,24), new Vector2Int(46,24)));
            d.loops.Add(new CarRoute(false, 3, 4.0f, new Vector2Int(46,25), new Vector2Int(1,25)));
            list[3] = d;
        }
        return list;
    }
}
