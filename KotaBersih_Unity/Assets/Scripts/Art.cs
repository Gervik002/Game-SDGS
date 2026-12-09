using System.Collections.Generic;
using UnityEngine;

// Kanvas piksel kecil untuk menggambar sprite secara prosedural (y ke atas)
public class PixCanvas
{
    public int w, h;
    public Color32[] px;

    public PixCanvas(int w, int h)
    {
        this.w = w; this.h = h;
        px = new Color32[w * h];
        for (int i = 0; i < px.Length; i++) px[i] = new Color32(0, 0, 0, 0);
    }

    public bool In(int x, int y) { return x >= 0 && y >= 0 && x < w && y < h; }
    public Color32 Get(int x, int y) { return In(x, y) ? px[y * w + x] : new Color32(0, 0, 0, 0); }
    public void Set(int x, int y, Color32 c) { if (In(x, y)) px[y * w + x] = c; }

    public void Blend(int x, int y, Color32 c, float a)
    {
        if (!In(x, y)) return;
        Color32 o = px[y * w + x];
        px[y * w + x] = new Color32(
            (byte)Mathf.Lerp(o.r, c.r, a), (byte)Mathf.Lerp(o.g, c.g, a), (byte)Mathf.Lerp(o.b, c.b, a),
            (byte)Mathf.Max(o.a, (int)(a * 255)));
    }

    public void Fill(int x0, int y0, int x1, int y1, Color32 c)
    {
        for (int y = y0; y <= y1; y++) for (int x = x0; x <= x1; x++) Set(x, y, c);
    }

    public void Ellipse(float cx, float cy, float rx, float ry, Color32 c)
    {
        for (int y = Mathf.FloorToInt(cy - ry - 1); y <= Mathf.CeilToInt(cy + ry + 1); y++)
            for (int x = Mathf.FloorToInt(cx - rx - 1); x <= Mathf.CeilToInt(cx + rx + 1); x++)
            {
                float dx = (x + 0.5f - cx) / rx, dy = (y + 0.5f - cy) / ry;
                if (dx * dx + dy * dy <= 1f) Set(x, y, c);
            }
    }

    public void Disc(float cx, float cy, float r, Color32 c) { Ellipse(cx, cy, r, r, c); }

    public void Line(int x0, int y0, int x1, int y1, Color32 c)
    {
        int dx = Mathf.Abs(x1 - x0), dy = -Mathf.Abs(y1 - y0);
        int sx = x0 < x1 ? 1 : -1, sy = y0 < y1 ? 1 : -1, err = dx + dy;
        while (true)
        {
            Set(x0, y0, c);
            if (x0 == x1 && y0 == y1) break;
            int e2 = 2 * err;
            if (e2 >= dy) { err += dy; x0 += sx; }
            if (e2 <= dx) { err += dx; y0 += sy; }
        }
    }

    // Garis tepi gelap di sekeliling piksel yang terisi
    public void Outline(Color32 c)
    {
        var copy = (Color32[])px.Clone();
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                if (copy[y * w + x].a > 0) continue;
                bool n = false;
                for (int k = 0; k < 4 && !n; k++)
                {
                    int nx = x + (k == 0 ? 1 : k == 1 ? -1 : 0), ny = y + (k == 2 ? 1 : k == 3 ? -1 : 0);
                    if (nx >= 0 && ny >= 0 && nx < w && ny < h && copy[ny * w + nx].a > 128) n = true;
                }
                if (n) px[y * w + x] = c;
            }
    }

    public Texture2D ToTex()
    {
        var t = new Texture2D(w, h, TextureFormat.RGBA32, false);
        t.filterMode = FilterMode.Point;
        t.wrapMode = TextureWrapMode.Clamp;
        t.SetPixels32(px);
        t.Apply();
        return t;
    }

    public Sprite ToSprite(float ppu = 16f)
    {
        return Sprite.Create(ToTex(), new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), ppu);
    }

    public void Glyph(char ch, int x, int yTop, Color32 c)
    {
        string g;
        if (!FontData.Glyphs.TryGetValue(ch, out g)) return;
        for (int r = 0; r < 8; r++)
            for (int k = 0; k < 5; k++)
                if (g[r * 5 + k] == '#') Set(x + k, yTop - r, c);
    }

    public void Word(string s, int x, int yTop, Color32 c)
    {
        for (int i = 0; i < s.Length; i++) Glyph(s[i], x + i * 6, yTop, c);
    }
}

// Semua aset grafis dibuat dari kode (pixel art prosedural)
public static class Art
{
    static readonly Color32 Outline = new Color32(24, 20, 30, 255);
    static readonly Color32 Skin = new Color32(240, 190, 140, 255);

    public static Sprite Shadow, Ring, Robot, Bubble;
    public static Sprite[] TrashSprites;
    static readonly Dictionary<string, Sprite[]> people = new Dictionary<string, Sprite[]>();
    static readonly Dictionary<int, Sprite> cars = new Dictionary<int, Sprite>();
    public static Texture2D Logo, Icon;
    public static Texture2D[] ShopIcons;

