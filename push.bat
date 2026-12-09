@echo off
cd /d "%~dp0"
echo [1/2] Build ulang KotaBersih.exe dari source terbaru...
call "%~dp0build.bat"
echo.
echo [2/2] Push ke GitHub (Gervik002/Game-SDGS)...
echo ==== push %date% %time% ==== > push.log
where git >> push.log 2>&1 || (echo Git tidak ditemukan. Install Git for Windows terlebih dulu. & echo GIT_NOT_FOUND >> push.log & pause & exit /b 1)
if not exist .git git init >> push.log 2>&1
git config user.name >nul 2>&1 || git config user.name "Gervik002"
git config user.email >nul 2>&1 || git config user.email "Gervik002@users.noreply.github.com"
git add -A >> push.log 2>&1
git commit -m "Kota Bersih: Misi SDGs - project Unity, build exe, laporan GDD, dan presentasi" >> push.log 2>&1
git branch -M main >> push.log 2>&1
git remote remove origin >nul 2>&1
git remote add origin https://github.com/Gervik002/Game-SDGS.git >> push.log 2>&1
git fetch origin >> push.log 2>&1
git rev-parse --verify origin/main >nul 2>&1 && git merge origin/main --allow-unrelated-histories -X ours -m "Gabung dengan isi repo sebelumnya" >> push.log 2>&1
git push -u origin main >> push.log 2>&1
if errorlevel 1 (echo PUSH_FAILED >> push.log & echo Push gagal, lihat push.log) else (echo PUSH_OK >> push.log & echo Push berhasil!)
echo Cek https://github.com/Gervik002/Game-SDGS
timeout /t 15
