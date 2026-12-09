using System.Collections.Generic;
using UnityEngine;

// ------------------------------------------------------------------
//  Entitas permainan (logika biasa, digambar dengan SpriteRenderer)
// ------------------------------------------------------------------
public class Actor
{
    public GameObject go;
    public Transform body;
    public SpriteRenderer sr;
    public Vector2 pos;
    public float angle;

    public Actor(string name, Sprite sprite, int order, bool shadow, float shadowScale = 1f)
    {
        go = new GameObject(name);
        var b = new GameObject("Body");
        b.transform.SetParent(go.transform, false);
        sr = b.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = order;
        body = b.transform;
        if (shadow)
        {
            var s = new GameObject("Shadow");
            s.transform.SetParent(go.transform, false);
            s.transform.localPosition = new Vector3(0.08f, -0.22f, 0);
            s.transform.localScale = new Vector3(shadowScale, shadowScale, 1);
            var ss = s.AddComponent<SpriteRenderer>();
            ss.sprite = Art.Shadow;
            ss.sortingOrder = order - 1;
        }
    }

    public void Sync()
    {
        go.transform.position = new Vector3(pos.x, pos.y, 0);
        body.localRotation = Quaternion.Euler(0, 0, angle);
    }

    public void Destroy() { if (go != null) Object.Destroy(go); }
}

public class TrashItem
{
    public int type;
    public Vector2 pos;
    public GameObject go;
    public bool alive = true;
    public bool pulled;
    public float scale = 1f;
}

public class Car : Actor
{
    public CarRoute route;
    public Vector2[] pts;
    public float[] cum;
    public float length, s, speed, honkCd, blockedT, ignoreT;
    public Vector2 dir;

    public Car(CarRoute r, int variant, float startS) : base("Car", Art.Car(variant), 8, false)
    {
        route = r;
        int n = r.points.Length;
        int m = r.loop ? n + 1 : n;
        pts = new Vector2[m];
        for (int i = 0; i < m; i++) { var p = r.points[i % n]; pts[i] = new Vector2(p.x + 0.5f, p.y + 0.5f); }
        cum = new float[m];
        for (int i = 1; i < m; i++) cum[i] = cum[i - 1] + Vector2.Distance(pts[i - 1], pts[i]);
        length = cum[m - 1];
        s = startS % length;
        speed = r.speed;
        Eval();
        angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - 90f;
        Sync();
    }

    public void Eval()
    {
        if (s >= length) s -= length;
        if (s < 0) s += length;
        int i = 0;
        while (i < cum.Length - 2 && s > cum[i + 1]) i++;
        float segL = cum[i + 1] - cum[i];
        float k = segL > 0 ? (s - cum[i]) / segL : 0;
        pos = Vector2.Lerp(pts[i], pts[i + 1], k);
        dir = (pts[i + 1] - pts[i]).normalized;
    }
}

public class Litterer : Actor
{
    public Vector2 target;
    public float dropT, progress, animT, alertT;
    public bool converted;
    public Litterer(Vector2 p) : base("Warga", Art.Person("litter")[0], 9, true) { pos = p; target = p; }
}

public class Helper : Actor
{
    public TrashItem target;
    public float cd, bob;
    public Helper(Vector2 p) : base("Robot", Art.Robot, 12, true, 0.8f) { pos = p; }
}

public class FloatText
{
    public Vector2 pos;
    public string text;
    public Color color;
    public float t, life;
}

// ------------------------------------------------------------------
//  Satu sesi permainan (satu level yang sedang dimainkan)
// ------------------------------------------------------------------
public class Session
{
    public int index;
    public LevelDef def;
    public World world;
    public bool demo;

    public Actor player;
    Transform ring;
    SpriteRenderer ringSr;
    public List<TrashItem> trash = new List<TrashItem>();
    public List<Car> cars = new List<Car>();
    public List<Litterer> litterers = new List<Litterer>();
    public Helper robot;
    public List<FloatText> floats = new List<FloatText>();

