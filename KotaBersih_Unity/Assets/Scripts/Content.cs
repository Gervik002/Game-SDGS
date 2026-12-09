using System.Collections.Generic;
using UnityEngine;

// ---------------------------------------------------------------
//  Data permainan: definisi level, jenis sampah, toko, & teks edukasi
// ---------------------------------------------------------------

public class CarRoute
{
    public bool loop;          // true = berputar, false = lurus lalu muncul lagi dari awal
    public int count;
    public float speed;
    public Vector2Int[] points;
    public CarRoute(bool loop, int count, float speed, params Vector2Int[] pts)
    {
        this.loop = loop; this.count = count; this.speed = speed; points = pts;
    }
}

public class LevelDef
{
    public int id;
    public string name, subtitle, sdg;
    public Vector2Int spawn;
    public int trashCount, target, timeLimit, litterers, seed;
    public string[] rows;
    public List<CarRoute> loops = new List<CarRoute>();
}

public class TrashType
{
    public string name;
    public int category;   // 0 organik, 1 anorganik, 2 B3
    public int value;
    public string fact;
    public TrashType(string n, int c, int v, string f) { name = n; category = c; value = v; fact = f; }
}

public class ShopItem
{
    public string key, name, desc;
    public int price;
    public bool consumable;
    public ShopItem(string k, string n, int p, string d, bool cons = false) { key = k; name = n; price = p; desc = d; consumable = cons; }
}

public class EduPage
{
    public string title, body;
    public Color color;
    public EduPage(string t, Color c, string b) { title = t; color = c; body = b; }
}

public static class Content
{
    public static readonly string[] CategoryNames = { "Organik", "Anorganik", "B3" };
    public static readonly Color[] CategoryColors =
    {
        new Color32(96, 200, 90, 255),
        new Color32(250, 205, 60, 255),
        new Color32(235, 80, 70, 255)
    };

    public static readonly TrashType[] Trash =
    {
        new TrashType("Botol Plastik", 1, 3, "Botol plastik butuh sekitar 450 tahun untuk terurai. Daur ulang jadi barang baru!"),
        new TrashType("Kaleng Minuman", 1, 3, "Kaleng aluminium bisa didaur ulang berkali-kali tanpa kehilangan kualitas."),
        new TrashType("Kantong Plastik", 1, 3, "Penyu sering memakan kantong plastik karena mengira itu ubur-ubur."),
        new TrashType("Kertas Bekas", 1, 2, "Mendaur ulang kertas berarti lebih sedikit pohon yang ditebang."),
        new TrashType("Kulit Pisang", 0, 2, "Sampah organik seperti kulit pisang bisa diolah menjadi kompos penyubur tanah."),
        new TrashType("Sisa Makanan", 0, 2, "Sisa makanan yang menumpuk di TPA menghasilkan gas metana yang memanaskan bumi."),
        new TrashType("Baterai Bekas", 2, 6, "Baterai mengandung logam berat (B3) yang bisa mencemari tanah dan air."),
        new TrashType("Styrofoam", 1, 3, "Styrofoam hampir tidak bisa terurai dan mudah pecah menjadi mikroplastik."),
    };

    // bobot kemunculan jenis sampah per level (index = jenis sampah)
    public static readonly int[][] TrashWeights =
    {
        new[] { 4, 3, 3, 4, 3, 2, 1, 1 },   // Taman
        new[] { 2, 1, 4, 2, 5, 6, 1, 2 },   // Pasar
        new[] { 4, 4, 3, 4, 1, 2, 2, 2 },   // Pusat kota
        new[] { 6, 3, 5, 1, 1, 1, 1, 4 },   // Pantai
    };

    public static readonly ShopItem[] Shop =
    {
        new ShopItem("sapu", "Sapu Lidi", 50, "Tekan SPASI untuk menyapu semua sampah dalam jangkauan sekaligus."),
        new ShopItem("sepatu", "Sepatu Lari", 70, "Bergerak 35% lebih cepat keliling kota."),
        new ShopItem("gerobak", "Gerobak Sampah", 90, "Kapasitas angkut naik dari 8 menjadi 20 sampah."),
        new ShopItem("vacuum", "Vacuum Cleaner", 200, "Menyedot sampah di sekitarmu secara otomatis. Jangkauan lebar!"),
        new ShopItem("robot", "Robot Pembersih", 300, "Robot kecil yang ikut berpatroli dan memungut sampah untukmu."),
        new ShopItem("jam", "Jam Pasir", 30, "Tambah 20 detik di level berikutnya. Sekali pakai (maks. 3).", true),
    };

    public static string[] Briefing =
    {
        "Festival akhir pekan meninggalkan banyak sampah di Taman Kota. Bersihkan sebelum anak-anak datang bermain!",
        "Pasar Bersehati sedang ramai. Sampah sayur dan plastik berserakan. Ada pengunjung yang suka buang sampah sembarangan - dekati mereka untuk mengingatkan!",
        "Selokan di Pusat Kota tersumbat sampah dan hujan deras akan segera turun. Cepat bersihkan jalanan sebelum banjir!",
        "Ombak membawa sampah plastik ke Pantai Malalayang. Kumpulkan semuanya sebelum terseret kembali ke laut!",
    };

