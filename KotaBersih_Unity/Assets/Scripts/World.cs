using System.Collections.Generic;
using UnityEngine;

// Peta kota: data petak (tile), tabrakan, dan sprite peta
public class World
{
    public LevelDef def;
    public int W, H;
    char[,] t;
    public Texture2D tex;
    public GameObject go;
    public List<Vector2> depots = new List<Vector2>();

    public World(LevelDef d)
    {
        def = d;
        H = d.rows.Length;
        W = d.rows[0].Length;
        t = new char[W, H];
        for (int row = 0; row < H; row++)
            for (int x = 0; x < W; x++)
                t[x, H - 1 - row] = d.rows[row][x];

        for (int y = 0; y < H; y++)
            for (int x = 0; x < W; x++)
                if (t[x, y] == 'D' && Get(x - 1, y) != 'D' && Get(x, y - 1) != 'D')
                    depots.Add(new Vector2(x + 1f, y + 1f));

        tex = Art.BuildMap(this);
        go = new GameObject("Map");
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), Vector2.zero, 16f);
        sr.sortingOrder = 0;
    }

    public char Get(int x, int y)
    {
        if (x < 0 || y < 0 || x >= W || y >= H) return 'F';
        return t[x, y];
    }

    public static bool SolidChar(char c) { return "TYWBCEMDOF".IndexOf(c) >= 0; }
    public bool Solid(int x, int y) { return SolidChar(Get(x, y)); }
    public bool IsRoad(int x, int y) { char c = Get(x, y); return c == 'h' || c == 'v' || c == 'x'; }
    public bool IsRoadAt(Vector2 p) { return IsRoad(Mathf.FloorToInt(p.x), Mathf.FloorToInt(p.y)); }

    // Tempat jalan kaki warga (tidak di jalan raya)
    public bool NpcWalkable(int x, int y)
    {
        char c = Get(x, y);
        return c == 'S' || c == 'P' || c == 'A' || c == 'G' || c == 'g' || c == 'K';
    }

    public bool BoxFree(Vector2 p, float r)
    {
        int x0 = Mathf.FloorToInt(p.x - r), x1 = Mathf.FloorToInt(p.x + r);
        int y0 = Mathf.FloorToInt(p.y - r), y1 = Mathf.FloorToInt(p.y + r);
        for (int y = y0; y <= y1; y++)
            for (int x = x0; x <= x1; x++)
                if (Solid(x, y)) return false;
        return true;
    }

    // Gerak dengan geser di sepanjang dinding
    public Vector2 Move(Vector2 pos, Vector2 delta, float r)
    {
        Vector2 p = pos;
        Vector2 tryX = new Vector2(p.x + delta.x, p.y);
        if (BoxFree(tryX, r)) p = tryX;
        Vector2 tryY = new Vector2(p.x, p.y + delta.y);
        if (BoxFree(tryY, r)) p = tryY;
        return p;
    }

    public void Destroy()
    {
        if (go != null) Object.Destroy(go);
        if (tex != null) Object.Destroy(tex);
    }
}
