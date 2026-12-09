using System.Collections.Generic;
using UnityEngine;

// =====================================================================
//  KOTA BERSIH: MISI SDGs
//  Game edukasi SDGs - Teknik Informatika UNSRAT
//  GameManager mengatur alur layar (splash, menu, toko, level, hasil)
// =====================================================================
public partial class GameManager : MonoBehaviour
{
    enum St { Splash, Title, LevelSelect, Shop, Edu, HowTo, Settings, Credits, Briefing, Countdown, Playing, Paused, Result, Ending }

    public const string GameTitle = "KOTA BERSIH";
    public const string GameSub = "Misi SDGs";

    static readonly string[] TeamNames = { "GERVIC NATHANAEL KAWENGIAN", "CLAYTON BEJR JOSHUA WUISAN" };
    static readonly string[] TeamNim = { "230211060097", "220211060211" };
    static readonly string[] TeamRole = { "Programmer & Game Designer", "Level Designer, Artist & Dokumentasi" };

    Camera cam;
    St state = St.Splash;
    float stateT, fade = 1f;
    LevelDef[] levels;
    Session session;
    int cur;
    int eduPage;
    string shopMsg = "";
    Color shopMsgColor = Color.white;
    float shopMsgT;
    St shopBack = St.Title;
    bool confirmReset;
    Vector3 lastMouse;
    int lastBeep = -1;
    // hasil level
    bool resWin, resRecord;
    int resStars, resBonus, resCoins;
    float resTime;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot()
    {
        if (FindObjectOfType<GameManager>() == null)
            new GameObject("GameManager").AddComponent<GameManager>();
    }

    void Awake()
    {
        Application.targetFrameRate = 60;
        QualitySettings.vSyncCount = 1;
        cam = Camera.main;
        if (cam == null)
        {
            var go = new GameObject("Main Camera");
            go.tag = "MainCamera";
            cam = go.AddComponent<Camera>();
            go.AddComponent<AudioListener>();
        }
        cam.orthographic = true;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color32(18, 22, 40, 255);
        cam.transform.position = new Vector3(0, 0, -10);

        PixelUI.Init();
        Art.Init();
        Sfx.Init(gameObject);
        levels = LevelData.Build();
        lastMouse = Input.mousePosition;
    }

    void Start()
    {
        if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-autoshots") >= 0)
            StartCoroutine(AutoShots());
    }

    // ---------------------------------------------------------------
    void Go(St s)
    {
        state = s;
        stateT = 0;
        fade = 0.6f;
        PixelUI.Sel = 0;
        PixelUI.Activate = false;
        confirmReset = false;
    }

    void EnsureDemo(int level)
    {
        if (session != null && session.demo && session.index == level) return;
        if (session != null) session.Destroy();
        session = new Session(level, levels[level], true);
        session.SnapCamera(cam);
    }

    void StartLevel(int i)
    {
        cur = i;
        if (session != null) session.Destroy();
        session = new Session(i, levels[i], false);
        session.SnapCamera(cam);
        Sfx.PlayMusic(true);
        Go(St.Briefing);
    }

    void ToMenu(St s)
    {
        EnsureDemo(0);
        Sfx.PlayMusic(false);
        Go(s);
    }

    // ---------------------------------------------------------------
    void Update()
    {
        float dt = Mathf.Min(Time.deltaTime, 0.05f);
        stateT += dt;
        if (fade > 0) fade -= dt * 2.5f;
        if (shopMsgT > 0) shopMsgT -= dt;

        bool menuNav = state != St.Playing && state != St.Countdown && state != St.Splash;
        if (menuNav) { PixelUI.NavUpdate(lastMouse); if (stateT < 0.3f) PixelUI.Activate = false; }
        else { PixelUI.MouseMoved = false; PixelUI.Activate = false; }
        lastMouse = Input.mousePosition;

        switch (state)
        {
            case St.Splash:
                if (stateT > 8f || (stateT > 0.4f && (Input.anyKeyDown)))
                {
                    if (stateT < 4f && stateT > 0.4f && !Input.GetKeyDown(KeyCode.Escape)) stateT = 4f;
                    else ToMenu(St.Title);
                }
                break;

            case St.Briefing:
                session.Update(dt, false, true);
                if (Input.GetKeyDown(KeyCode.Escape)) ToMenu(St.LevelSelect);
                break;

            case St.Countdown:
                session.Update(dt, false, true);
                {
                    int n = 3 - Mathf.FloorToInt(stateT / 0.8f);
                    if (n != lastBeep && n >= 1) { lastBeep = n; Sfx.Play(Sfx.Count); }
                    if (stateT >= 2.4f) { Sfx.Play(Sfx.Go); session.Begin(); lastBeep = -1; state = St.Playing; stateT = 0; }
                }
                break;

            case St.Playing:
                session.Update(dt, true, true);
                if (session.timeLeft < 10f)
                {
                    int sec = Mathf.CeilToInt(session.timeLeft);
                    if (sec != lastBeep) { lastBeep = sec; Sfx.Play(Sfx.Warn); }
                }
                if (session.won) FinishLevel(true);
                else if (session.lost) FinishLevel(false);
                else if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P)) { Go(St.Paused); fade = 0; }
                break;

            case St.Paused:
                if (Input.GetKeyDown(KeyCode.Escape) && stateT > 0.1f) { state = St.Playing; PixelUI.Activate = false; }
                break;

            case St.Result:
                session.Update(dt, false, true);
                break;

