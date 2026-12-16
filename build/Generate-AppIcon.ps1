$ErrorActionPreference = "Stop"
Add-Type -AssemblyName System.Drawing

$assetDir = Join-Path $PSScriptRoot "..\src\NixON.App\Assets"
New-Item -ItemType Directory -Force -Path $assetDir | Out-Null
$iconPath = Join-Path $assetDir "nixon.ico"

$bitmap = New-Object System.Drawing.Bitmap(256, 256)
$graphics = [System.Drawing.Graphics]::FromImage($bitmap)
$graphics.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::AntiAlias
$graphics.Clear([System.Drawing.Color]::FromArgb(10, 10, 16))

# Deep-violet halo and rounded identity frame.
$halo = New-Object System.Drawing.SolidBrush([System.Drawing.Color]::FromArgb(38, 139, 85, 255))
$graphics.FillEllipse($halo, 28, 22, 200, 200)
$framePath = New-Object System.Drawing.Drawing2D.GraphicsPath
$framePath.AddArc(14, 14, 48, 48, 180, 90)
$framePath.AddArc(194, 14, 48, 48, 270, 90)
$framePath.AddArc(194, 194, 48, 48, 0, 90)
$framePath.AddArc(14, 194, 48, 48, 90, 90)
$framePath.CloseFigure()
$framePen = New-Object System.Drawing.Pen([System.Drawing.Color]::FromArgb(255, 86, 67, 125), 4)
$graphics.DrawPath($framePen, $framePath)

# Angular N monogram.
$purple = New-Object System.Drawing.SolidBrush([System.Drawing.Color]::FromArgb(255, 174, 124, 255))
$points = [System.Drawing.Point[]]@(
  (New-Object System.Drawing.Point(62,190)),
  (New-Object System.Drawing.Point(62,66)),
  (New-Object System.Drawing.Point(91,66)),
  (New-Object System.Drawing.Point(165,151)),
  (New-Object System.Drawing.Point(165,66)),
  (New-Object System.Drawing.Point(194,66)),
  (New-Object System.Drawing.Point(194,190)),
  (New-Object System.Drawing.Point(165,190)),
  (New-Object System.Drawing.Point(91,106)),
  (New-Object System.Drawing.Point(91,190))
)
$graphics.FillPolygon($purple, $points)
$cut = New-Object System.Drawing.SolidBrush([System.Drawing.Color]::FromArgb(10, 10, 16))
$graphics.FillPolygon($cut, [System.Drawing.Point[]]@(
  (New-Object System.Drawing.Point(122,111)),
  (New-Object System.Drawing.Point(151,145)),
  (New-Object System.Drawing.Point(151,111))
))
$spark = New-Object System.Drawing.SolidBrush([System.Drawing.Color]::FromArgb(255, 246, 241, 255))
$graphics.FillPolygon($spark, [System.Drawing.Point[]]@(
  (New-Object System.Drawing.Point(205,43)),
  (New-Object System.Drawing.Point(218,25)),
  (New-Object System.Drawing.Point(216,43)),
  (New-Object System.Drawing.Point(231,43)),
  (New-Object System.Drawing.Point(208,66)),
  (New-Object System.Drawing.Point(212,49))
))

# Windows Vista+ ICO supports embedded PNG payloads; this keeps the 256px icon crisp.
$pngStream = New-Object System.IO.MemoryStream
$bitmap.Save($pngStream, [System.Drawing.Imaging.ImageFormat]::Png)
$pngBytes = $pngStream.ToArray()
$icoStream = [System.IO.File]::Create($iconPath)
$writer = New-Object System.IO.BinaryWriter($icoStream)
$writer.Write([byte]0); $writer.Write([byte]0)
$writer.Write([byte]1); $writer.Write([byte]0)
$writer.Write([byte]1); $writer.Write([byte]0)
# ICONDIR entry: width, height, color count, reserved, planes, and bit depth.
$writer.Write([byte]0); $writer.Write([byte]0)
$writer.Write([byte]0); $writer.Write([byte]0)
$writer.Write([byte]1); $writer.Write([byte]0)
$writer.Write([byte]32); $writer.Write([byte]0)
$writer.Write([int]$pngBytes.Length)
$writer.Write([int]22)
$writer.Write($pngBytes)
$writer.Dispose(); $icoStream.Dispose(); $pngStream.Dispose()
$graphics.Dispose(); $bitmap.Dispose()
Write-Host "Generated $iconPath"
