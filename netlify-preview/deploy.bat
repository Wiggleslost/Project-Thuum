@echo off
setlocal

REM Navigate to the correct project folder
cd /d "C:\Users\blueg\ThuumLauncher\netlify-preview"

echo Current directory: !CD!
echo Verifying files...
dir /B index.html

echo.
echo Deploying to Netlify...
echo.

REM Deploy using the netlify CLI
"C:\Program Files\nodejs\node.exe" "C:\Users\blueg\AppData\Roaming\npm\node_modules\netlify-cli\bin\run.js" deploy --prod --dir=.

echo.
echo Done!
endlocal