    public float timeLeft, timeUsed, timeLimit;
    public int deposited, coinsEarned, converted;
    public List<int> carried = new List<int>();
    public int capacity;
    public bool won, lost;
    public float stun, invuln, sweepFx, animT, fullMsgCd;
    Vector2 knock;
    public bool bonusTime;

    public string toast = "";
    public Color toastColor = Color.white;
    public float toastT;
    readonly bool[] factShown = new bool[16];

    System.Random rnd;
    int tier;
    Sprite[] pSprites;
    Vector2 camPos;
    float demoT;

    public Session(int index, LevelDef def, bool demo)
    {
        this.index = index; this.def = def; this.demo = demo;
        rnd = new System.Random(def.seed + (demo ? 0 : System.Environment.TickCount));
        world = new World(def);
        timeLimit = def.timeLimit;
        capacity = Save.Capacity;
        tier = Save.ToolTier;

        // mobil
        int variant = index * 2;
        foreach (var r in def.loops)
        {
            float L = 0;
            for (int i = 0; i < r.points.Length - (r.loop ? 0 : 1); i++)
                L += Vector2.Distance(r.points[i], r.points[(i + 1) % r.points.Length]);
            for (int k = 0; k < r.count; k++)
            {
                var car = new Car(r, variant++, L * k / r.count + (float)rnd.NextDouble() * 2f);
                cars.Add(car);
            }
        }

        Vector2 spawn = new Vector2(def.spawn.x + 0.5f, def.spawn.y + 0.5f);
        SpawnTrash(def.trashCount, spawn);

        if (!demo)
        {
            pSprites = Art.Person("player" + tier);
            player = new Actor("Pemain", pSprites[0], 10, true);
            player.pos = spawn;
            player.Sync();
            var rg = new GameObject("Jangkauan");
            rg.transform.SetParent(player.go.transform, false);
            ringSr = rg.AddComponent<SpriteRenderer>();
            ringSr.sprite = Art.Ring;
            ringSr.sortingOrder = 1;
            ring = rg.transform;
            float d = Save.PickRadius * 2f;
            ring.localScale = new Vector3(d, d, 1);

            for (int i = 0; i < def.litterers; i++)
            {
                Vector2 p = RandomNpcTile(spawn, 6f);
                var l = new Litterer(p);
                l.dropT = 3f + (float)rnd.NextDouble() * 5f;
                l.Sync();
                litterers.Add(l);
            }
            if (Save.Owns("robot"))
            {
                robot = new Helper(spawn + new Vector2(-0.8f, 0.6f));
                robot.Sync();
            }
            camPos = spawn;
        }
        else
        {
            camPos = new Vector2(world.W / 2f, world.H / 2f);
        }
    }

    public void ApplyBonusTime(float sec) { timeLimit += sec; bonusTime = true; }

    public void Begin() { timeLeft = timeLimit; timeUsed = 0; }

    // Dipakai mode -autoshots (pengambilan screenshot otomatis untuk dokumentasi)
    public void DebugCollect(int n)
    {
        if (player == null) return;
        Vector2 pp = player.pos;
        trash.Sort((a, b) => Vector2.Distance(a.pos, pp).CompareTo(Vector2.Distance(b.pos, pp)));
        for (int i = 0; i < n && i < trash.Count; i++)
            if (trash[i].alive && carried.Count < capacity) Collect(trash[i]);
    }

    public void DebugMoveNearTrash()
    {
        if (player == null) return;
        TrashItem best = null; int bestN = -1;
        foreach (var t in trash)
        {
            int n = 0;
            foreach (var o in trash) if (Vector2.Distance(t.pos, o.pos) < 3f) n++;
            if (n > bestN && world.BoxFree(t.pos + new Vector2(1.6f, 0), 0.3f)) { bestN = n; best = t; }
        }
        if (best != null) { player.pos = best.pos + new Vector2(1.6f, 0); player.Sync(); }
    }

    public void DebugMoveNearLitterer()
    {
        if (player == null || litterers.Count == 0) return;
        var l = litterers[0];
        foreach (var d in new[] { new Vector2(1f, 0), new Vector2(-1f, 0), new Vector2(0, 1f), new Vector2(0, -1f) })
            if (world.BoxFree(l.pos + d, 0.3f)) { player.pos = l.pos + d; player.Sync(); return; }
    }