    public static void Init()
    {
        // bayangan
        var c = new PixCanvas(14, 8);
        c.Ellipse(7, 4, 6.5f, 3.2f, new Color32(0, 0, 0, 90));
        Shadow = c.ToSprite();

        // lingkaran jangkauan
        int R = 64;
        c = new PixCanvas(R * 2, R * 2);
        for (int y = 0; y < R * 2; y++)
            for (int x = 0; x < R * 2; x++)
            {
                float d = Mathf.Sqrt((x + 0.5f - R) * (x + 0.5f - R) + (y + 0.5f - R) * (y + 0.5f - R));
                if (d <= R && d >= R - 2.5f) c.Set(x, y, new Color32(255, 255, 255, 255));
                else if (d < R - 2.5f) c.Set(x, y, new Color32(255, 255, 255, 60));
            }
        Ring = Sprite.Create(c.ToTex(), new Rect(0, 0, R * 2, R * 2), new Vector2(0.5f, 0.5f), R * 2);

        TrashSprites = new Sprite[Content.Trash.Length];
        for (int i = 0; i < TrashSprites.Length; i++) TrashSprites[i] = MakeTrash(i).ToSprite();

        Robot = MakeRobot().ToSprite();

        Logo = Resources.Load<Texture2D>("unsrat_logo");
        if (Logo != null) Logo.filterMode = FilterMode.Bilinear;

        ShopIcons = new Texture2D[Content.Shop.Length];
        for (int i = 0; i < ShopIcons.Length; i++) ShopIcons[i] = MakeShopIcon(Content.Shop[i].key).ToTex();
        Icon = MakeShopIcon("sapu").ToTex();
    }

    // ---------------- Karakter (tampak atas, menghadap ke atas) ----------------
    // kind: "player0/1/2" (dengan alat), "litter", "good"
    public static Sprite[] Person(string kind)
    {
        Sprite[] s;
        if (people.TryGetValue(kind, out s)) return s;
        s = new Sprite[3];
        for (int f = 0; f < 3; f++) s[f] = DrawPerson(kind, f).ToSprite();
        people[kind] = s;
        return s;
    }

    static PixCanvas DrawPerson(string kind, int frame)
    {
        var c = new PixCanvas(18, 18);
        Color32 shirt, shirtDark, head, accent;
        bool cap = false;
        if (kind.StartsWith("player"))
        {
            shirt = new Color32(250, 130, 40, 255); shirtDark = new Color32(210, 95, 25, 255);
            head = new Color32(40, 140, 80, 255); accent = new Color32(250, 230, 90, 255); cap = true;
        }
        else if (kind == "good")
        {
            shirt = new Color32(80, 190, 100, 255); shirtDark = new Color32(50, 150, 70, 255);
            head = new Color32(60, 40, 30, 255); accent = new Color32(220, 255, 220, 255);
        }
        else
        {
            shirt = new Color32(170, 70, 160, 255); shirtDark = new Color32(130, 45, 125, 255);
            head = new Color32(45, 30, 25, 255); accent = new Color32(230, 120, 220, 255);
        }
        int step = frame == 0 ? 0 : (frame == 1 ? 2 : -2);
        // kaki
        c.Ellipse(6.5f, 8 + step, 1.6f, 2.2f, new Color32(50, 50, 70, 255));
        c.Ellipse(11.5f, 8 - step, 1.6f, 2.2f, new Color32(50, 50, 70, 255));
        // lengan
        c.Disc(3.5f, 9 - step * 0.5f, 1.7f, Skin);
        c.Disc(14.5f, 9 + step * 0.5f, 1.7f, Skin);
        // badan / bahu
        c.Ellipse(9, 9, 5.6f, 3.6f, shirt);
        c.Ellipse(9, 8.2f, 5.0f, 2.4f, shirtDark);
        c.Ellipse(9, 9.6f, 4.6f, 2.6f, shirt);
        if (kind.StartsWith("player")) c.Fill(4, 9, 13, 9, accent); // garis reflektif rompi
        // kepala
        c.Disc(9, 10, 3.1f, head);
        if (cap) { c.Ellipse(9, 13.2f, 2.6f, 1.3f, new Color32(60, 175, 100, 255)); c.Set(8, 11, new Color32(90, 200, 120, 255)); c.Set(9, 11, new Color32(90, 200, 120, 255)); }
        else { c.Set(8, 12, new Color32(90, 70, 60, 255)); c.Set(10, 11, new Color32(90, 70, 60, 255)); }

        // alat di tangan kanan
        if (kind == "player1")
        {
            c.Line(15, 9, 15, 16, new Color32(150, 100, 50, 255));
            c.Fill(13, 15, 17, 17, new Color32(230, 200, 90, 255));
            c.Set(13, 17, new Color32(200, 170, 60, 255)); c.Set(15, 17, new Color32(200, 170, 60, 255)); c.Set(17, 17, new Color32(200, 170, 60, 255));
        }
        else if (kind == "player2")
        {
            c.Line(15, 9, 15, 15, new Color32(110, 110, 120, 255));
            c.Fill(13, 15, 17, 16, new Color32(80, 160, 230, 255));
            c.Fill(1, 6, 3, 10, new Color32(70, 130, 210, 255)); // tangki vacuum di punggung
            c.Set(2, 9, new Color32(180, 220, 255, 255));
        }
        c.Outline(Outline);
        return c;
    }

