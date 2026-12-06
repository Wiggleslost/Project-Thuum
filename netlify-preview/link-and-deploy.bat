@echo off
setlocal enabledelayedexpansion

cd /d "C:\Users\blueg\ThuumLauncher\netlify-preview"

echo Linking to Netlify site: frolicking-entremet-a55928
"C:\Program Files\nodejs\node.exe" "C:\Users\blueg\AppData\Roaming\npm\node_modules\netlify-cli\bin\run.js" link --id=frolicking-entremet-a55928 --yes

echo.
echo Now deploying...
"C:\Program Files\nodejs\node.exe" "C:\Users\blueg\AppData\Roaming\npm\node_modules\netlify-cli\bin\run.js" deploy --prod --dir=.

endlocal
