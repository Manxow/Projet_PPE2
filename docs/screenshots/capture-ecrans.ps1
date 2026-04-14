Add-Type -AssemblyName System.Drawing
Add-Type -AssemblyName System.Windows.Forms

Add-Type @"
using System;
using System.Runtime.InteropServices;

public static class NativeMethods
{
    [DllImport("user32.dll")]
    public static extern IntPtr GetForegroundWindow();

    [DllImport("user32.dll")]
    public static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);

    [StructLayout(LayoutKind.Sequential)]
    public struct RECT
    {
        public int Left;
        public int Top;
        public int Right;
        public int Bottom;
    }
}
"@

$outputDir = Join-Path $PSScriptRoot "captured"
if (-not (Test-Path $outputDir)) {
    New-Item -ItemType Directory -Path $outputDir | Out-Null
}

Write-Host "==============================================="
Write-Host " Capture d'écrans - M2L Intégration"
Write-Host " Les images seront enregistrées dans :"
Write-Host " $outputDir"
Write-Host "==============================================="
Write-Host ""
Write-Host "Étapes :"
Write-Host "1) Ouvrir l'écran de l'application à capturer"
Write-Host "2) Mettre la fenêtre au premier plan"
Write-Host "3) Entrer un nom de fichier puis Entrée"
Write-Host "4) Répéter pour chaque écran"
Write-Host ""
Write-Host "Noms conseillés :"
Write-Host "- 01_login"
Write-Host "- 02_dashboard"
Write-Host "- 03_ligues"
Write-Host "- 04_bureaux"
Write-Host "- 05_equipements"
Write-Host "- 06_integration"
Write-Host "- 07_utilisateurs"
Write-Host ""

while ($true) {
    $name = Read-Host "Nom du fichier (sans extension) ou q pour quitter"
    if ([string]::IsNullOrWhiteSpace($name)) { continue }
    if ($name -eq "q") { break }

    Start-Sleep -Milliseconds 500

    $hWnd = [NativeMethods]::GetForegroundWindow()
    if ($hWnd -eq [IntPtr]::Zero) {
        Write-Host "Fenêtre active introuvable." -ForegroundColor Yellow
        continue
    }

    $rect = New-Object NativeMethods+RECT
    $ok = [NativeMethods]::GetWindowRect($hWnd, [ref]$rect)
    if (-not $ok) {
        Write-Host "Impossible de lire la taille de la fenêtre." -ForegroundColor Yellow
        continue
    }

    $width = $rect.Right - $rect.Left
    $height = $rect.Bottom - $rect.Top

    if ($width -le 0 -or $height -le 0) {
        Write-Host "Taille de fenêtre invalide." -ForegroundColor Yellow
        continue
    }

    $bitmap = New-Object System.Drawing.Bitmap($width, $height)
    $graphics = [System.Drawing.Graphics]::FromImage($bitmap)
    $graphics.CopyFromScreen($rect.Left, $rect.Top, 0, 0, $bitmap.Size)

    $safeName = $name.Trim()
    $filePath = Join-Path $outputDir ($safeName + ".png")
    $bitmap.Save($filePath, [System.Drawing.Imaging.ImageFormat]::Png)

    $graphics.Dispose()
    $bitmap.Dispose()

    Write-Host "Capture enregistrée : $filePath" -ForegroundColor Green
}

Write-Host "Terminé."