    // ---------------- Mobil ----------------
    public static Sprite Car(int variant)
    {
        Sprite s;
        if (cars.TryGetValue(variant, out s)) return s;
        Color32[] bodies =
        {
            new Color32(220, 60, 60, 255), new Color32(70, 120, 220, 255), new Color32(250, 200, 50, 255),
            new Color32(235, 235, 240, 255), new Color32(80, 190, 210, 255), new Color32(110, 200, 100, 255)
        };
        Color32 body = bodies[variant % bodies.Length];
        bool angkot = variant % bodies.Length == 4; // mikrolet Manado
        var c = new PixCanvas(16, 28);
        Color32 dark = new Color32((byte)(body.r * 0.7f), (byte)(body.g * 0.7f), (byte)(body.b * 0.7f), 255);
        Color32 light = new Color32((byte)Mathf.Min(255, body.r + 30), (byte)Mathf.Min(255, body.g + 30), (byte)Mathf.Min(255, body.b + 30), 255);
        Color32 wheel = new Color32(30, 30, 36, 255);
        c.Fill(1, 4, 2, 8, wheel); c.Fill(13, 4, 14, 8, wheel); c.Fill(1, 19, 2, 23, wheel); c.Fill(13, 19, 14, 23, wheel);
        c.Fill(2, 1, 13, 26, body);
        c.Fill(3, 0, 12, 0, body); c.Fill(3, 27, 12, 27, body);
        c.Fill(2, 1, 2, 26, dark); c.Fill(13, 1, 13, 26, dark);
        Color32 glass = new Color32(40, 60, 100, 255), glassHi = new Color32(110, 150, 210, 255);
        if (angkot)
        {
            c.Fill(3, 19, 12, 22, glass); c.Fill(4, 21, 7, 21, glassHi);
            c.Fill(3, 4, 12, 17, light);
            c.Fill(3, 10, 12, 11, new Color32(250, 250, 250, 255));
            c.Fill(3, 2, 12, 3, glass);
        }
        else
        {
            c.Fill(3, 18, 12, 21, glass); c.Fill(4, 20, 7, 20, glassHi);
            c.Fill(3, 9, 12, 17, light);
            c.Fill(3, 6, 12, 8, glass);
        }
        c.Set(3, 27, new Color32(255, 240, 150, 255)); c.Set(4, 27, new Color32(255, 240, 150, 255));
        c.Set(11, 27, new Color32(255, 240, 150, 255)); c.Set(12, 27, new Color32(255, 240, 150, 255));
        c.Set(3, 0, new Color32(220, 40, 40, 255)); c.Set(12, 0, new Color32(220, 40, 40, 255));
        if (variant % bodies.Length == 2) { c.Fill(6, 13, 9, 14, new Color32(40, 40, 40, 255)); } // taksi
        c.Outline(Outline);
        var tex = c.ToTex();
        s = Sprite.Create(tex, new Rect(0, 0, 16, 28), new Vector2(0.5f, 0.5f), 16f);
        cars[variant] = s;
        return s;
    }

    // ---------------- Sampah ----------------
    static PixCanvas MakeTrash(int type)
    {
        var c = new PixCanvas(12, 12);
        switch (type)
        {
            case 0: // botol plastik
                for (int i = 0; i < 7; i++) { c.Fill(2 + i, 3 + i, 4 + i, 4 + i, new Color32(150, 210, 240, 255)); }
                c.Line(3, 4, 8, 9, new Color32(220, 245, 255, 255));
                c.Fill(9, 9, 10, 10, new Color32(40, 110, 220, 255));
                c.Fill(4, 5, 6, 6, new Color32(230, 70, 70, 255));
                break;
            case 1: // kaleng
                c.Fill(3, 2, 8, 9, new Color32(220, 50, 50, 255));
                c.Fill(3, 9, 8, 10, new Color32(200, 200, 210, 255));
                c.Fill(3, 1, 8, 1, new Color32(170, 170, 180, 255));
                c.Fill(4, 5, 7, 6, new Color32(250, 250, 250, 255));
                c.Fill(3, 2, 3, 9, new Color32(160, 30, 30, 255));
                break;
            case 2: // kantong plastik
                c.Ellipse(6, 5, 4.2f, 3.6f, new Color32(240, 240, 245, 255));
                c.Ellipse(6.5f, 4.5f, 2.5f, 2f, new Color32(210, 215, 225, 255));
                c.Line(3, 8, 4, 10, new Color32(240, 240, 245, 255)); c.Line(9, 8, 8, 10, new Color32(240, 240, 245, 255));
                c.Set(7, 6, new Color32(255, 255, 255, 255));
                break;
            case 3: // kertas
                c.Fill(2, 2, 9, 9, new Color32(250, 250, 240, 255));
                c.Line(2, 9, 5, 6, new Color32(205, 205, 195, 255)); c.Line(5, 6, 9, 8, new Color32(205, 205, 195, 255));
                c.Fill(3, 3, 7, 3, new Color32(150, 160, 190, 255)); c.Fill(3, 4, 6, 4, new Color32(150, 160, 190, 255));
                break;
            case 4: // kulit pisang
                c.Ellipse(6, 5, 2.2f, 3.2f, new Color32(250, 220, 70, 255));
                c.Line(4, 6, 1, 9, new Color32(240, 200, 50, 255)); c.Line(8, 6, 10, 9, new Color32(240, 200, 50, 255));
                c.Line(6, 7, 6, 10, new Color32(240, 200, 50, 255));
                c.Set(6, 2, new Color32(110, 80, 40, 255)); c.Set(6, 1, new Color32(110, 80, 40, 255));
                c.Set(1, 9, new Color32(130, 100, 40, 255)); c.Set(10, 9, new Color32(130, 100, 40, 255));
                break;
            case 5: // sisa makanan
                c.Ellipse(6, 5, 4.5f, 3f, new Color32(250, 250, 250, 255));
                c.Ellipse(6, 5.5f, 3.2f, 2f, new Color32(190, 120, 60, 255));
                c.Set(4, 6, new Color32(90, 180, 70, 255)); c.Set(7, 5, new Color32(240, 80, 60, 255)); c.Set(5, 4, new Color32(250, 230, 180, 255));
                c.Set(8, 6, new Color32(90, 180, 70, 255));
                break;
            case 6: // baterai
                c.Fill(2, 4, 9, 7, new Color32(40, 40, 45, 255));
                c.Fill(6, 4, 9, 7, new Color32(230, 170, 40, 255));
                c.Fill(10, 5, 10, 6, new Color32(200, 200, 200, 255));
                c.Set(4, 6, new Color32(240, 240, 240, 255));
                break;
            default: // styrofoam
                c.Fill(2, 3, 9, 8, new Color32(250, 250, 250, 255));
                c.Fill(2, 3, 9, 3, new Color32(210, 210, 215, 255));
                c.Line(2, 6, 9, 6, new Color32(220, 220, 225, 255));
                c.Set(4, 7, new Color32(225, 225, 230, 255)); c.Set(7, 5, new Color32(225, 225, 230, 255));
                break;
        }
        c.Outline(Outline);
        return c;
    }

