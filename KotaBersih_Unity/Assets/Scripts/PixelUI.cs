using System.Collections.Generic;
using UnityEngine;

// Sistem UI pixel-art sederhana di atas IMGUI.
// Semua koordinat memakai "piksel virtual" (layar dibagi skala bulat S) agar tetap tajam.
public static class PixelUI
{
    public static int S = 1;
    public static float VW = 480, VH = 270;
    public static Texture2D White;
    static Texture2D font;
    static readonly Dictionary<char, Rect> uv = new Dictionary<char, Rect>();
    const int CW = 6, CH = 9; // ukuran sel glyph (termasuk jarak)

    // Navigasi menu (mouse + keyboard)
    public static Vector2 Mouse;
    public static bool MouseMoved;
    public static int Sel;
    public static bool Activate;
    public static int Count;
    public static int LastCount = 1;

    public static readonly Color Ink = new Color32(20, 22, 38, 255);
    public static readonly Color Paper = new Color32(244, 240, 222, 255);
    public static readonly Color Navy = new Color32(32, 44, 82, 255);
    public static readonly Color NavyLight = new Color32(58, 78, 130, 255);
    public static readonly Color Gold = new Color32(255, 204, 64, 255);
    public static readonly Color Green = new Color32(92, 196, 96, 255);
    public static readonly Color Red = new Color32(232, 82, 72, 255);
    public static readonly Color Gray = new Color32(150, 150, 160, 255);
    public static readonly Color Sky = new Color32(120, 200, 240, 255);

    public static void Init()
    {
        White = new Texture2D(1, 1, TextureFormat.RGBA32, false);
        White.SetPixel(0, 0, Color.white);
        White.Apply();

        var keys = new List<char>(FontData.Glyphs.Keys);
        int cols = 16;
        int rows = (keys.Count + cols - 1) / cols;
        int tw = cols * CW, th = rows * CH;
        font = new Texture2D(tw, th, TextureFormat.RGBA32, false);
        font.filterMode = FilterMode.Point;
        font.wrapMode = TextureWrapMode.Clamp;
        var px = new Color32[tw * th];
        for (int i = 0; i < px.Length; i++) px[i] = new Color32(255, 255, 255, 0);
        for (int i = 0; i < keys.Count; i++)
        {
            int cx = i % cols, cy = i / cols;
            string g = FontData.Glyphs[keys[i]];
            for (int r = 0; r < 8; r++)
                for (int c = 0; c < 5; c++)
                    if (g[r * 5 + c] == '#')
                    {
                        int x = cx * CW + c;
                        int y = th - 1 - (cy * CH + r);
                        px[y * tw + x] = new Color32(255, 255, 255, 255);
                    }
            uv[keys[i]] = new Rect((float)(cx * CW) / tw, (float)(th - (cy * CH + 8)) / th, 5f / tw, 8f / th);
        }
        font.SetPixels32(px);
        font.Apply();
    }

    // Dipanggil di awal setiap OnGUI
    public static void Begin()
    {
        S = Mathf.Max(1, Mathf.FloorToInt(Screen.height / 240f));
        VW = Screen.width / (float)S;
        VH = Screen.height / (float)S;
        GUI.matrix = Matrix4x4.Scale(new Vector3(S, S, 1));
        Mouse = new Vector2(Input.mousePosition.x / S, (Screen.height - Input.mousePosition.y) / S);
        Count = 0;
    }

    public static void End()
    {
        if (Event.current.type == EventType.Repaint)
        {
            LastCount = Mathf.Max(1, Count);
            Activate = false;
        }
        GUI.color = Color.white;
    }

    public static bool IsRepaint { get { return Event.current.type == EventType.Repaint; } }

    // ---------- Primitif ----------
    public static void Rect(float x, float y, float w, float h, Color c)
    {
        if (!IsRepaint) return;
        GUI.color = c;
        GUI.DrawTexture(new Rect(x, y, w, h), White);
        GUI.color = Color.white;
    }

    public static void Tex(Rect r, Texture t, Color c)
    {
        if (!IsRepaint || t == null) return;
        GUI.color = c;
        GUI.DrawTexture(r, t, ScaleMode.StretchToFill, true);
        GUI.color = Color.white;
    }

    public static void Frame(float x, float y, float w, float h, Color c, int t = 1)
    {
        Rect(x, y, w, t, c); Rect(x, y + h - t, w, t, c);
        Rect(x, y, t, h, c); Rect(x + w - t, y, t, h, c);
    }

    public static void Panel(float x, float y, float w, float h, Color fill, Color border)
    {
        Rect(x + 2, y + 2, w, h, new Color(0, 0, 0, 0.35f));
        Rect(x, y, w, h, fill);
        Frame(x, y, w, h, border, 1);
        Rect(x + 1, y + 1, w - 2, 1, new Color(1, 1, 1, 0.18f));
    }

    public static void Bar(float x, float y, float w, float h, float t, Color fg, Color bg)
    {
        t = Mathf.Clamp01(t);
        Rect(x, y, w, h, Ink);
        Rect(x + 1, y + 1, w - 2, h - 2, bg);
        Rect(x + 1, y + 1, (w - 2) * t, h - 2, fg);
        Rect(x + 1, y + 1, (w - 2) * t, 1, new Color(1, 1, 1, 0.3f));
    }

    // ---------- Teks ----------
    public static float Width(string s, int size = 1)
    {
        if (string.IsNullOrEmpty(s)) return 0;
        return s.Length * CW * size - size;
    }

