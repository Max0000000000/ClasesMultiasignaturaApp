$src = "C:\Users\maxcu\.gemini\antigravity\scratch\ClasesMultiasignaturaApp"
$temp = "C:\Users\maxcu\.gemini\antigravity\scratch\ClasesMultiasignaturaApp-temp"
$zipPath = "C:\Users\maxcu\.gemini\antigravity\scratch\ClasesMultiasignaturaApp-proyecto.zip"

if (Test-Path $temp) {
    Remove-Item -Recurse -Force $temp
}
New-Item -ItemType Directory -Path $temp | Out-Null

# Copiar archivos excluyendo carpetas de compilación bin/obj y de control .vs o .git
Get-ChildItem -Path $src -Exclude "bin", "obj", ".vs", ".git" | ForEach-Object {
    Copy-Item -Path $_.FullName -Destination $temp -Recurse -Force
}

if (Test-Path $zipPath) {
    Remove-Item -Force $zipPath
}

# Comprimir la carpeta temporal
Compress-Archive -Path "$temp\*" -DestinationPath $zipPath -Force

# Limpiar carpeta temporal
Remove-Item -Recurse -Force $temp

# Copiar al Escritorio (estándar o OneDrive)
$desktops = @(
    "C:\Users\maxcu\Desktop",
    "C:\Users\maxcu\OneDrive\Desktop"
)

$copied = $false
foreach ($desktop in $desktops) {
    if (Test-Path $desktop) {
        Copy-Item -Path $zipPath -Destination "$desktop\ClasesMultiasignaturaApp-proyecto.zip" -Force
        Write-Host "Copiado exitosamente al Escritorio en: $desktop"
        $copied = $true
    }
}

if (-not $copied) {
    Write-Host "No se encontró el Escritorio, guardado en scratch: $zipPath"
}