    static PixCanvas MakeRobot()
    {
        var c = new PixCanvas(14, 14);
        c.Disc(7, 7, 5.5f, new Color32(190, 195, 210, 255));
        c.Disc(7, 7.5f, 4.2f, new Color32(225, 230, 240, 255));
        c.Ellipse(7, 8.5f, 3f, 1.6f, new Color32(40, 50, 80, 255));
        c.Set(5, 8, new Color32(90, 230, 255, 255)); c.Set(9, 8, new Color32(90, 230, 255, 255));
        c.Fill(6, 12, 8, 13, new Color32(250, 120, 60, 255));
        c.Fill(1, 6, 2, 8, new Color32(120, 125, 140, 255)); c.Fill(11, 6, 12, 8, new Color32(120, 125, 140, 255));
        c.Outline(Outline);
        return c;
    }

    static PixCanvas MakeShopIcon(string key)
    {
        var c = new PixCanvas(16, 16);
        switch (key)
        {
            case "sapu":
                c.Line(4, 14, 10, 6, new Color32(160, 105, 50, 255)); c.Line(5, 14, 11, 6, new Color32(130, 85, 40, 255));
                for (int i = 0; i < 6; i++) c.Line(9 + i / 2, 6 - (i % 2), 9 + i, 1, new Color32(235, 205, 90, 255));
                c.Fill(9, 5, 12, 6, new Color32(200, 60, 60, 255));
                break;
            case "sepatu":
                c.Fill(2, 3, 13, 5, new Color32(240, 240, 240, 255));
                c.Fill(2, 6, 9, 10, new Color32(60, 130, 230, 255));
                c.Fill(9, 6, 13, 7, new Color32(60, 130, 230, 255));
                c.Line(4, 9, 7, 9, new Color32(250, 250, 250, 255)); c.Line(4, 7, 7, 7, new Color32(250, 250, 250, 255));
                c.Fill(2, 2, 13, 2, new Color32(240, 120, 60, 255));
                break;
            case "gerobak":
                c.Fill(2, 6, 12, 12, new Color32(60, 150, 80, 255));
                c.Fill(3, 7, 11, 11, new Color32(80, 180, 100, 255));
                c.Line(12, 11, 15, 13, new Color32(120, 120, 130, 255));
                c.Disc(5, 4, 2.2f, new Color32(40, 40, 45, 255)); c.Disc(10, 4, 2.2f, new Color32(40, 40, 45, 255));
                c.Disc(7.5f, 12.5f, 2f, new Color32(240, 240, 245, 255));
                break;
            case "vacuum":
                c.Ellipse(6, 7, 4.5f, 4f, new Color32(70, 130, 210, 255));
                c.Ellipse(6, 7.5f, 2.6f, 2.2f, new Color32(130, 180, 240, 255));
                c.Line(9, 9, 13, 14, new Color32(120, 120, 130, 255));
                c.Fill(11, 1, 15, 2, new Color32(60, 60, 70, 255)); c.Line(13, 3, 13, 13, new Color32(120, 120, 130, 255));
                c.Disc(3, 3, 1.5f, new Color32(40, 40, 45, 255)); c.Disc(9, 3, 1.5f, new Color32(40, 40, 45, 255));
                break;
            case "robot":
                var r = MakeRobot();
                for (int y = 0; y < 14; y++) for (int x = 0; x < 14; x++) c.Set(x + 1, y + 1, r.Get(x, y));
                return c;
            default: // jam pasir
                c.Fill(3, 1, 12, 2, new Color32(150, 100, 50, 255)); c.Fill(3, 13, 12, 14, new Color32(150, 100, 50, 255));
                for (int i = 0; i < 5; i++) { c.Fill(4 + i, 3 + i, 11 - i, 3 + i, new Color32(200, 230, 250, 255)); c.Fill(4 + i, 12 - i, 11 - i, 12 - i, new Color32(200, 230, 250, 255)); }
                c.Fill(5, 3, 10, 4, new Color32(240, 200, 90, 255)); c.Fill(7, 7, 8, 9, new Color32(240, 200, 90, 255)); c.Fill(6, 11, 9, 12, new Color32(240, 200, 90, 255));
                break;
        }
        c.Outline(Outline);
        return c;
    }

    // ---------------- Peta kota ----------------
    static int Hash(int x, int y, int s)
    {
        unchecked
        {
            int h = x * 374761393 + y * 668265263 + s * 982451653;
            h = (h ^ (h >> 13)) * 1274126177;
            h = h ^ (h >> 16);
            return h & 0x7fffffff;
        }
    }

    static Color32 C(int r, int g, int b) { return new Color32((byte)r, (byte)g, (byte)b, 255); }
    static Color32 Shade(Color32 c, float f) { return new Color32((byte)Mathf.Clamp(c.r * f, 0, 255), (byte)Mathf.Clamp(c.g * f, 0, 255), (byte)Mathf.Clamp(c.b * f, 0, 255), 255); }