    public static void Text(float x, float y, string s, Color c, int size = 1, bool shadow = true)
    {
        if (!IsRepaint || string.IsNullOrEmpty(s)) return;
        if (shadow) DrawRaw(x + size, y + size, s, new Color(0, 0, 0, c.a * 0.75f), size);
        DrawRaw(x, y, s, c, size);
    }

    public static void TextC(float cx, float y, string s, Color c, int size = 1, bool shadow = true)
    {
        Text(Mathf.Round(cx - Width(s, size) / 2f), y, s, c, size, shadow);
    }

    public static void TextR(float rx, float y, string s, Color c, int size = 1, bool shadow = true)
    {
        Text(Mathf.Round(rx - Width(s, size)), y, s, c, size, shadow);
    }

    static void DrawRaw(float x, float y, string s, Color c, int size)
    {
        GUI.color = c;
        float cx = x;
        for (int i = 0; i < s.Length; i++)
        {
            Rect r;
            if (uv.TryGetValue(s[i], out r) && s[i] != ' ')
                GUI.DrawTextureWithTexCoords(new Rect(cx, y, 5 * size, 8 * size), font, r, true);
            cx += CW * size;
        }
        GUI.color = Color.white;
    }

    public static List<string> Wrap(string text, float maxW, int size = 1)
    {
        var lines = new List<string>();
        int maxChars = Mathf.Max(1, Mathf.FloorToInt((maxW + size) / (CW * size)));
        foreach (var para in text.Split('\n'))
        {
            if (para.Length == 0) { lines.Add(""); continue; }
            string cur = "";
            foreach (var word in para.Split(' '))
            {
                string w = word;
                while (w.Length > maxChars)
                {
                    if (cur.Length > 0) { lines.Add(cur); cur = ""; }
                    lines.Add(w.Substring(0, maxChars));
                    w = w.Substring(maxChars);
                }
                if (cur.Length == 0) cur = w;
                else if (cur.Length + 1 + w.Length <= maxChars) cur += " " + w;
                else { lines.Add(cur); cur = w; }
            }
            lines.Add(cur);
        }
        return lines;
    }

    // Menggambar paragraf; mengembalikan tinggi yang dipakai
    public static float Para(float x, float y, float maxW, string text, Color c, int size = 1, float lineGap = 2)
    {
        var lines = Wrap(text, maxW, size);
        float lh = CH * size + lineGap - 1;
        for (int i = 0; i < lines.Count; i++) Text(x, y + i * lh, lines[i], c, size);
        return lines.Count * lh;
    }

    public static float ParaHeight(string text, float maxW, int size = 1, float lineGap = 2)
    {
        return Wrap(text, maxW, size).Count * (CH * size + lineGap - 1);
    }

    // ---------- Tombol ----------
    public static bool Button(Rect r, string label, bool enabled = true, Color? accent = null)
    {
        int idx = Count++;
        bool hover = r.Contains(Mouse);
        if (hover && MouseMoved) Sel = idx;
        bool focus = Sel == idx;

        if (IsRepaint)
        {
            Color fill = !enabled ? (Color)new Color32(60, 62, 72, 255) : (focus ? Gold : (accent ?? NavyLight));
            Color txt = !enabled ? Gray : (focus ? Ink : Color.white);
            float off = focus ? -1 : 0;
            Rect(r.x + 2, r.y + 2, r.width, r.height, new Color(0, 0, 0, 0.45f));
            Rect(r.x, r.y + off, r.width, r.height, fill);
            Frame(r.x, r.y + off, r.width, r.height, Ink, 1);
            Rect(r.x + 1, r.y + 1 + off, r.width - 2, 1, new Color(1, 1, 1, 0.35f));
            Rect(r.x + 1, r.y + r.height - 2 + off, r.width - 2, 1, new Color(0, 0, 0, 0.25f));
            Text(Mathf.Round(r.x + (r.width - Width(label)) / 2f), Mathf.Round(r.y + (r.height - 8) / 2f + off), label, txt, 1, !focus);
            if (focus && enabled) Text(r.x - 9, Mathf.Round(r.y + (r.height - 8) / 2f), "\x05", Gold, 1);
        }

        if (!enabled) return false;
        Event e = Event.current;
        if (e.type == EventType.MouseDown && e.button == 0 && hover)
        {
            e.Use();
            Sel = idx;
            Sfx.Play(Sfx.Click);
            return true;
        }
        if (Activate && focus)
        {
            Activate = false;
            Sfx.Play(Sfx.Click);
            return true;
        }
        return false;
    }

    // Input navigasi menu — dipanggil dari Update
    public static void NavUpdate(Vector3 lastMouse)
    {
        MouseMoved = (Input.mousePosition - lastMouse).sqrMagnitude > 0.5f;
        bool up = Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A);
        bool down = Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D);
        if (up) { Sel = (Sel - 1 + LastCount) % LastCount; Sfx.Play(Sfx.Tick); }
        if (down) { Sel = (Sel + 1) % LastCount; Sfx.Play(Sfx.Tick); }
        if (Sel >= LastCount) Sel = 0;
        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter) || Input.GetKeyDown(KeyCode.Space))
            Activate = true;
    }

    public static Vector2 WorldToVirtual(Camera cam, Vector3 world)
    {
        Vector3 sp = cam.WorldToScreenPoint(world);
        return new Vector2(sp.x / S, (Screen.height - sp.y) / S);
    }
}