    public void DebugDeposit() { if (carried.Count > 0) Deposit(); }

    // ---------------- Spawning ----------------
    void SpawnTrash(int count, Vector2 avoid)
    {
        var cand = new List<Vector2Int>();
        for (int y = 0; y < world.H; y++)
            for (int x = 0; x < world.W; x++)
            {
                if (world.Solid(x, y)) continue;
                if (Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), avoid) < 3.5f) continue;
                bool nearDepot = false;
                foreach (var d in world.depots) if (Vector2.Distance(d, new Vector2(x + 0.5f, y + 0.5f)) < 2.2f) nearDepot = true;
                if (nearDepot) continue;
                cand.Add(new Vector2Int(x, y));
                if (!world.IsRoad(x, y)) { cand.Add(new Vector2Int(x, y)); cand.Add(new Vector2Int(x, y)); }
            }
        var used = new HashSet<int>();
        int guard = 0;
        while (count > 0 && guard++ < 5000 && cand.Count > 0)
        {
            var c = cand[rnd.Next(cand.Count)];
            int key = c.y * 1000 + c.x;
            if (used.Contains(key)) continue;
            used.Add(key);
            var p = new Vector2(c.x + 0.5f + (float)(rnd.NextDouble() - 0.5) * 0.5f, c.y + 0.5f + (float)(rnd.NextDouble() - 0.5) * 0.5f);
            AddTrash(p, RandomType());
            count--;
        }
    }

    int RandomType()
    {
        var w = Content.TrashWeights[Mathf.Clamp(index, 0, Content.TrashWeights.Length - 1)];
        int sum = 0;
        foreach (var v in w) sum += v;
        int r = rnd.Next(sum);
        for (int i = 0; i < w.Length; i++) { r -= w[i]; if (r < 0) return i; }
        return 0;
    }

    public TrashItem AddTrash(Vector2 p, int type)
    {
        var t = new TrashItem { type = type, pos = p };
        t.go = new GameObject("Sampah");
        var sr = t.go.AddComponent<SpriteRenderer>();
        sr.sprite = Art.TrashSprites[type];
        sr.sortingOrder = 3;
        t.go.transform.position = new Vector3(p.x, p.y, 0);
        t.go.transform.rotation = Quaternion.Euler(0, 0, (float)(rnd.NextDouble() * 60 - 30));
        trash.Add(t);
        return t;
    }

    Vector2 RandomNpcTile(Vector2 avoid, float minDist)
    {
        for (int i = 0; i < 500; i++)
        {
            int x = rnd.Next(world.W), y = rnd.Next(world.H);
            if (!world.NpcWalkable(x, y)) continue;
            var p = new Vector2(x + 0.5f, y + 0.5f);
            if (Vector2.Distance(p, avoid) < minDist) continue;
            return p;
        }
        return avoid;
    }

    // ---------------- Update utama ----------------
    public void Update(float dt, bool playing, bool worldActive)
    {
        animT += dt;
        if (playing)
        {
            timeLeft -= dt;
            timeUsed += dt;
            if (timeLeft <= 0) { timeLeft = 0; lost = true; }
        }
        if (player != null) UpdatePlayer(playing ? dt : 0, playing);
        UpdateTrash(playing ? dt : 0);
        if (worldActive) UpdateCars(dt, playing);
        if (playing) { UpdateLitterers(dt); UpdateRobot(dt); }

        for (int i = floats.Count - 1; i >= 0; i--)
        {
            var f = floats[i];
            f.t += dt;
            f.pos.y += dt * 0.8f;
            if (f.t > f.life) floats.RemoveAt(i);
        }
        if (toastT > 0) toastT -= dt;
        if (fullMsgCd > 0) fullMsgCd -= dt;
        if (sweepFx > 0) sweepFx -= dt;
    }

    public void Float(Vector2 p, string text, Color c, float life = 1.2f)
    {
        int recent = 0;
        foreach (var f in floats) if (f.t < 0.35f && Vector2.Distance(f.pos, p) < 1.2f) recent++;
        floats.Add(new FloatText { pos = p + Vector2.up * 0.45f * recent, text = text, color = c, life = life });
    }

    public void Toast(string text, Color c, float dur = 4f)
    {
        toast = text; toastColor = c; toastT = dur;
    }

    // ---------------- Pemain ----------------
    void UpdatePlayer(float dt, bool playing)
    {
        if (dt <= 0) { player.Sync(); return; }
        if (stun > 0) stun -= dt;
        if (invuln > 0) invuln -= dt;

        Vector2 input = Vector2.zero;
        if (stun <= 0)
        {
            if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) input.x -= 1;
            if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) input.x += 1;
            if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) input.y += 1;
            if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)) input.y -= 1;
        }
        if (input.sqrMagnitude > 0)
        {
            input.Normalize();
            float target = Mathf.Atan2(input.y, input.x) * Mathf.Rad2Deg - 90f;
            player.angle = Mathf.MoveTowardsAngle(player.angle, target, 900f * dt);
        }
        Vector2 vel = input * Save.MoveSpeed + knock;
        knock = Vector2.MoveTowards(knock, Vector2.zero, 20f * dt);
        player.pos = world.Move(player.pos, vel * dt, 0.3f);

        bool moving = input.sqrMagnitude > 0;
        int frame = moving ? 1 + ((int)(animT / 0.13f)) % 2 : 0;
        player.sr.sprite = pSprites[frame];
        float blink = (invuln > 0 && ((int)(animT * 12)) % 2 == 0) ? 0.35f : 1f;
        player.sr.color = stun > 0 ? new Color(1f, 0.6f, 0.6f, blink) : new Color(1, 1, 1, blink);
        player.Sync();

        float ra = sweepFx > 0 ? 0.25f + sweepFx : 0.10f;
        ringSr.color = carried.Count >= capacity ? new Color(1, 0.4f, 0.3f, ra) : new Color(1, 1, 0.7f, ra);
        float d = Save.PickRadius * 2f * (sweepFx > 0 ? 1f + sweepFx * 0.3f : 1f);
        ring.localScale = new Vector3(d, d, 1);

        if (playing && stun <= 0 && (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.J) || Input.GetKeyDown(KeyCode.E)))
            Action();

        // setor ke TPS
        if (carried.Count > 0)
            foreach (var dp in world.depots)
                if (Vector2.Distance(dp, player.pos) < 1.95f) { Deposit(); break; }
    }

    void Action()
    {
        if (carried.Count >= capacity) { FullWarning(); return; }
        bool sweep = Save.Owns("sapu");
        if (sweep)
        {
            sweepFx = 0.35f;
            Sfx.Play(Sfx.Sweep);
            int got = 0;
            foreach (var t in trash)
            {
                if (!t.alive || carried.Count >= capacity) continue;
                if (Vector2.Distance(t.pos, player.pos) <= 1.8f) { Collect(t); got++; }
            }
            if (carried.Count >= capacity && got > 0) FullWarning();
        }
        else
        {
            TrashItem best = null;
            float bd = 1.05f;
            foreach (var t in trash)
            {
                if (!t.alive) continue;
                float dd = Vector2.Distance(t.pos, player.pos);
                if (dd <= bd) { bd = dd; best = t; }
            }
            if (best != null) Collect(best);
        }
    }

    void FullWarning()
    {
        if (fullMsgCd > 0) return;
        fullMsgCd = 2f;
        Sfx.Play(Sfx.Error);
        Float(player.pos + Vector2.up * 0.8f, "Kantong penuh! Ke TPS!", PixelUI.Red, 1.6f);
    }

    void Collect(TrashItem t)
    {
        t.alive = false;
        if (t.go != null) Object.Destroy(t.go);
        carried.Add(t.type);
        Sfx.Play(Sfx.Pickup, 0.8f);
        var tt = Content.Trash[t.type];
        Float(t.pos, "+" + tt.name, Content.CategoryColors[tt.category], 0.9f);
        if (!factShown[t.type] || toastT <= 0)
        {
            factShown[t.type] = true;
            Toast(tt.name + " (" + Content.CategoryNames[tt.category] + "): " + tt.fact, Content.CategoryColors[tt.category], 5f);
        }
    }

    void Deposit()
    {
        int[] cat = new int[3];
        int coins = 0;
        foreach (int ty in carried) { var tt = Content.Trash[ty]; cat[tt.category]++; coins += tt.value; }
        int n = carried.Count;
        carried.Clear();
        deposited += n;
        coinsEarned += coins;
        Save.Coins += coins;
        Sfx.Play(Sfx.Deposit);
        Float(player.pos + Vector2.up * 0.6f, "+" + coins + " \x01", PixelUI.Gold, 1.4f);
        var parts = new List<string>();
        for (int i = 0; i < 3; i++) if (cat[i] > 0) parts.Add(cat[i] + " " + Content.CategoryNames[i]);
        Toast("TPS: " + n + " sampah dipilah -> " + string.Join(", ", parts.ToArray()) + ". Organik jadi kompos, anorganik didaur ulang, B3 diolah khusus.", PixelUI.Green, 4.5f);
        if (deposited >= def.target) won = true;
    }

    // ---------------- Sampah (efek sedot vacuum) ----------------
    void UpdateTrash(float dt)
    {
        if (player != null && tier >= 2 && dt > 0 && stun <= 0)
        {
            float r = Save.PickRadius;
            foreach (var t in trash)
            {
                if (!t.alive) continue;
                float d = Vector2.Distance(t.pos, player.pos);
                if (d > r) { t.pulled = false; continue; }
                if (carried.Count >= capacity) { if (d < 1.2f) FullWarning(); t.pulled = false; continue; }
                t.pulled = true;
                t.pos = Vector2.MoveTowards(t.pos, player.pos, (3f + (r - d) * 4f) * dt);
                t.scale = Mathf.Clamp(d / 1.2f, 0.4f, 1f);
                if (Vector2.Distance(t.pos, player.pos) < 0.35f) Collect(t);
            }
        }
        for (int i = trash.Count - 1; i >= 0; i--)
        {
            var t = trash[i];
            if (!t.alive) { trash.RemoveAt(i); continue; }
            if (t.go != null)
            {
                t.go.transform.position = new Vector3(t.pos.x, t.pos.y, 0);
                if (t.pulled) t.go.transform.Rotate(0, 0, 720f * dt);
                t.go.transform.localScale = new Vector3(t.scale, t.scale, 1);
            }
        }
    }

    // ---------------- Mobil (AI sederhana: ikut rute, rem bila ada halangan) ----------------
    void UpdateCars(float dt, bool playing)
    {
        foreach (var c in cars)
        {
            Vector2 ahead = c.pos + c.dir * 1.5f;
            bool block = false, forPlayer = false;
            if (player != null && Vector2.Distance(ahead, player.pos) < 0.95f) { block = true; forPlayer = true; }
            bool carBlock = false;
            if (c.ignoreT > 0) c.ignoreT -= dt;
            else
                foreach (var o in cars)
                    if (o != c && Vector2.Distance(ahead, o.pos) < 1.1f && Vector2.Dot(o.pos - c.pos, c.dir) > 0) carBlock = true;
            // pemecah kebuntuan di persimpangan
            if (carBlock) { c.blockedT += dt; if (c.blockedT > 1.5f) { c.ignoreT = 1.2f; c.blockedT = 0; carBlock = false; } }
            else c.blockedT = 0;
            if (carBlock) block = true;
            float targetSpeed = block ? 0f : c.route.speed;
            c.speed = Mathf.MoveTowards(c.speed, targetSpeed, (block ? 16f : 5f) * dt);
            if (c.honkCd > 0) c.honkCd -= dt;
            if (forPlayer && playing && c.honkCd <= 0)
            {
                c.honkCd = 2.5f;
                Sfx.Play(Sfx.Honk, 0.6f);
                Float(c.pos + Vector2.up * 0.9f, "TIN TIN!", PixelUI.Gold, 0.8f);
            }
            float prevS = c.s;
            c.s += c.speed * dt;
            if (!c.route.loop && c.s >= c.length) c.s = 0;
            c.Eval();
            if (!c.route.loop && c.s < prevS) c.angle = Mathf.Atan2(c.dir.y, c.dir.x) * Mathf.Rad2Deg - 90f;
            float target = Mathf.Atan2(c.dir.y, c.dir.x) * Mathf.Rad2Deg - 90f;
            c.angle = Mathf.MoveTowardsAngle(c.angle, target, 400f * dt);
            c.Sync();

            if (playing && player != null && invuln <= 0)
            {
                Vector2 rel = player.pos - c.pos;
                Vector2 side = new Vector2(-c.dir.y, c.dir.x);
                float along = Vector2.Dot(rel, c.dir), lat = Vector2.Dot(rel, side);
                if (Mathf.Abs(along) < 1.05f && Mathf.Abs(lat) < 0.72f && c.speed > 0.5f) HitByCar(side * Mathf.Sign(lat == 0 ? 1 : lat));
            }
        }
    }

    void HitByCar(Vector2 push)
    {
        stun = 1.2f;
        invuln = 2.4f;
        knock = push * 7f;
        Sfx.Play(Sfx.Hit);
        int drop = Mathf.Min(2, carried.Count);
        for (int i = 0; i < drop; i++)
        {
            int ty = carried[carried.Count - 1];
            carried.RemoveAt(carried.Count - 1);
            Vector2 p = player.pos + new Vector2((float)rnd.NextDouble() * 2 - 1, (float)rnd.NextDouble() * 2 - 1);
            if (world.Solid(Mathf.FloorToInt(p.x), Mathf.FloorToInt(p.y))) p = player.pos;
            AddTrash(p, ty);
        }
        Float(player.pos + Vector2.up * 0.8f, drop > 0 ? "Aduh! Sampah tercecer!" : "Aduh! Hati-hati!", PixelUI.Red, 1.4f);
    }

    // ---------------- Warga pembuang sampah (AI) ----------------
    void UpdateLitterers(float dt)
    {
        foreach (var l in litterers)
        {
            l.animT += dt;
            if (l.alertT > 0) l.alertT -= dt;
            if (Vector2.Distance(l.pos, l.target) < 0.15f)
            {
                for (int i = 0; i < 20; i++)
                {
                    int x = Mathf.FloorToInt(l.pos.x) + rnd.Next(-5, 6), y = Mathf.FloorToInt(l.pos.y) + rnd.Next(-5, 6);
                    if (world.NpcWalkable(x, y)) { l.target = new Vector2(x + 0.5f, y + 0.5f); break; }
                }
            }
            Vector2 dir = (l.target - l.pos);
            float spd = l.converted ? 1.3f : 1.7f;
            Vector2 step = Vector2.ClampMagnitude(dir, spd * dt);
            Vector2 np = world.Move(l.pos, step, 0.28f);
            if ((np - l.pos).sqrMagnitude < step.sqrMagnitude * 0.25f || world.IsRoadAt(np)) l.target = l.pos; // terhalang -> cari tujuan baru
            else l.pos = np;
            if (dir.sqrMagnitude > 0.001f) l.angle = Mathf.MoveTowardsAngle(l.angle, Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - 90f, 500f * dt);
            var spr = Art.Person(l.converted ? "good" : "litter");
            l.sr.sprite = spr[1 + ((int)(l.animT / 0.18f)) % 2];
            l.Sync();

            if (l.converted) continue;

            float pd = Vector2.Distance(l.pos, player.pos);
            if (pd < 1.7f) l.progress += dt / 1.1f;
            else l.progress = Mathf.Max(0, l.progress - dt * 0.5f);
            if (l.progress >= 1f)
            {
                l.converted = true;
                converted++;
                Save.Coins += 5; coinsEarned += 5;
                Sfx.Play(Sfx.Thanks);
                Float(l.pos + Vector2.up * 0.8f, "Terima kasih sudah mengingatkan!", PixelUI.Green, 2f);
                Toast("Kamu mengingatkan warga untuk tidak buang sampah sembarangan. +5 koin! Mengubah kebiasaan sama pentingnya dengan membersihkan.", PixelUI.Green, 4.5f);
                continue;
            }

            l.dropT -= dt;
            if (l.dropT <= 0)
            {
                l.dropT = 6f + (float)rnd.NextDouble() * 5f - index * 0.5f;
                if (trash.Count < def.trashCount + 12)
                {
                    AddTrash(l.pos + new Vector2(0.1f, -0.2f), RandomType());
                    l.alertT = 1.5f;
                    if (Vector2.Distance(l.pos, player.pos) < 9f) Sfx.Play(Sfx.Litter, 0.7f);
                }
            }
        }
    }

    // ---------------- Robot pembersih (AI) ----------------
    void UpdateRobot(float dt)
    {
        if (robot == null) return;
        robot.bob += dt;
        if (robot.cd > 0) robot.cd -= dt;
        Vector2 goal;
        bool full = carried.Count >= capacity;
        if (robot.target != null && (!robot.target.alive || full)) robot.target = null;
        if (robot.target == null && robot.cd <= 0 && !full)
        {
            float best = 4.5f;
            foreach (var t in trash)
            {
                if (!t.alive || t.pulled) continue;
                float d = Vector2.Distance(t.pos, robot.pos);
                if (d < best && Vector2.Distance(t.pos, player.pos) < 7f) { best = d; robot.target = t; }
            }
        }
        if (robot.target != null)
        {
            goal = robot.target.pos;
            if (Vector2.Distance(robot.pos, goal) < 0.3f)
            {
                var t = robot.target;
                robot.target = null;
                robot.cd = 0.7f;
                Collect(t);
            }
        }
        else
        {
            float a = animT * 1.5f;
            goal = player.pos + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * 1.1f;
        }
        float spd = robot.target != null ? 4.5f : 6f;
        robot.pos = Vector2.MoveTowards(robot.pos, goal, spd * dt);
        robot.angle = Mathf.Sin(robot.bob * 3f) * 8f;
        robot.Sync();
        robot.body.localPosition = new Vector3(0, 0.15f + Mathf.Sin(robot.bob * 5f) * 0.06f, 0);
    }

    // ---------------- Kamera ----------------
    public void UpdateCamera(Camera cam, float dt)
    {
        if (cam == null) return;
        int zoom = Mathf.Max(1, Mathf.RoundToInt(Screen.height / 240f));
        cam.orthographicSize = Screen.height / (2f * 16f * zoom);
        Vector2 target;
        if (player != null) target = player.pos;
        else
        {
            demoT += dt * 0.12f;
            target = new Vector2(world.W / 2f + Mathf.Cos(demoT) * world.W * 0.3f, world.H / 2f + Mathf.Sin(demoT * 1.3f) * world.H * 0.25f);
        }
        camPos = Vector2.Lerp(camPos, target, 1f - Mathf.Exp(-6f * dt));
        float hh = cam.orthographicSize, hw = hh * cam.aspect;
        float x = world.W <= hw * 2 ? world.W / 2f : Mathf.Clamp(camPos.x, hw, world.W - hw);
        float y = world.H <= hh * 2 ? world.H / 2f : Mathf.Clamp(camPos.y, hh, world.H - hh);
        float ppu = 16f * zoom;
        x = Mathf.Round(x * ppu) / ppu; y = Mathf.Round(y * ppu) / ppu;
        cam.transform.position = new Vector3(x, y, -10);
    }

    public void SnapCamera(Camera cam)
    {
        if (player != null) camPos = player.pos;
        UpdateCamera(cam, 10f);
    }

    public void Destroy()
    {
        world.Destroy();
        if (player != null) player.Destroy();
        foreach (var t in trash) if (t.go != null) Object.Destroy(t.go);
        foreach (var c in cars) c.Destroy();
        foreach (var l in litterers) l.Destroy();
        if (robot != null) robot.Destroy();
    }

    public int Stars()
    {
        float f = timeLeft / timeLimit;
        if (f >= 0.4f) return 3;
        if (f >= 0.2f) return 2;
        return 1;
    }
}