    public static Texture2D BuildMap(World w)
    {
        var c = new PixCanvas(w.W * 16, w.H * 16);
        for (int ty = 0; ty < w.H; ty++)
            for (int tx = 0; tx < w.W; tx++)
                DrawTile(c, w, tx, ty);
        for (int ty = 0; ty < w.H; ty++)
            for (int tx = 0; tx < w.W; tx++)
                if (w.Get(tx, ty) == 'O') FountainCenter(c, w, tx, ty);
        // bayangan bangunan & pohon (cahaya dari kiri atas)
        for (int ty = 0; ty < w.H; ty++)
            for (int tx = 0; tx < w.W; tx++)
            {
                char t = w.Get(tx, ty);
                if (IsTall(t)) continue;
                int ox = tx * 16, oy = ty * 16;
                if (IsTall(w.Get(tx - 1, ty)))
                    for (int y = 0; y < 16; y++) for (int x = 0; x < 3; x++) c.Blend(ox + x, oy + y, C(0, 0, 0), 0.28f);
                if (IsTall(w.Get(tx, ty + 1)))
                    for (int y = 13; y < 16; y++) for (int x = 0; x < 16; x++) c.Blend(ox + x, oy + y, C(0, 0, 0), 0.28f);
            }
        return c.ToTex();
    }

    static bool IsTall(char t) { return t == 'B' || t == 'C' || t == 'E' || t == 'D' || t == 'F'; }

    static void DrawTile(PixCanvas c, World w, int tx, int ty)
    {
        char t = w.Get(tx, ty);
        int ox = tx * 16, oy = ty * 16;
        switch (t)
        {
            case 'G': case 'g': case 'T': Grass(c, ox, oy, tx, ty); break;
            case 'A': case 'Y': Sand(c, ox, oy, tx, ty); break;
            case 'P': Paving(c, ox, oy, tx, ty, C(200, 192, 174), C(176, 168, 150)); break;
            case 'S': Sidewalk(c, w, ox, oy, tx, ty); break;
            case 'h': case 'v': case 'x': Road(c, w, ox, oy, tx, ty, t); break;
            case 'W': Water(c, w, ox, oy, tx, ty); break;
            case 'B': case 'C': case 'E': Roof(c, w, ox, oy, tx, ty, t); break;
            case 'M': Paving(c, ox, oy, tx, ty, C(200, 192, 174), C(176, 168, 150)); Stall(c, w, ox, oy, tx, ty); break;
            case 'D': Sidewalk(c, w, ox, oy, tx, ty); Depot(c, w, ox, oy, tx, ty); break;
            case 'O': Paving(c, ox, oy, tx, ty, C(200, 192, 174), C(176, 168, 150)); Fountain(c, w, ox, oy, tx, ty); break;
            case 'F': Wall(c, ox, oy, tx, ty); break;
            default: Grass(c, ox, oy, tx, ty); break;
        }
        if (t == 'g') Flowers(c, ox, oy, tx, ty);
        if (t == 'T') Tree(c, ox, oy, tx, ty);
        if (t == 'Y') Palm(c, ox, oy, tx, ty);
    }

    static void Grass(PixCanvas c, int ox, int oy, int tx, int ty)
    {
        Color32 b = C(88, 164, 74), d = C(72, 145, 62), l = C(112, 186, 88);
        for (int y = 0; y < 16; y++)
            for (int x = 0; x < 16; x++)
            {
                int h = Hash(ox + x, oy + y, 1) % 100;
                c.Set(ox + x, oy + y, h < 8 ? d : (h < 13 ? l : b));
            }
        for (int k = 0; k < 3; k++)
        {
            int h = Hash(tx, ty, 10 + k);
            int x = h % 14 + 1, y = (h / 16) % 13 + 1;
            c.Set(ox + x, oy + y, d); c.Set(ox + x, oy + y + 1, l);
        }
    }

    static void Flowers(PixCanvas c, int ox, int oy, int tx, int ty)
    {
        Color32[] cols = { C(235, 85, 85), C(250, 220, 80), C(245, 245, 250), C(200, 110, 230) };
        for (int k = 0; k < 5; k++)
        {
            int h = Hash(tx, ty, 30 + k);
            int x = h % 13 + 1, y = (h / 13) % 13 + 1;
            Color32 col = cols[(h / 200) % cols.Length];
            c.Set(ox + x, oy + y, col); c.Set(ox + x + 1, oy + y, col); c.Set(ox + x, oy + y + 1, col); c.Set(ox + x + 1, oy + y + 1, col);
            c.Set(ox + x, oy + y - 1, C(60, 120, 50));
        }
    }

    static void Sand(PixCanvas c, int ox, int oy, int tx, int ty)
    {
        Color32 b = C(238, 216, 154), d = C(222, 198, 132), l = C(248, 232, 182);
        for (int y = 0; y < 16; y++)
            for (int x = 0; x < 16; x++)
            {
                int h = Hash(ox + x, oy + y, 2) % 100;
                c.Set(ox + x, oy + y, h < 10 ? d : (h < 15 ? l : b));
            }
        if (Hash(tx, ty, 5) % 6 == 0) { int x = Hash(tx, ty, 6) % 12 + 2, y = Hash(tx, ty, 7) % 12 + 2; c.Set(ox + x, oy + y, C(250, 250, 250)); c.Set(ox + x + 1, oy + y, C(240, 180, 170)); }
    }

