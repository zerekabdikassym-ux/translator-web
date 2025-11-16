@echo off
echo ===============================================
echo Restoring NuGet packages for all projects...
echo ===============================================
dotnet restore TranslatorFullProject.sln
echo.
echo Done! Now you can run the application.
pause

