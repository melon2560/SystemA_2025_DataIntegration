@echo off
chcp 65001 > nul

setlocal
set BASEDIR=%~dp0

set CATEGORY=%1
set START=%2
set END=%3

"%BASEDIR%Batch.exe" %CATEGORY% %START% %END%

set RET=%ERRORLEVEL%

if %RET%==0 (
    echo 正常終了
) else (
    echo 異常終了
)

endlocal & exit /b %RET%
