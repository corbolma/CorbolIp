@echo off
rem Compila ed esegue i test della scansione della rete (tests\NetScanTests.cs) insieme ai sorgenti dell'app.
rem Il test non entra in CorbolIp.exe. "test-netscan.bat --live" fa anche una scansione vera della rete del PC.
setlocal
set CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe
if not exist "%CSC%" set CSC=%WINDIR%\Microsoft.NET\Framework\v4.0.30319\csc.exe
if not exist "%CSC%" (
  echo Compilatore csc.exe non trovato.
  exit /b 1
)
for %%I in ("%CSC%") do set WPF=%%~dpIWPF
cd /d "%~dp0"
"%CSC%" /nologo /codepage:65001 /target:exe /out:tests\NetScanTests.exe /main:CorbolIp.NetScanTests /nowarn:0162,0168,0169,0219,0414,0649 ^
  /r:System.Windows.Forms.dll /r:System.Drawing.dll /r:System.Core.dll /r:System.Web.Extensions.dll /r:System.Security.dll /r:System.IO.Compression.dll /r:System.IO.Compression.FileSystem.dll ^
  /r:"%WPF%\PresentationFramework.dll" /r:"%WPF%\PresentationCore.dll" /r:"%WPF%\WindowsBase.dll" /r:System.Xaml.dll ^
  CorbolIp.cs SpeedTest.cs Diagnostics.cs DiagTools.cs NetEvents.cs NetStats.cs AiChat.cs HistoryForm.cs Help.cs Welcome.cs Ai.cs AiLocal.cs ClaudeCode.cs AiSettingsForm.cs Anon.cs Version.cs Lang.cs OldApp.cs TaskbarButton.cs PingWatch.cs PingForm.cs CorbolLink.cs NetScan.cs NetScanForm.cs NetScanAiForm.cs NetDevices.cs ^
  tests\NetScanTests.cs
if errorlevel 1 (
  echo Compilazione dei test fallita.
  exit /b 1
)
tests\NetScanTests.exe %*