    static void Paving(PixCanvas c, int ox, int oy, int tx, int ty, Color32 b, Color32 line)
    {
        for (int y = 0; y < 16; y++)
            for (int x = 0; x < 16; x++)
            {
                bool l = (y % 8 == 0) || ((x + ((y / 8) % 2) * 4) % 8 == 0);
                int h = Hash(ox + x, oy + y, 3) % 100;
                c.Set(ox + x, oy + y, l ? line : (h < 6 ? Shade(b, 0.95f) : b));
            }
    }

    static void Sidewalk(PixCanvas c, World w, int ox, int oy, int tx, int ty)
    {
        Color32 b = C(182, 182, 188), line = C(156, 156, 164), curb = C(120, 120, 130);
        for (int y = 0; y < 16; y++)
            for (int x = 0; x < 16; x++)
            {
                bool l = x % 8 == 0 || y % 8 == 0;
                int h = Hash(ox + x, oy + y, 4) % 100;
                c.Set(ox + x, oy + y, l ? line : (h < 5 ? Shade(b, 0.94f) : b));
            }
        if (w.IsRoad(tx - 1, ty)) c.Fill(ox, oy, ox + 1, oy + 15, curb);
        if (w.IsRoad(tx + 1, ty)) c.Fill(ox + 14, oy, ox + 15, oy + 15, curb);
        if (w.IsRoad(tx, ty - 1)) c.Fill(ox, oy, ox + 15, oy + 1, curb);
        if (w.IsRoad(tx, ty + 1)) c.Fill(ox, oy + 14, ox + 15, oy + 15, curb);
    }

    static void Road(PixCanvas c, World w, int ox, int oy, int tx, int ty, char t)
    {
        Color32 b = C(66, 68, 78);
        for (int y = 0; y < 16; y++)
            for (int x = 0; x < 16; x++)
            {
                int h = Hash(ox + x, oy + y, 5) % 100;
                c.Set(ox + x, oy + y, h < 7 ? C(58, 60, 70) : (h < 11 ? C(76, 78, 88) : b));
            }
        Color32 yellow = C(240, 200, 60), white = C(235, 235, 235);
        if (t == 'h')
        {
            bool crossing = w.Get(tx - 1, ty) == 'x' || w.Get(tx + 1, ty) == 'x';
            if (crossing)
            {
                for (int y = 1; y < 15; y++) if ((y / 2) % 2 == 0) c.Fill(ox + 3, oy + y, ox + 12, oy + y, white);
            }
            else
            {
                if (w.Get(tx, ty + 1) == 'h') for (int x = 0; x < 16; x++) if (x % 8 < 5) c.Set(ox + x, oy + 15, yellow);
                if (w.Get(tx, ty - 1) == 'h') for (int x = 0; x < 16; x++) if (x % 8 < 5) c.Set(ox + x, oy, yellow);
            }
        }
        else if (t == 'v')
        {
            bool crossing = w.Get(tx, ty - 1) == 'x' || w.Get(tx, ty + 1) == 'x';
            if (crossing)
            {
                for (int x = 1; x < 15; x++) if ((x / 2) % 2 == 0) c.Fill(ox + x, oy + 3, ox + x, oy + 12, white);
            }
            else
            {
                if (w.Get(tx + 1, ty) == 'v') for (int y = 0; y < 16; y++) if (y % 8 < 5) c.Set(ox + 15, oy + y, yellow);
                if (w.Get(tx - 1, ty) == 'v') for (int y = 0; y < 16; y++) if (y % 8 < 5) c.Set(ox, oy + y, yellow);
            }
        }
        // Lubang drainase di tepi jalan
        if (Hash(tx, ty, 9) % 9 == 0 && t != 'x')
        {
            int x = 6, y = 6;
            c.Fill(ox + x, oy + y, ox + x + 3, oy + y + 2, C(40, 40, 46));
            c.Set(ox + x + 1, oy + y + 1, C(90, 90, 100)); c.Set(ox + x + 3, oy + y + 1, C(90, 90, 100));
        }
    }

    static void Water(PixCanvas c, World w, int ox, int oy, int tx, int ty)
    {
        Color32 b = C(54, 122, 204), l = C(92, 162, 232), foam = C(210, 236, 252);
        for (int y = 0; y < 16; y++)
            for (int x = 0; x < 16; x++)
            {
                int h = Hash(ox + x, oy + y, 6) % 100;
                bool wave = ((x + oy + y * 3 + Hash(tx, ty, 8) % 8) % 16) < 3 && y % 5 == 2;
                c.Set(ox + x, oy + y, wave ? l : (h < 6 ? Shade(b, 0.9f) : b));
            }
        bool up = w.Get(tx, ty + 1) != 'W', dn = w.Get(tx, ty - 1) != 'W' && ty > 0, lf = w.Get(tx - 1, ty) != 'W', rt = w.Get(tx + 1, ty) != 'W';
        if (w.Get(tx, ty + 1) == 'F') up = false;
        if (w.Get(tx, ty - 1) == 'F') dn = false;
        if (w.Get(tx - 1, ty) == 'F') lf = false;
        if (w.Get(tx + 1, ty) == 'F') rt = false;
        if (up) for (int x = 0; x < 16; x++) { c.Set(ox + x, oy + 15, foam); if (x % 3 != 0) c.Set(ox + x, oy + 14, l); }
        if (dn) for (int x = 0; x < 16; x++) c.Set(ox + x, oy, foam);
        if (lf) for (int y = 0; y < 16; y++) c.Set(ox, oy + y, foam);
        if (rt) for (int y = 0; y < 16; y++) c.Set(ox + 15, oy + y, foam);
    }

