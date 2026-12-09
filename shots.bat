@echo off
REM Mode dokumentasi: menjalankan game otomatis dan menyimpan screenshot ke Laporan\screenshots
start "" /wait "%~dp0Build\KotaBersih.exe" -autoshots -screen-width 1280 -screen-height 720 -screen-fullscreen 0
