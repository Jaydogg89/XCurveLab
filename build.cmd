@echo off
cd /d "%~dp0"
"%windir%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /platform:x64 /optimize+ /win32icon:Crossfade.ico /target:winexe /out:XCurveLab.exe XCurveLab.cs HidHide.cs

