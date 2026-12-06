@echo off
setlocal enabledelayedexpansion

REM Set up paths
set "NODE_PATH=C:\Program Files\nodejs\node.exe"
set "NETLIFY_JS=C:\Users\blueg\AppData\Roaming\npm\node_modules\netlify-cli\bin\run.js"
set "PROJECT_PATH=C:\Users\blueg\ThuumLauncher\netlify-preview"
set "SITE_ID=frolicking-entremet-a55928"

REM Change to project directory
cd /d "!PROJECT_PATH!"

echo.
echo ========================================
echo Deploying to Netlify
echo ========================================
echo Project: !PROJECT_PATH!
echo Site: !SITE_ID!
echo.

REM Deploy with explicit site ID
"!NODE_PATH!" "!NETLIFY_JS!" deploy --prod --site=!SITE_ID! --dir=.

echo.
echo Deployment complete!
echo Check live site: https://!SITE_ID!.netlify.app
echo.
endlocal
