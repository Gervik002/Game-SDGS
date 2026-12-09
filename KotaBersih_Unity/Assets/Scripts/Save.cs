using UnityEngine;

// Penyimpanan progres pemain memakai PlayerPrefs
public static class Save
{
    const string P = "kb_";
    public static bool NoSave;   // true saat mode dokumentasi otomatis: progres tidak disimpan

    public static int Coins
    {
        get { return PlayerPrefs.GetInt(P + "coins", 0); }
        set { if (NoSave) return; PlayerPrefs.SetInt(P + "coins", Mathf.Max(0, value)); PlayerPrefs.Save(); }
    }

    public static int Unlocked
    {
        get { return PlayerPrefs.GetInt(P + "unlocked", 1); }
        set { if (NoSave) return; PlayerPrefs.SetInt(P + "unlocked", value); PlayerPrefs.Save(); }
    }

    public static System.Collections.Generic.HashSet<string> Forced;   // hanya untuk mode dokumentasi
    public static bool Owns(string key) { if (Forced != null && Forced.Contains(key)) return true; return PlayerPrefs.GetInt(P + "own_" + key, 0) == 1; }
    public static void SetOwn(string key) { if (NoSave) return; PlayerPrefs.SetInt(P + "own_" + key, 1); PlayerPrefs.Save(); }

    public static int Hourglass
    {
        get { return PlayerPrefs.GetInt(P + "jam", 0); }
        set { if (NoSave) return; PlayerPrefs.SetInt(P + "jam", Mathf.Clamp(value, 0, 3)); PlayerPrefs.Save(); }
    }

    public static float BestTime(int level) { return PlayerPrefs.GetFloat(P + "best_" + level, 0f); }
    public static int Stars(int level) { return PlayerPrefs.GetInt(P + "stars_" + level, 0); }

    public static bool RecordClear(int level, float time, int stars)
    {
        bool record = false;
        if (NoSave) return BestTime(level) <= 0f || time < BestTime(level);
        float best = BestTime(level);
        if (best <= 0f || time < best) { PlayerPrefs.SetFloat(P + "best_" + level, time); record = true; }
        if (stars > Stars(level)) PlayerPrefs.SetInt(P + "stars_" + level, stars);
        PlayerPrefs.Save();
        return record;
    }

    public static bool Music
    {
        get { return PlayerPrefs.GetInt(P + "music", 1) == 1; }
        set { PlayerPrefs.SetInt(P + "music", value ? 1 : 0); PlayerPrefs.Save(); }
    }

    public static bool Sound
    {
        get { return PlayerPrefs.GetInt(P + "sound", 1) == 1; }
        set { PlayerPrefs.SetInt(P + "sound", value ? 1 : 0); PlayerPrefs.Save(); }
    }

    public static void ResetAll()
    {
        bool m = Music, s = Sound;
        foreach (var item in Content.Shop) PlayerPrefs.DeleteKey(P + "own_" + item.key);
        for (int i = 0; i < 10; i++) { PlayerPrefs.DeleteKey(P + "best_" + i); PlayerPrefs.DeleteKey(P + "stars_" + i); }
        PlayerPrefs.DeleteKey(P + "coins");
        PlayerPrefs.DeleteKey(P + "unlocked");
        PlayerPrefs.DeleteKey(P + "jam");
        Music = m; Sound = s;
        PlayerPrefs.Save();
    }

    // Statistik alat yang dimiliki
    public static float MoveSpeed { get { return 4.2f * (Owns("sepatu") ? 1.35f : 1f); } }
    public static int Capacity { get { return Owns("gerobak") ? 20 : 8; } }
    public static int ToolTier { get { return Owns("vacuum") ? 2 : (Owns("sapu") ? 1 : 0); } }
    public static string ToolName
    {
        get
        {
            switch (ToolTier)
            {
                case 2: return "Vacuum Cleaner";
                case 1: return "Sapu Lidi";
                default: return "Tangan";
            }
        }
    }
    public static float PickRadius
    {
        get
        {
            switch (ToolTier)
            {
                case 2: return 2.8f;
                case 1: return 1.8f;
                default: return 1.05f;
            }
        }
    }
}