            default:
                if (session != null) session.Update(dt, false, true);
                if (Input.GetKeyDown(KeyCode.Escape) && stateT > 0.1f)
                {
                    if (state == St.Title) { }
                    else if (state == St.Shop) Go(shopBack);
                    else if (state == St.Ending) Go(St.Title);
                    else Go(St.Title);
                }
                break;
        }
        if (session != null) session.UpdateCamera(cam, dt);
    }

    void FinishLevel(bool win)
    {
        resWin = win;
        resTime = session.timeUsed;
        resCoins = session.coinsEarned;
        resBonus = 0;
        resRecord = false;
        if (win)
        {
            resStars = session.Stars();
            resBonus = Mathf.FloorToInt(session.timeLeft / 2f) + resStars * 5;
            Save.Coins += resBonus;
            resRecord = Save.RecordClear(cur, resTime, resStars);
            if (Save.Unlocked < cur + 2) Save.Unlocked = Mathf.Min(levels.Length, cur + 2);
            Sfx.Play(Sfx.Win);
        }
        else Sfx.Play(Sfx.Lose);
        Go(St.Result);
    }

    // =================================================================
    //  GAMBAR UI
    // =================================================================
    void OnGUI()
    {
        PixelUI.Begin();
        float W = PixelUI.VW, H = PixelUI.VH;

        switch (state)
        {
            case St.Splash: DrawSplash(W, H); break;
            case St.Title: Dim(0.45f); DrawTitle(W, H); break;
            case St.LevelSelect: Dim(0.6f); DrawLevelSelect(W, H); break;
            case St.Shop: Dim(0.7f); DrawShop(W, H); break;
            case St.Edu: Dim(0.7f); DrawEdu(W, H); break;
            case St.HowTo: Dim(0.7f); DrawHowTo(W, H); break;
            case St.Settings: Dim(0.65f); DrawSettings(W, H); break;
            case St.Credits: Dim(0.7f); DrawCredits(W, H); break;
            case St.Briefing: DrawHUD(W, H); Dim(0.55f); DrawBriefing(W, H); break;
            case St.Countdown: DrawHUD(W, H); DrawCountdown(W, H); break;
            case St.Playing: DrawHUD(W, H); break;
            case St.Paused: DrawHUD(W, H); Dim(0.6f); DrawPause(W, H); break;
            case St.Result: Dim(0.65f); DrawResult(W, H); break;
            case St.Ending: Dim(0.55f); DrawEnding(W, H); break;
        }

        if (fade > 0) PixelUI.Rect(0, 0, W, H, new Color(0.05f, 0.06f, 0.12f, Mathf.Clamp01(fade)));
        PixelUI.End();
    }

    void Dim(float a) { PixelUI.Rect(0, 0, PixelUI.VW, PixelUI.VH, new Color(0.04f, 0.05f, 0.1f, a)); }

    static string Time2(float t)
    {
        int s = Mathf.Max(0, Mathf.CeilToInt(t));
        return (s / 60) + ":" + (s % 60).ToString("00");
    }

    static string Time2Exact(float t)
    {
        int cs = Mathf.Max(0, Mathf.RoundToInt(t * 10));
        int s = cs / 10;
        return (s / 60) + ":" + (s % 60).ToString("00") + "." + (cs % 10);
    }

    void CoinBadge(float W)
    {
        string c = "\x01 " + Save.Coins;
        float w = PixelUI.Width(c) + 10;
        PixelUI.Panel(W - w - 6, 6, w, 14, PixelUI.Navy, PixelUI.Ink);
        PixelUI.Text(W - w - 1, 9, c, PixelUI.Gold);
    }

    // ---------------- Splash: logo UNSRAT & identitas tim ----------------
    void DrawSplash(float W, float H)
    {
        PixelUI.Rect(0, 0, W, H, new Color32(16, 20, 38, 255));
        float a;
        if (stateT < 4f)
        {
            a = Mathf.Clamp01(stateT / 0.6f) * Mathf.Clamp01((4f - stateT) / 0.5f);
            float lh = Mathf.Min(120, H * 0.5f);
            float lw = Art.Logo != null ? lh * Art.Logo.width / Art.Logo.height : lh;
            float ly = H * 0.5f - lh * 0.5f - 30;
            if (Art.Logo != null) PixelUI.Tex(new Rect(W / 2 - lw / 2, ly, lw, lh), Art.Logo, new Color(1, 1, 1, a));
            PixelUI.TextC(W / 2, ly + lh + 10, "UNIVERSITAS SAM RATULANGI", new Color(1, 1, 1, a), 1);
            PixelUI.TextC(W / 2, ly + lh + 22, "Fakultas Teknik - Jurusan Teknik Elektro", new Color(0.75f, 0.8f, 0.95f, a), 1);
            PixelUI.TextC(W / 2, ly + lh + 33, "Program Studi Teknik Informatika", new Color(0.75f, 0.8f, 0.95f, a), 1);
        }
        else
        {
            float t = stateT - 4f;
            a = Mathf.Clamp01(t / 0.6f) * Mathf.Clamp01((4f - t) / 0.5f);
            float y = H / 2 - 62;
            PixelUI.TextC(W / 2, y, "Game Edukasi SDGs", new Color(PixelUI.Gold.r, PixelUI.Gold.g, PixelUI.Gold.b, a), 1);
            PixelUI.TextC(W / 2, y + 14, "Disusun oleh:", new Color(0.75f, 0.8f, 0.95f, a), 1);
            for (int i = 0; i < 2; i++)
            {
                float yy = y + 36 + i * 34;
                PixelUI.TextC(W / 2, yy, TeamNames[i], new Color(1, 1, 1, a), 1);
                PixelUI.TextC(W / 2, yy + 12, "NIM " + TeamNim[i], new Color(PixelUI.Sky.r, PixelUI.Sky.g, PixelUI.Sky.b, a), 1);
            }
            PixelUI.TextC(W / 2, y + 116, "Teknik Informatika - UNSRAT", new Color(0.75f, 0.8f, 0.95f, a), 1);
        }
        if (stateT > 1f) PixelUI.TextC(W / 2, H - 14, "Tekan tombol apa saja untuk lanjut", new Color(1, 1, 1, 0.35f + 0.25f * Mathf.Sin(stateT * 4)), 1, false);
    }

    // ---------------- Menu utama ----------------
    void DrawTitle(float W, float H)
    {
        float ty = Mathf.Max(10, H * 0.08f);
        float bob = Mathf.Round(Mathf.Sin(stateT * 2f) * 2f);
        PixelUI.TextC(W / 2 + 2, ty + 2 + bob, GameTitle, new Color(0, 0, 0, 0.5f), 4, false);
        PixelUI.TextC(W / 2, ty + bob, GameTitle, PixelUI.Green, 4, false);
        PixelUI.TextC(W / 2, ty + 36, GameSub, PixelUI.Gold, 2);
        PixelUI.TextC(W / 2, ty + 58, "Game edukasi kebersihan kota & SDGs", new Color(0.85f, 0.9f, 1f), 1);
        CoinBadge(W);

        string[] labels = { "MULAI", "TOKO", "EDUKASI SDGs", "CARA BERMAIN", "PENGATURAN", "KREDIT", "KELUAR" };
        float bw = 120, bh = 15, gap = 3;
        float by = ty + 74;
        float avail = H - by - 14;
        if (labels.Length * (bh + gap) > avail) { bh = 13; gap = 2; }
        for (int i = 0; i < labels.Length; i++)
        {
            var r = new Rect(Mathf.Round(W / 2 - bw / 2), Mathf.Round(by + i * (bh + gap)), bw, bh);
            if (PixelUI.Button(r, labels[i], true, i == 0 ? (Color?)new Color32(60, 140, 80, 255) : null))
            {
                switch (i)
                {
                    case 0: Go(St.LevelSelect); break;
                    case 1: shopBack = St.Title; Go(St.Shop); break;
                    case 2: eduPage = 0; Go(St.Edu); break;
                    case 3: Go(St.HowTo); break;
                    case 4: Go(St.Settings); break;
                    case 5: Go(St.Credits); break;
                    case 6: Application.Quit(); break;
                }
                return;
            }
        }
        PixelUI.Text(6, H - 11, "UNSRAT - Teknik Informatika", new Color(1, 1, 1, 0.5f), 1, false);
        PixelUI.TextR(W - 6, H - 11, "v1.0", new Color(1, 1, 1, 0.5f), 1, false);
    }

    // ---------------- Pilih level ----------------
    void DrawLevelSelect(float W, float H)
    {
        PixelUI.TextC(W / 2, 10, "PILIH LEVEL", PixelUI.Gold, 2);
        PixelUI.TextC(W / 2, 30, "Mode Time Attack: setor sampah sebanyak target sebelum waktu habis!", new Color(0.85f, 0.9f, 1f), 1);
        CoinBadge(W);

        int n = levels.Length;
        float gap = 6;
        float cw = Mathf.Min(110, (W - 20 - gap * (n - 1)) / n);
        float ch = Mathf.Min(140, H - 90);
        float x0 = Mathf.Round(W / 2 - (cw * n + gap * (n - 1)) / 2);
        float y0 = 46;
        for (int i = 0; i < n; i++)
        {
            var d = levels[i];
            bool unlocked = i < Save.Unlocked;
            var r = new Rect(x0 + i * (cw + gap), y0, cw, ch);
            bool click = PixelUI.Button(r, "", unlocked, new Color32(40, 56, 100, 255));
            bool focus = PixelUI.Sel == i;
            Color txt = focus ? PixelUI.Ink : Color.white;
            Color sub = focus ? new Color32(70, 60, 30, 255) : new Color32(180, 195, 230, 255);
            float off = focus ? -1 : 0;
            float cx = r.x + cw / 2, y = r.y + 6 + off;
            PixelUI.TextC(cx, y, "LEVEL " + d.id, unlocked ? txt : PixelUI.Gray, 1, !focus);
            y += 12;
            var nameLines = PixelUI.Wrap(d.name, cw - 8, 1);
            foreach (var ln in nameLines) { PixelUI.TextC(cx, y, ln, unlocked ? (focus ? PixelUI.Ink : PixelUI.Gold) : PixelUI.Gray, 1, !focus); y += 10; }
            y += 4;
            if (!unlocked)
            {
                PixelUI.TextC(cx, r.y + ch / 2, "TERKUNCI", PixelUI.Gray, 1);
                PixelUI.TextC(cx, r.y + ch / 2 + 12, "Selesaikan", PixelUI.Gray, 1);
                PixelUI.TextC(cx, r.y + ch / 2 + 22, "level " + i, PixelUI.Gray, 1);
            }
            else
            {
                PixelUI.Text(r.x + 6, y, "Target " + d.target, sub, 1, !focus); y += 10;
                PixelUI.Text(r.x + 6, y, "\x04 " + Time2(d.timeLimit), sub, 1, !focus); y += 10;
                PixelUI.Text(r.x + 6, y, d.sdg, sub, 1, !focus); y += 14;
                float best = Save.BestTime(i);
                PixelUI.Text(r.x + 6, y, "Rekor:", sub, 1, !focus); y += 10;
                PixelUI.Text(r.x + 6, y, best > 0 ? Time2Exact(best) : "-", txt, 1, !focus); y += 12;
                int st = Save.Stars(i);
                string stars = "";
                for (int k = 0; k < 3; k++) stars += k < st ? "\x02" : "\x06";
                PixelUI.TextC(cx, r.y + ch - 14 + off, stars, PixelUI.Gold, 1);
            }
            if (click) { StartLevel(i); return; }
        }
        float by = y0 + ch + 10;
        if (PixelUI.Button(new Rect(W / 2 - 126, by, 120, 15), "TOKO")) { shopBack = St.LevelSelect; Go(St.Shop); return; }
        if (PixelUI.Button(new Rect(W / 2 + 6, by, 120, 15), "KEMBALI")) { Go(St.Title); return; }
    }

    // ---------------- Toko ----------------
    void DrawShop(float W, float H)
    {
        PixelUI.TextC(W / 2, 8, "TOKO ALAT KEBERSIHAN", PixelUI.Gold, 2);
        CoinBadge(W);
        float pw = Mathf.Min(420, W - 16);
        float px = Mathf.Round(W / 2 - pw / 2);
        float y = 26;
        float rowH = Mathf.Min(30, (H - 26 - 34) / Content.Shop.Length);
        for (int i = 0; i < Content.Shop.Length; i++)
        {
            var it = Content.Shop[i];
            bool owned = !it.consumable && Save.Owns(it.key);
            bool maxed = it.consumable && Save.Hourglass >= 3;
            PixelUI.Panel(px, y, pw, rowH - 2, new Color32(30, 40, 74, 235), PixelUI.Ink);
            PixelUI.Rect(px + 4, y + 4, 18, 18, new Color32(20, 26, 50, 255));
            PixelUI.Tex(new Rect(px + 5, y + 5, 16, 16), Art.ShopIcons[i], Color.white);
            PixelUI.Text(px + 28, y + 3, it.name, PixelUI.Gold);
            string tag = it.consumable ? "  (punya " + Save.Hourglass + ")" : "";
            PixelUI.Text(px + 28 + PixelUI.Width(it.name), y + 3, tag, PixelUI.Sky);
            var lines = PixelUI.Wrap(it.desc, pw - 28 - 78, 1);
            for (int k = 0; k < Mathf.Min(2, lines.Count); k++) PixelUI.Text(px + 28, y + 12 + k * 8, lines[k], new Color(0.85f, 0.88f, 0.95f));
            string label = owned ? "DIMILIKI" : (maxed ? "MAKS" : "\x01 " + it.price);
            bool can = !owned && !maxed;
            if (PixelUI.Button(new Rect(px + pw - 72, y + (rowH - 2) / 2 - 7, 66, 14), label, can, Save.Coins >= it.price ? (Color?)new Color32(60, 140, 80, 255) : (Color?)new Color32(120, 60, 60, 255)))
            {
                if (Save.Coins < it.price)
                {
                    shopMsg = "Koin belum cukup! Kumpulkan sampah di level untuk mendapat koin."; shopMsgColor = PixelUI.Red; shopMsgT = 3f;
                    Sfx.Play(Sfx.Error);
                }
                else
                {
                    Save.Coins -= it.price;
                    if (it.consumable) Save.Hourglass = Save.Hourglass + 1; else Save.SetOwn(it.key);
                    shopMsg = "Berhasil membeli " + it.name + "!"; shopMsgColor = PixelUI.Green; shopMsgT = 3f;
                    Sfx.Play(Sfx.Buy);
                }
            }
            y += rowH;
        }
        if (shopMsgT > 0) PixelUI.TextC(W / 2, y + 2, shopMsg, shopMsgColor, 1);
        else PixelUI.TextC(W / 2, y + 2, "Alat aktif: " + Save.ToolName + "  |  Kapasitas: " + Save.Capacity, new Color(0.8f, 0.85f, 1f), 1);
        if (PixelUI.Button(new Rect(W / 2 - 60, H - 20, 120, 15), "KEMBALI"))
        {
            if (shopBack == St.LevelSelect) ToMenu(St.LevelSelect); else Go(shopBack);
        }
    }

    // ---------------- Edukasi SDGs ----------------
    void DrawEdu(float W, float H)
    {
        var p = Content.Edu[eduPage];
        float pw = Mathf.Min(400, W - 20), ph = H - 44;
        float px = Mathf.Round(W / 2 - pw / 2), py = 8;
        PixelUI.Panel(px, py, pw, ph, new Color32(248, 244, 228, 255), PixelUI.Ink);
        PixelUI.Rect(px + 1, py + 1, pw - 2, 22, p.color);
        PixelUI.Text(px + 8, py + 4, "EDUKASI SDGs", new Color(1, 1, 1, 0.8f), 1);
        PixelUI.Text(px + 8, py + 13, p.title, Color.white, 1);
        PixelUI.TextR(px + pw - 8, py + 8, (eduPage + 1) + "/" + Content.Edu.Length, Color.white, 1);
        PixelUI.Para(px + 10, py + 30, pw - 20, p.body, PixelUI.Ink, 1, 2);
        float by = H - 30;
        bool first = eduPage == 0, last = eduPage == Content.Edu.Length - 1;
        if (PixelUI.Button(new Rect(W / 2 - 190 / 2 - 70, by, 90, 15), "< SEBELUMNYA", !first)) { eduPage--; return; }
        if (PixelUI.Button(new Rect(W / 2 - 45, by, 90, 15), "KEMBALI")) { Go(St.Title); return; }
        if (PixelUI.Button(new Rect(W / 2 + 190 / 2 - 20, by, 90, 15), "BERIKUTNYA >", !last)) { eduPage++; return; }
    }

    // ---------------- Cara bermain ----------------
    void DrawHowTo(float W, float H)
    {
        float pw = Mathf.Min(410, W - 16), px = Mathf.Round(W / 2 - pw / 2);
        PixelUI.TextC(W / 2, 8, "CARA BERMAIN", PixelUI.Gold, 2);
        PixelUI.Panel(px, 28, pw, H - 56, new Color32(30, 40, 74, 240), PixelUI.Ink);
        float y = 34;
        y += PixelUI.Para(px + 8, y, pw - 16, "Kamu adalah petugas kebersihan kota. Pungut sampah yang berserakan, lalu setor ke TPS (kotak hijau bertuliskan TPS) sebelum waktu habis!", Color.white) + 4;
        foreach (var s in Content.HowTo) { PixelUI.Text(px + 10, y, "\x05 " + s, PixelUI.Sky); y += 10; }
        y += 4;
        y += PixelUI.Para(px + 8, y, pw - 16, "Sampah yang disetor memberi koin. Belanjakan di TOKO untuk alat yang lebih hebat. Selesai lebih cepat = lebih banyak bintang!", new Color(0.9f, 0.9f, 0.8f)) + 4;
        PixelUI.Text(px + 10, y, "Jenis sampah:", PixelUI.Gold);
        float xx = px + 10 + PixelUI.Width("Jenis sampah: ");
        for (int c = 0; c < 3; c++)
        {
            PixelUI.Rect(xx, y + 1, 6, 6, Content.CategoryColors[c]);
            PixelUI.Text(xx + 9, y, Content.CategoryNames[c], Content.CategoryColors[c]);
            xx += PixelUI.Width(Content.CategoryNames[c]) + 20;
        }
        if (PixelUI.Button(new Rect(W / 2 - 60, H - 22, 120, 15), "KEMBALI")) Go(St.Title);
    }

    // ---------------- Pengaturan ----------------
    void DrawSettings(float W, float H)
    {
        PixelUI.TextC(W / 2, 14, "PENGATURAN", PixelUI.Gold, 2);
        float bw = 170, x = Mathf.Round(W / 2 - bw / 2), y = 46;
        if (PixelUI.Button(new Rect(x, y, bw, 16), "MUSIK: " + (Save.Music ? "NYALA" : "MATI"))) { Save.Music = !Save.Music; Sfx.RefreshMusic(false); }
        y += 22;
        if (PixelUI.Button(new Rect(x, y, bw, 16), "EFEK SUARA: " + (Save.Sound ? "NYALA" : "MATI"))) { Save.Sound = !Save.Sound; }
        y += 22;
        if (PixelUI.Button(new Rect(x, y, bw, 16), "LAYAR PENUH: " + (Screen.fullScreen ? "YA" : "TIDAK")))
        {
            if (Screen.fullScreen) Screen.SetResolution(1280, 720, FullScreenMode.Windowed);
            else Screen.SetResolution(Screen.currentResolution.width, Screen.currentResolution.height, FullScreenMode.FullScreenWindow);
        }
        y += 22;
        if (PixelUI.Button(new Rect(x, y, bw, 16), confirmReset ? "YAKIN? KLIK LAGI" : "HAPUS PROGRES", true, confirmReset ? (Color?)new Color32(170, 60, 60, 255) : null))
        {
            if (!confirmReset) confirmReset = true;
            else { Save.ResetAll(); confirmReset = false; shopMsg = "Progres dihapus."; shopMsgT = 2f; shopMsgColor = PixelUI.Red; }
        }
        y += 22;
        if (shopMsgT > 0) PixelUI.TextC(W / 2, y, shopMsg, shopMsgColor);
        if (PixelUI.Button(new Rect(x, H - 30, bw, 16), "KEMBALI")) Go(St.Title);
    }

    // ---------------- Kredit ----------------
    void DrawCredits(float W, float H)
    {
        PixelUI.TextC(W / 2, 8, "KREDIT", PixelUI.Gold, 2);
        float pw = Mathf.Min(400, W - 16), px = Mathf.Round(W / 2 - pw / 2);
        PixelUI.Panel(px, 28, pw, H - 56, new Color32(30, 40, 74, 240), PixelUI.Ink);
        float lh = Mathf.Min(40, (H - 56) * 0.25f);
        if (Art.Logo != null)
        {
            float lw = lh * Art.Logo.width / Art.Logo.height;
            PixelUI.Tex(new Rect(px + 8, 34, lw, lh), Art.Logo, Color.white);
        }
        PixelUI.Text(px + 8 + lh * 1.2f + 6, 38, GameTitle + ": " + GameSub, PixelUI.Green);
        PixelUI.Text(px + 8 + lh * 1.2f + 6, 50, "Game Edukasi SDGs - Teknik Informatika UNSRAT", Color.white);
        float y = 34 + lh + 8;
        for (int i = 0; i < 2; i++)
        {
            PixelUI.Text(px + 10, y, TeamNames[i], PixelUI.Gold);
            PixelUI.Text(px + 10, y + 10, "NIM " + TeamNim[i] + "  -  " + TeamRole[i], PixelUI.Sky);
            y += 24;
        }
        y += 2;
        y += PixelUI.Para(px + 10, y, pw - 20, "Dibuat dengan Unity 2021.3 (C#). Seluruh grafis pixel art, font, musik, dan efek suara dibuat secara prosedural di dalam kode. Logo milik Universitas Sam Ratulangi.", new Color(0.85f, 0.88f, 0.95f));
        if (PixelUI.Button(new Rect(W / 2 - 60, H - 22, 120, 15), "KEMBALI")) Go(St.Title);
    }

    // ---------------- Briefing sebelum level ----------------
    void DrawBriefing(float W, float H)
    {
        var d = levels[cur];
        float pw = Mathf.Min(380, W - 20);
        float px = Mathf.Round(W / 2 - pw / 2);
        string story = Content.Briefing[cur];
        float sh = PixelUI.ParaHeight(story, pw - 20);
        float ph = 70 + sh + 50;
        float py = Mathf.Round(H / 2 - ph / 2);
        PixelUI.Panel(px, py, pw, ph, new Color32(30, 40, 74, 245), PixelUI.Ink);
        PixelUI.Text(px + 10, py + 8, "LEVEL " + d.id + "  -  " + d.sdg, PixelUI.Sky);
        PixelUI.Text(px + 10, py + 20, d.name, PixelUI.Gold, 2);
        float y = py + 42;
        y += PixelUI.Para(px + 10, y, pw - 20, story, Color.white) + 6;
        PixelUI.Text(px + 10, y, "\x0e Target: setor " + d.target + " sampah ke TPS", PixelUI.Green); y += 11;
        string tl = "\x04 Waktu: " + Time2(d.timeLimit);
        if (Save.Hourglass > 0) tl += "  (+20 detik Jam Pasir)";
        PixelUI.Text(px + 10, y, tl, PixelUI.Green); y += 11;
        PixelUI.Text(px + 10, y, "Alat: " + Save.ToolName + "   Kapasitas: " + Save.Capacity + (Save.Owns("robot") ? "   +Robot" : ""), new Color(0.8f, 0.85f, 1f)); y += 14;
        if (PixelUI.Button(new Rect(px + pw / 2 - 124, y, 120, 15), "MULAI!", true, new Color32(60, 140, 80, 255)))
        {
            if (Save.Hourglass > 0) { Save.Hourglass = Save.Hourglass - 1; session.ApplyBonusTime(20); }
            session.Begin();
            lastBeep = -1;
            Go(St.Countdown);
            fade = 0;
            return;
        }
        if (PixelUI.Button(new Rect(px + pw / 2 + 4, y, 120, 15), "KEMBALI")) { ToMenu(St.LevelSelect); return; }
    }

    void DrawCountdown(float W, float H)
    {
        int n = 3 - Mathf.FloorToInt(stateT / 0.8f);
        string s = n >= 1 ? n.ToString() : "AYO!";
        float k = (stateT % 0.8f) / 0.8f;
        PixelUI.TextC(W / 2, H / 2 - 24, s, new Color(1, 1, 1, 1 - k * 0.6f), 6);
    }

    // ---------------- HUD saat bermain ----------------
    void DrawHUD(float W, float H)
    {
        var s = session;
        if (s == null || s.demo) return;
        var d = levels[cur];

        // teks melayang di dunia
        foreach (var f in s.floats)
        {
            var v = PixelUI.WorldToVirtual(cam, f.pos);
            float a = Mathf.Clamp01((f.life - f.t) / 0.4f);
            PixelUI.TextC(v.x, v.y - 4, f.text, new Color(f.color.r, f.color.g, f.color.b, a), 1);
        }
        // indikator warga
        foreach (var l in s.litterers)
        {
            var v = PixelUI.WorldToVirtual(cam, l.pos + Vector2.up * 0.75f);
            if (l.converted) { PixelUI.TextC(v.x, v.y - 6, "\x03", PixelUI.Green, 1); continue; }
            if (l.progress > 0.01f)
            {
                PixelUI.Bar(v.x - 14, v.y - 6, 28, 5, l.progress, PixelUI.Green, PixelUI.Navy);
                PixelUI.TextC(v.x, v.y - 16, "Mengingatkan...", Color.white, 1);
            }
            else if (l.alertT > 0) PixelUI.TextC(v.x, v.y - 8, "!", PixelUI.Red, 2);
        }
        // petunjuk ambil
        if (s.player != null && Save.ToolTier < 2 && state == St.Playing)
        {
            float r = Save.Owns("sapu") ? 1.8f : 1.05f;
            bool near = false;
            foreach (var t in s.trash) if (t.alive && Vector2.Distance(t.pos, s.player.pos) <= r) { near = true; break; }
            if (near && s.carried.Count < s.capacity)
            {
                var v = PixelUI.WorldToVirtual(cam, s.player.pos + Vector2.up * 0.9f);
                PixelUI.TextC(v.x, v.y - 8, "[SPASI]", new Color(1, 1, 1, 0.6f + 0.4f * Mathf.Sin(Time.time * 8)), 1);
            }
        }
        if (s.stun > 0 && s.player != null)
        {
            var v = PixelUI.WorldToVirtual(cam, s.player.pos + Vector2.up * 0.9f);
            PixelUI.TextC(v.x, v.y - 8, "@ @", PixelUI.Gold, 1);
        }

        // bar atas
        PixelUI.Rect(0, 0, W, 20, new Color(0.05f, 0.06f, 0.12f, 0.8f));
        PixelUI.Rect(0, 20, W, 1, PixelUI.Ink);
        PixelUI.Text(6, 6, "LV" + d.id + " " + d.name, Color.white);
        float tl = state == St.Briefing || state == St.Countdown ? s.timeLimit : s.timeLeft;
        bool danger = tl < 20f && state == St.Playing;
        Color tc = danger ? (((int)(Time.time * 4)) % 2 == 0 ? PixelUI.Red : Color.white) : Color.white;
        PixelUI.TextC(W / 2, 3, "\x04" + Time2(tl), tc, 2);
        string coin = "\x01 " + Save.Coins;
        PixelUI.TextR(W - 6, 6, coin, PixelUI.Gold);

        // panel kiri
        float px = 4, py = 25;
        PixelUI.Panel(px, py, 112, 46, new Color(0.08f, 0.1f, 0.2f, 0.85f), PixelUI.Ink);
        bool full = s.carried.Count >= s.capacity;
        PixelUI.Text(px + 5, py + 4, "Kantong " + s.carried.Count + "/" + s.capacity, full ? PixelUI.Red : Color.white);
        PixelUI.Bar(px + 5, py + 13, 102, 5, (float)s.carried.Count / s.capacity, full ? PixelUI.Red : PixelUI.Sky, PixelUI.Navy);
        PixelUI.Text(px + 5, py + 21, "TPS " + s.deposited + "/" + d.target, PixelUI.Green);
        PixelUI.Bar(px + 5, py + 30, 102, 5, (float)s.deposited / d.target, PixelUI.Green, PixelUI.Navy);
        PixelUI.Text(px + 5, py + 37, Save.ToolName, new Color(0.75f, 0.8f, 0.95f));
        if (full && state == St.Playing)
            PixelUI.Text(px + 2, py + 50, "Kantong penuh! Cari TPS", ((int)(Time.time * 3)) % 2 == 0 ? PixelUI.Red : Color.white);

        // minimap
        DrawMinimap(W, s);

        // toast fakta / info
        if (s.toastT > 0 && state == St.Playing)
        {
            float tw = Mathf.Min(360, W - 16);
            var lines = PixelUI.Wrap(s.toast, tw - 16, 1);
            float th = lines.Count * 10 + 8;
            float tx = Mathf.Round(W / 2 - tw / 2), ty = H - th - 6;
            float a = Mathf.Clamp01(s.toastT / 0.4f);
            PixelUI.Rect(tx, ty, tw, th, new Color(0.06f, 0.08f, 0.16f, 0.88f * a));
            PixelUI.Rect(tx, ty, 3, th, new Color(s.toastColor.r, s.toastColor.g, s.toastColor.b, a));
            for (int i = 0; i < lines.Count; i++) PixelUI.Text(tx + 8, ty + 5 + i * 10, lines[i], new Color(1, 1, 1, a));
        }
        if (state == St.Playing && s.timeUsed < 4f && s.toastT <= 0)
            PixelUI.TextC(W / 2, H - 16, "WASD/Panah: gerak   SPASI: pungut   ESC: jeda", new Color(1, 1, 1, Mathf.Clamp01(4f - s.timeUsed)), 1);
    }

    void DrawMinimap(float W, Session s)
    {
        var w = s.world;
        float mw = 84, mh = Mathf.Round(mw * w.H / w.W);
        float mx = Mathf.Round(W - mw - 6), my = 25;
        PixelUI.Rect(mx - 2, my - 2, mw + 4, mh + 4, PixelUI.Ink);
        PixelUI.Tex(new Rect(mx, my, mw, mh), w.tex, Color.white);
        PixelUI.Rect(mx, my, mw, mh, new Color(0, 0, 0, 0.2f));
        float kx = mw / w.W, ky = mh / w.H;
        foreach (var t in s.trash) if (t.alive) PixelUI.Rect(mx + t.pos.x * kx - 1, my + (w.H - t.pos.y) * ky - 1, 2, 2, PixelUI.Gold);
        bool full = s.carried.Count >= s.capacity;
        foreach (var dp in w.depots)
        {
            float sz = full ? 4 + Mathf.PingPong(Time.time * 6, 2) : 4;
            PixelUI.Rect(mx + dp.x * kx - sz / 2, my + (w.H - dp.y) * ky - sz / 2, sz, sz, PixelUI.Green);
        }
        foreach (var l in s.litterers) PixelUI.Rect(mx + l.pos.x * kx - 1, my + (w.H - l.pos.y) * ky - 1, 3, 3, l.converted ? PixelUI.Sky : (Color)new Color32(230, 90, 220, 255));
        foreach (var c in s.cars) PixelUI.Rect(mx + c.pos.x * kx - 1, my + (w.H - c.pos.y) * ky - 1, 2, 2, new Color(1, 0.4f, 0.4f, 0.8f));
        if (s.player != null && ((int)(Time.time * 5)) % 3 != 0)
            PixelUI.Rect(mx + s.player.pos.x * kx - 2, my + (w.H - s.player.pos.y) * ky - 2, 4, 4, Color.white);
        PixelUI.Text(mx, my + mh + 4, "\x0e", PixelUI.Gold); PixelUI.Text(mx + 8, my + mh + 4, "sampah", new Color(1, 1, 1, 0.7f));
        PixelUI.Rect(mx + 1, my + mh + 16, 5, 5, PixelUI.Green); PixelUI.Text(mx + 8, my + mh + 14, "TPS", new Color(1, 1, 1, 0.7f));
    }

    // ---------------- Jeda ----------------
    void DrawPause(float W, float H)
    {
        float pw = 160, ph = 100, px = Mathf.Round(W / 2 - pw / 2), py = Mathf.Round(H / 2 - ph / 2);
        PixelUI.Panel(px, py, pw, ph, new Color32(30, 40, 74, 245), PixelUI.Ink);
        PixelUI.TextC(W / 2, py + 8, "JEDA", PixelUI.Gold, 2);
        if (PixelUI.Button(new Rect(px + 20, py + 30, pw - 40, 15), "LANJUTKAN")) { state = St.Playing; return; }
        if (PixelUI.Button(new Rect(px + 20, py + 50, pw - 40, 15), "ULANGI LEVEL")) { StartLevel(cur); return; }
        if (PixelUI.Button(new Rect(px + 20, py + 70, pw - 40, 15), "MENU UTAMA")) { ToMenu(St.Title); return; }
    }

    // ---------------- Hasil level ----------------
    void DrawResult(float W, float H)
    {
        var d = levels[cur];
        float pw = Mathf.Min(420, W - 12), ph = Mathf.Min(220, H - 12);
        float px = Mathf.Round(W / 2 - pw / 2), py = Mathf.Round(H / 2 - ph / 2);
        PixelUI.Panel(px, py, pw, ph, new Color32(30, 40, 74, 245), PixelUI.Ink);
        PixelUI.TextC(W / 2, py + 8, resWin ? "LEVEL SELESAI!" : "WAKTU HABIS!", resWin ? PixelUI.Green : PixelUI.Red, 2);
        PixelUI.TextC(W / 2, py + 26, d.name, PixelUI.Gold, 1);

        float lx = px + 10, y = py + 42;
        float colW = 150;
        if (resWin)
        {
            string stars = "";
            for (int k = 0; k < 3; k++) stars += k < resStars ? "\x02" : "\x06";
            PixelUI.Text(lx, y, stars, PixelUI.Gold, 3); y += 30;
            PixelUI.Text(lx, y, "Waktu: " + Time2Exact(resTime), Color.white); y += 10;
            if (resRecord) { PixelUI.Text(lx, y, "REKOR BARU!", ((int)(Time.time * 4)) % 2 == 0 ? PixelUI.Gold : Color.white); y += 10; }
            else { PixelUI.Text(lx, y, "Rekor: " + Time2Exact(Save.BestTime(cur)), PixelUI.Sky); y += 10; }
        }
        else
        {
            PixelUI.Text(lx, y, "Jangan menyerah!", PixelUI.Gold); y += 12;
            y += PixelUI.Para(lx, y, colW, "Beli alat di TOKO agar lebih cepat, lalu coba lagi.", Color.white) + 4;
        }
        PixelUI.Text(lx, y, "Disetor: " + session.deposited + "/" + d.target, PixelUI.Green); y += 10;
        PixelUI.Text(lx, y, "Warga diingatkan: " + session.converted, PixelUI.Green); y += 10;
        PixelUI.Text(lx, y, "Koin: +" + resCoins + (resBonus > 0 ? " +" + resBonus + " bonus" : ""), PixelUI.Gold); y += 10;

        // kolom kanan: mengapa penting
        float rx = px + colW + 20, rw = pw - colW - 30;
        PixelUI.Rect(rx - 6, py + 40, 1, ph - 70, new Color(1, 1, 1, 0.2f));
        PixelUI.Text(rx, py + 42, "Mengapa ini penting?", PixelUI.Sky);
        PixelUI.Para(rx, py + 54, rw, Content.WhyItMatters[cur], Color.white);

        float by = py + ph - 22;
        bool lastLevel = cur == levels.Length - 1;
        float bw = 90, gap = 6;
        int nb = 3;
        float bx = Mathf.Round(W / 2 - (bw * nb + gap * (nb - 1)) / 2);
        if (resWin)
        {
            if (PixelUI.Button(new Rect(bx, by, bw, 15), lastLevel ? "TAMAT >" : "LANJUT >", true, new Color32(60, 140, 80, 255)))
            {
                if (lastLevel) { if (session != null) session.Destroy(); session = new Session(3, levels[3], true); session.SnapCamera(cam); Sfx.PlayMusic(false); Go(St.Ending); }
                else StartLevel(cur + 1);
                return;
            }
        }
        else if (PixelUI.Button(new Rect(bx, by, bw, 15), "ULANGI", true, new Color32(60, 140, 80, 255))) { StartLevel(cur); return; }
        if (PixelUI.Button(new Rect(bx + bw + gap, by, bw, 15), "TOKO")) { shopBack = St.LevelSelect; EnsureDemo(0); Sfx.PlayMusic(false); Go(St.Shop); return; }
        if (PixelUI.Button(new Rect(bx + (bw + gap) * 2, by, bw, 15), resWin ? "ULANGI" : "MENU"))
        {
            if (resWin) StartLevel(cur); else ToMenu(St.Title);
            return;
        }
    }

    // ---------------- Tamat ----------------
    void DrawEnding(float W, float H)
    {
        PixelUI.TextC(W / 2, 14, "SELAMAT!", PixelUI.Gold, 3);
        int total = 0;
        for (int i = 0; i < levels.Length; i++) total += Save.Stars(i);
        float pw = Mathf.Min(380, W - 20), px = Mathf.Round(W / 2 - pw / 2);
        string msg = "Taman, pasar, pusat kota, dan pantai kini bersih berkat kerja kerasmu!\n\nIngat: kota yang bersih bukan hanya tugas petugas kebersihan. Dengan membuang sampah pada tempatnya, memilah sampah, dan mengurangi plastik sekali pakai, kita semua ikut mewujudkan SDGs: kota berkelanjutan, hidup sehat, iklim terjaga, dan laut yang lestari.";
        float ph = PixelUI.ParaHeight(msg, pw - 20) + 34;
        PixelUI.Panel(px, 44, pw, ph, new Color32(30, 40, 74, 240), PixelUI.Ink);
        PixelUI.Para(px + 10, 52, pw - 20, msg, Color.white);
        PixelUI.TextC(W / 2, 44 + ph - 14, "Total bintang: " + total + "/" + (levels.Length * 3), PixelUI.Gold);
        float by = Mathf.Min(H - 22, 44 + ph + 10);
        if (PixelUI.Button(new Rect(W / 2 - 126, by, 120, 15), "KREDIT")) { EnsureDemo(0); Go(St.Credits); return; }
        if (PixelUI.Button(new Rect(W / 2 + 6, by, 120, 15), "MENU UTAMA")) { ToMenu(St.Title); return; }
    }
}