    static void Tree(PixCanvas c, int ox, int oy, int tx, int ty)
    {
        int h = Hash(tx, ty, 11);
        float cx = ox + 8 + (h % 3 - 1), cy = oy + 8 + ((h / 3) % 3 - 1);
        for (int y = -8; y <= 8; y++) for (int x = -8; x <= 8; x++)
            {
                float dx = x - 1.5f, dy = y + 1.5f;
                if (dx * dx + dy * dy < 40) c.Blend((int)cx + x, (int)cy + y, C(0, 0, 0), 0.3f);
            }
        Color32 d = C(34, 100, 44), m = C(48, 128, 56), l = C(84, 164, 74);
        c.Disc(cx, cy, 6.8f, d);
        c.Disc(cx - 0.6f, cy + 0.6f, 5.6f, m);
        c.Disc(cx - 2, cy + 2, 2.6f, l);
        c.Disc(cx + 2.5f, cy - 1.5f, 1.6f, Shade(m, 1.1f));
        c.Set((int)cx - 3, (int)cy + 3, C(140, 200, 110));
    }

    static void Palm(PixCanvas c, int ox, int oy, int tx, int ty)
    {
        int cx = ox + 8, cy = oy + 8;
        for (int y = -7; y <= 7; y++) for (int x = -7; x <= 7; x++)
                if ((x - 2) * (x - 2) + (y + 2) * (y + 2) < 26) c.Blend(cx + x, cy + y, C(0, 0, 0), 0.22f);
        Color32 f = C(50, 150, 60), fl = C(100, 190, 80);
        int[,] dirs = { { 7, 0 }, { -7, 0 }, { 0, 7 }, { 0, -7 }, { 5, 5 }, { -5, 5 }, { 5, -5 }, { -5, -5 } };
        for (int i = 0; i < 8; i++)
        {
            c.Line(cx, cy, cx + dirs[i, 0], cy + dirs[i, 1], f);
            c.Line(cx + (dirs[i, 0] > 0 ? 1 : 0), cy + (dirs[i, 1] > 0 ? 1 : 0), cx + dirs[i, 0] * 2 / 3, cy + dirs[i, 1] * 2 / 3, fl);
        }
        c.Disc(cx + 0.5f, cy + 0.5f, 2.2f, C(130, 90, 50));
        c.Set(cx, cy + 1, C(170, 120, 60));
    }

    static void Roof(PixCanvas c, World w, int ox, int oy, int tx, int ty, char t)
    {
        Color32 b, d, l;
        if (t == 'C') { b = C(186, 78, 64); d = C(130, 50, 44); l = C(214, 112, 90); }
        else if (t == 'E') { b = C(78, 118, 176); d = C(48, 76, 120); l = C(112, 150, 204); }
        else { b = C(150, 152, 160); d = C(96, 98, 108); l = C(178, 180, 188); }
        for (int y = 0; y < 16; y++)
            for (int x = 0; x < 16; x++)
            {
                Color32 col = b;
                if (t == 'C' && (oy + y) % 4 == 0) col = Shade(b, 0.88f);
                if (t == 'E' && ((ox + x) % 6 == 0 || (oy + y) % 6 == 0)) col = Shade(b, 0.9f);
                if (t == 'B' && Hash(ox + x, oy + y, 12) % 100 < 6) col = Shade(b, 0.93f);
                c.Set(ox + x, oy + y, col);
            }
        bool L = w.Get(tx - 1, ty) != t, R = w.Get(tx + 1, ty) != t, U = w.Get(tx, ty + 1) != t, D = w.Get(tx, ty - 1) != t;
        if (U) { c.Fill(ox, oy + 15, ox + 15, oy + 15, d); c.Fill(ox, oy + 14, ox + 15, oy + 14, l); }
        if (L) { c.Fill(ox, oy, ox, oy + 15, d); c.Fill(ox + 1, oy, ox + 1, oy + 15, l); }
        if (D) { c.Fill(ox, oy, ox + 15, oy + 1, d); }
        if (R) { c.Fill(ox + 14, oy, ox + 15, oy + 15, d); }
        // detail atap: AC / panel surya / tangki air
        int h = Hash(tx, ty, 13) % 10;
        if (!L && !R && !U && !D || (h < 3 && !(L && R) && !(U && D)))
        {
            if (t == 'B' && h < 5) { c.Fill(ox + 4, oy + 4, ox + 10, oy + 9, C(200, 202, 210)); c.Fill(ox + 5, oy + 5, ox + 9, oy + 8, C(120, 122, 130)); c.Disc(ox + 7.5f, oy + 6.5f, 1.6f, C(80, 80, 90)); }
            else if (t == 'E' && h < 6) { c.Fill(ox + 3, oy + 4, ox + 12, oy + 10, C(30, 40, 80)); for (int x = 3; x <= 12; x += 3) c.Fill(ox + x, oy + 4, ox + x, oy + 10, C(90, 110, 170)); }
            else if (t == 'C' && h < 4) { c.Disc(ox + 8, oy + 8, 3.2f, C(70, 150, 210)); c.Disc(ox + 7, oy + 9, 1.2f, C(150, 210, 250)); }
        }
    }

    static void Stall(PixCanvas c, World w, int ox, int oy, int tx, int ty)
    {
        bool leftPart = w.Get(tx + 1, ty) == 'M' && w.Get(tx - 1, ty) != 'M';
        int h = Hash(tx / 3, ty, 14) % 3;
        Color32 a = h == 0 ? C(240, 140, 50) : (h == 1 ? C(70, 170, 90) : C(70, 140, 220));
        Color32 bcol = C(246, 238, 214);
        int x0 = leftPart ? 1 : 0, x1 = leftPart ? 15 : 14;
        for (int y = 2; y <= 14; y++)
            for (int x = x0; x <= x1; x++)
                c.Set(ox + x, oy + y, ((x + (leftPart ? 0 : 16)) / 4) % 2 == 0 ? a : bcol);
        c.Fill(ox + x0, oy + 2, ox + x1, oy + 2, Shade(a, 0.6f));
        c.Fill(ox + x0, oy + 14, ox + x1, oy + 14, Shade(a, 1.1f));
        c.Fill(ox + x0, oy + 1, ox + x1, oy + 1, C(120, 110, 95));
    }

