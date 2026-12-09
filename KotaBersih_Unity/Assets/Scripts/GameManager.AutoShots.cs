using System.Collections;
using System.IO;
using UnityEngine;

// Mode dokumentasi: KotaBersih.exe -autoshots
// Menjalankan semua layar secara otomatis dan menyimpan screenshot ke folder Laporan/screenshots.
public partial class GameManager
{
    string shotDir;

    IEnumerator AutoShots()
    {
        Save.NoSave = true;
        Screen.SetResolution(1280, 720, FullScreenMode.Windowed);
        shotDir = Path.GetFullPath(Path.Combine(Application.dataPath, "../../Laporan/screenshots"));
        Directory.CreateDirectory(shotDir);
        string logPath = Path.Combine(shotDir, "_log.txt");
        File.WriteAllText(logPath, "autoshots start\n");
        Application.logMessageReceived += (msg, st, type) =>
        {
            if (type == LogType.Error || type == LogType.Exception || type == LogType.Assert)
                File.AppendAllText(logPath, type + ": " + msg + "\n" + st + "\n");
        };

        yield return new WaitForSeconds(1.6f);
        yield return Shot("01_splash_logo");
        stateT = 5.2f;
        yield return new WaitForSeconds(0.4f);
        yield return Shot("02_splash_tim");

        ToMenu(St.Title);
        yield return new WaitForSeconds(1.5f);
        yield return Shot("03_menu_utama");
        Go(St.LevelSelect);
        yield return new WaitForSeconds(0.8f);
        yield return Shot("04_pilih_level");
        shopBack = St.Title; Go(St.Shop);
        yield return new WaitForSeconds(0.8f);
        yield return Shot("05_toko");
        eduPage = 1; Go(St.Edu);
        yield return new WaitForSeconds(0.8f);
        yield return Shot("06_edukasi_sdg11");
        eduPage = 6; Go(St.Edu);
        yield return new WaitForSeconds(0.8f);
        yield return Shot("07_edukasi_pilah");
        Go(St.HowTo);
        yield return new WaitForSeconds(0.8f);
        yield return Shot("08_cara_bermain");

        StartLevel(0);
        yield return new WaitForSeconds(1.2f);
        yield return Shot("09_briefing");

        string[] names = { "10_gameplay_taman", "11_gameplay_pasar", "12_gameplay_pusat_kota", "13_gameplay_pantai" };
        for (int i = 0; i < levels.Length; i++)
        {
            if (i > 0) StartLevel(i);
            session.Begin(); state = St.Playing; stateT = 0; fade = 0;
            yield return new WaitForSeconds(1.5f);
            session.DebugCollect(3 + i);
            yield return new WaitForSeconds(0.7f);
            yield return Shot(names[i]);
        }

        StartLevel(0);
        session.Begin(); state = St.Playing; fade = 0;
        yield return new WaitForSeconds(0.5f);
        session.DebugCollect(6);
        session.DebugDeposit();
        session.timeLeft = 70f; session.timeUsed = 50f;
        FinishLevel(true);
        yield return new WaitForSeconds(1.0f);
        yield return Shot("14_hasil_menang");

        StartLevel(1);
        session.Begin(); state = St.Playing; fade = 0;
        yield return new WaitForSeconds(0.3f);
        session.timeLeft = 0.05f;
        yield return new WaitForSeconds(1.2f);
        yield return Shot("15_hasil_kalah");

        StartLevel(2);
        session.Begin(); state = St.Playing; fade = 0;
        yield return new WaitForSeconds(0.6f);
        Go(St.Paused); fade = 0;
        yield return new WaitForSeconds(0.4f);
        yield return Shot("16_jeda");

        if (session != null) session.Destroy();
        session = new Session(3, levels[3], true); session.SnapCamera(cam);
        Go(St.Ending);
        yield return new WaitForSeconds(1.0f);
        yield return Shot("17_tamat");
        Go(St.Credits);
        yield return new WaitForSeconds(0.8f);
        yield return Shot("18_kredit");

        // Alat lengkap (vacuum + robot) - hanya untuk dokumentasi, tidak disimpan
        Save.Forced = new System.Collections.Generic.HashSet<string> { "sapu", "vacuum", "robot", "gerobak", "sepatu" };
        StartLevel(3);
        yield return new WaitForSeconds(0.8f);
        yield return Shot("19_briefing_alat_lengkap");
        session.Begin(); state = St.Playing; stateT = 0; fade = 0;
        session.DebugMoveNearTrash();
        yield return new WaitForSeconds(0.35f);
        yield return Shot("20_vacuum_robot");
        Save.Forced = null;

        StartLevel(1);
        session.Begin(); state = St.Playing; stateT = 0; fade = 0;
        yield return new WaitForSeconds(4.5f);
        session.DebugMoveNearLitterer();
        yield return new WaitForSeconds(0.6f);
        session.DebugMoveNearLitterer();
        yield return Shot("21_ingatkan_warga");
        yield return new WaitForSeconds(1.2f);
        yield return Shot("22_warga_sadar");

        File.AppendAllText(logPath, "autoshots done\n");
        Application.Quit();
    }

    IEnumerator Shot(string name)
    {
        yield return new WaitForEndOfFrame();
        var tex = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, false);
        tex.ReadPixels(new Rect(0, 0, Screen.width, Screen.height), 0, 0);
        tex.Apply();
        File.WriteAllBytes(Path.Combine(shotDir, name + ".png"), tex.EncodeToPNG());
        Destroy(tex);
    }
}
