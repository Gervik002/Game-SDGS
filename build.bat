@echo off
REM Build otomatis Kota Bersih (Unity 2021.3.15f1) menjadi Build\KotaBersih.exe
set UNITY=C:\Program Files\Unity\Hub\Editor\2021.3.15f1\Editor\Unity.exe
echo Membangun Kota Bersih... (proses pertama bisa memakan waktu beberapa menit)
start "" /wait "%UNITY%" -batchmode -quit -projectPath "%~dp0KotaBersih_Unity" -executeMethod BuildScript.BuildWindows -logFile "%~dp0build.log"
echo Selesai dengan kode %ERRORLEVEL%. Lihat build.log untuk detail.