    public static string[] WhyItMatters =
    {
        "Taman hijau adalah paru-paru kota. Taman yang bersih membuat udara lebih segar dan menjadi tempat bermain yang aman bagi semua (SDG 11 & 15).",
        "Sampah di pasar mengundang lalat dan tikus pembawa penyakit seperti diare dan leptospirosis (SDG 3). Sampah organik pasar bisa diolah jadi kompos (SDG 12).",
        "Sampah yang menyumbat selokan menyebabkan banjir. Sampah yang dibakar atau membusuk melepaskan gas rumah kaca yang memperparah perubahan iklim (SDG 11 & 13).",
        "Sebagian besar sampah di laut berasal dari darat. Plastik melukai penyu, ikan, dan terumbu karang, lalu kembali ke kita sebagai mikroplastik (SDG 14 & 6).",
    };

    public static readonly EduPage[] Edu =
    {
        new EduPage("Apa itu SDGs?", new Color32(80, 170, 230, 255),
            "SDGs (Sustainable Development Goals) adalah 17 Tujuan Pembangunan Berkelanjutan yang disepakati negara-negara anggota PBB untuk dicapai pada tahun 2030.\n\nTujuannya: menghapus kemiskinan, menjaga bumi, dan memastikan semua orang hidup sehat dan sejahtera. Mengelola sampah dengan benar adalah langkah kecil yang mendukung banyak tujuan SDGs sekaligus!"),
        new EduPage("SDG 11 - Kota Berkelanjutan", new Color32(250, 160, 40, 255),
            "Kota yang berkelanjutan adalah kota yang aman, bersih, dan nyaman ditinggali.\n\nSampah yang berserakan menyumbat selokan sehingga memicu banjir, membuat lingkungan kumuh, dan merusak ruang publik seperti taman. Membersihkan kota berarti membuat rumah kita bersama lebih layak huni."),
        new EduPage("SDG 3 - Hidup Sehat", new Color32(90, 190, 90, 255),
            "Tumpukan sampah menjadi sarang lalat, tikus, dan nyamuk.\n\nLalat dapat menyebarkan diare, tikus dapat menyebarkan leptospirosis, dan genangan air di sampah bisa menjadi tempat nyamuk demam berdarah berkembang biak. Lingkungan bersih = tubuh lebih sehat!"),
        new EduPage("SDG 12 - Konsumsi Bertanggung Jawab", new Color32(200, 150, 50, 255),
            "Ingat prinsip 3R:\n\nREDUCE - kurangi barang sekali pakai, bawa tas belanja & botol minum sendiri.\nREUSE - gunakan kembali barang yang masih layak.\nRECYCLE - daur ulang plastik, kertas, dan kaleng lewat bank sampah.\n\nSampah yang dipilah bisa bernilai ekonomi!"),
        new EduPage("SDG 13 - Perubahan Iklim", new Color32(60, 130, 80, 255),
            "Sampah organik yang menumpuk di TPA membusuk tanpa udara dan menghasilkan gas metana, gas rumah kaca yang jauh lebih kuat dari karbon dioksida.\n\nMembakar sampah juga mencemari udara. Solusinya: olah sampah organik menjadi kompos dan jangan membakar sampah."),
        new EduPage("SDG 14 & 6 - Laut & Air Bersih", new Color32(40, 120, 220, 255),
            "Sampah yang dibuang sembarangan terbawa hujan ke selokan, sungai, lalu ke laut.\n\nPlastik di laut melukai penyu, burung, dan ikan, lalu terpecah menjadi mikroplastik yang bisa masuk ke rantai makanan dan air yang kita minum. Laut bersih dimulai dari kota yang bersih!"),
        new EduPage("Memilah Sampah", new Color32(150, 110, 210, 255),
            "Di TPS, sampah yang kamu kumpulkan dipilah menjadi 3 jenis:\n\nORGANIK (hijau): sisa makanan, daun, kulit buah -> dijadikan kompos.\nANORGANIK (kuning): plastik, kaleng, kertas, styrofoam -> didaur ulang.\nB3 (merah): baterai, lampu, obat kedaluwarsa -> diolah secara khusus karena berbahaya."),
        new EduPage("Apa yang Bisa Kamu Lakukan?", new Color32(230, 90, 90, 255),
            "- Buang sampah pada tempatnya, sekecil apa pun.\n- Bawa tumbler dan tas belanja sendiri.\n- Pilah sampah di rumah dan setor ke bank sampah.\n- Ikut kerja bakti di lingkunganmu.\n- Ingatkan teman yang membuang sampah sembarangan dengan sopan.\n\nPerubahan besar dimulai dari kebiasaan kecil!"),
    };

    public static string[] HowTo =
    {
        "W A S D / Panah : bergerak",
        "SPASI : pungut / sapu sampah",
        "Dekati TPS (tempat sampah hijau) untuk menyetor sampah",
        "Dekati warga yang membuang sampah untuk mengingatkan",
        "Hindari mobil di jalan raya!",
        "ESC : jeda permainan",
    };
}
