@echo off
setlocal enabledelayedexpansion

REM Add Node.js to PATH
set "PATH=C:\Program Files\nodejs;!PATH!"

REM Run netlify
"C:\Program Files\nodejs\npm.cmd" exec -- netlify %*

endlocal
