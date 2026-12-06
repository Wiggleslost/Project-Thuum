@echo off
setlocal enabledelayedexpansion

REM Navigate to project
cd /d "C:\Users\blueg\ThuumLauncher\netlify-preview"

echo Verifying files...
echo Current directory: !CD!
dir /B index.html
echo.

echo Deploying to Netlify production...
"C:\Program Files\nodejs\node.exe" "C:\Users\blueg\AppData\Roaming\npm\node_modules\netlify-cli\bin\run.js" deploy --prod --dir=.

endlocal
