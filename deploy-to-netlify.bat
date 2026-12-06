@echo off
set "NODE_PATH=C:\Program Files\nodejs"
set "NETLIFY_BIN=%NODE_PATH%\node.exe C:\Users\blueg\AppData\Roaming\npm\node_modules\netlify-cli\bin\run.js"
set "PROJECT_PATH=C:\Users\blueg\ThuumLauncher\netlify-preview"

cd /d "!PROJECT_PATH!"

echo Deploying to Netlify production...
echo.

"%NODE_PATH%\node.exe" "C:\Users\blueg\AppData\Roaming\npm\node_modules\netlify-cli\bin\run.js" deploy --prod --dir=.

echo.
echo Deployment complete!