    static void Depot(PixCanvas c, World w, int ox, int oy, int tx, int ty)
    {
        int lx = w.Get(tx - 1, ty) == 'D' ? 1 : 0;
        int ly = w.Get(tx, ty - 1) == 'D' ? 1 : 0;
        var big = DepotImage();
        for (int y = 0; y < 16; y++)
            for (int x = 0; x < 16; x++)
            {
                Color32 p = big.Get(lx * 16 + x, ly * 16 + y);
                if (p.a > 0) c.Set(ox + x, oy + y, p);
            }
    }

    static PixCanvas depotImg;
    static PixCanvas DepotImage()
    {
        if (depotImg != null) return depotImg;
        var c = new PixCanvas(32, 32);
        Color32 g = C(40, 140, 80), gd = C(26, 96, 56), gl = C(80, 190, 110);
        c.Fill(1, 1, 30, 30, gd);
        c.Fill(2, 2, 29, 29, g);
        c.Fill(2, 29, 29, 29, gl);
        // papan TPS
        c.Fill(4, 20, 27, 28, C(250, 250, 240));
        c.Fill(4, 20, 27, 20, C(200, 200, 190));
        c.Word("TPS", 7, 27, C(26, 96, 56));
        // tiga tong warna
        Color32[] bins = { C(90, 200, 90), C(250, 205, 60), C(235, 80, 70) };
        for (int i = 0; i < 3; i++)
        {
            int x = 4 + i * 8;
            c.Fill(x, 4, x + 6, 16, Shade(bins[i], 0.75f));
            c.Fill(x, 13, x + 6, 16, bins[i]);
            c.Fill(x + 1, 16, x + 5, 16, Shade(bins[i], 1.2f));
            c.Fill(x + 2, 7, x + 4, 9, C(250, 250, 250));
            c.Set(x + 3, 8, Shade(bins[i], 0.75f));
        }
        for (int i = 0; i < 32; i++) { c.Set(i, 0, C(20, 60, 36)); c.Set(i, 31, C(20, 60, 36)); c.Set(0, i, C(20, 60, 36)); c.Set(31, i, C(20, 60, 36)); }
        depotImg = c;
        return c;
    }

    static void Fountain(PixCanvas c, World w, int ox, int oy, int tx, int ty)
    {
        Color32 stone = C(176, 176, 188), stoneD = C(130, 130, 144), wat = C(90, 170, 240), watL = C(170, 220, 252);
        c.Fill(ox, oy, ox + 15, oy + 15, wat);
        for (int y = 0; y < 16; y++) for (int x = 0; x < 16; x++) if (Hash(ox + x, oy + y, 15) % 9 == 0) c.Set(ox + x, oy + y, watL);
        if (w.Get(tx, ty + 1) != 'O') { c.Fill(ox, oy + 12, ox + 15, oy + 15, stone); c.Fill(ox, oy + 12, ox + 15, oy + 12, stoneD); }
        if (w.Get(tx, ty - 1) != 'O') { c.Fill(ox, oy, ox + 15, oy + 3, stone); c.Fill(ox, oy, ox + 15, oy, stoneD); }
        if (w.Get(tx - 1, ty) != 'O') { c.Fill(ox, oy, ox + 3, oy + 15, stone); c.Fill(ox, oy, ox, oy + 15, stoneD); }
        if (w.Get(tx + 1, ty) != 'O') { c.Fill(ox + 12, oy, ox + 15, oy + 15, stone); c.Fill(ox + 15, oy, ox + 15, oy + 15, stoneD); }
    }

    static void FountainCenter(PixCanvas c, World w, int tx, int ty)
    {
        int ox = tx * 16, oy = ty * 16;
        Color32 stone = C(176, 176, 188), watL = C(170, 220, 252);
        bool center = w.Get(tx - 1, ty) == 'O' && w.Get(tx + 1, ty) == 'O' && w.Get(tx, ty - 1) == 'O' && w.Get(tx, ty + 1) == 'O';
        bool corner2 = w.Get(tx + 1, ty) == 'O' && w.Get(tx, ty - 1) == 'O' && w.Get(tx - 1, ty) != 'O' && w.Get(tx, ty + 1) != 'O' && w.Get(tx + 2, ty) != 'O';
        if (center || corner2)
        {
            float cx = center ? ox + 8 : ox + 16, cy = center ? oy + 8 : oy;
            c.Disc(cx, cy, 3.5f, stone); c.Disc(cx, cy, 2f, watL); c.Set((int)cx, (int)cy, C(255, 255, 255));
        }
    }

    static void Wall(PixCanvas c, int ox, int oy, int tx, int ty)
    {
        Color32 brick = C(150, 84, 62), mortar = C(108, 60, 46), top = C(176, 110, 84);
        for (int y = 0; y < 16; y++)
            for (int x = 0; x < 16; x++)
            {
                bool m = y % 4 == 0 || ((x + ((y / 4) % 2) * 4) % 8 == 0);
                c.Set(ox + x, oy + y, m ? mortar : (Hash(ox + x, oy + y, 16) % 10 == 0 ? top : brick));
            }
    }
}
