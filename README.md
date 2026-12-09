# Kota Bersih: Misi SDGs

Game edukasi SDGs bergaya pixel art dengan kamera tampak atas (seperti GTA 1 & 2).
Pemain berperan sebagai petugas kebersihan yang memungut sampah di kota lalu menyetorkannya ke TPS
sebelum waktu habis (mode **time attack**). Koin dari sampah yang disetor bisa dipakai di **toko**
untuk membeli sapu, vacuum cleaner, gerobak, sepatu lari, robot pembersih, dan jam pasir.

**Tim (Teknik Informatika, Universitas Sam Ratulangi)**

| Nama | NIM |
|---|---|
| GERVIC NATHANAEL KAWENGIAN | 230211060097 |
| CLAYTON BEJR JOSHUA WUISAN | 220211060211 |

## Cara main
1. Jalankan `Build/KotaBersih.exe` (Windows 64-bit).
2. **WASD / panah**: bergerak, **SPASI**: pungut/sapu sampah, **ESC**: jeda.
3. Dekati TPS (kotak hijau) untuk menyetor sampah. Capai target sebelum waktu habis.
4. Dekati warga yang membuang sampah sembarangan untuk mengingatkan mereka.
5. Hindari mobil di jalan raya.

## Level
| Level | Lokasi | Target | Waktu | Tema SDGs |
|---|---|---|---|---|
| 1 | Taman Kota | 15 | 2:00 | SDG 11 & 15 |
| 2 | Pasar Bersehati | 25 | 2:30 | SDG 3 & 12 |
| 3 | Pusat Kota | 34 | 2:50 | SDG 11 & 13 |
| 4 | Pantai Malalayang | 40 | 3:00 | SDG 14 & 6 |

## Struktur folder
- `Build/` — hasil build siap main (`KotaBersih.exe`).
- `KotaBersih_Unity/` — project Unity 2021.3.15f1 (semua kode di `Assets/Scripts`).
- `Laporan/` — Game Design Document (DOCX & PDF).
- `build.bat` — build ulang exe lewat command line (Unity 2021.3.15f1).
- `shots.bat` — mode dokumentasi: menjalankan game otomatis & menyimpan screenshot ke `Laporan/screenshots`.
- `push.bat` — build ulang lalu push ke GitHub.

## Catatan teknis
Seluruh grafis pixel art, font, musik, dan efek suara dibuat secara prosedural di dalam kode C#,
sehingga project tidak bergantung pada aset pihak ketiga. Logo milik Universitas Sam Ratulangi.
