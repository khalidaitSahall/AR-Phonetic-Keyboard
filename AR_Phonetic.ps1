Add-Type -Path "$PSScriptRoot\Remap.cs" -ReferencedAssemblies System.Windows.Forms
Write-Host "Khdam: Win+Space AR = phonetic, FRA = 3adi, ESC = wa99ef"
[Remap]::Run()
Write-Host "Wa9ef b ESC"