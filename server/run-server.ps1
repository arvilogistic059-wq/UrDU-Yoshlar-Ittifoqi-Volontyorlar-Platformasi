param(
    [int]$ClientPort = $(if ($env:CLIENT_PORT) { $env:CLIENT_PORT } else { 8080 }),
    [int]$AdminPort = $(if ($env:ADMIN_PORT) { $env:ADMIN_PORT } else { 8081 })
)

$ErrorActionPreference = "Stop"
$serverDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$rootDir = Split-Path -Parent $serverDir

Add-Type -AssemblyName System.Runtime.WindowsRuntime
$asTaskGeneric = ([System.WindowsRuntimeSystemExtensions].GetMethods() | Where-Object {
    $_.Name -eq 'AsTask' -and $_.GetParameters().Count -eq 1 -and $_.GetParameters()[0].ParameterType.Name -eq 'IAsyncOperation`1'
})[0]

function Await-WinRT($WinRtTask, $ResultType) {
    $netTask = $asTaskGeneric.MakeGenericMethod($ResultType).Invoke($null, @($WinRtTask))
    $netTask.Wait(-1) | Out-Null
    return $netTask.Result
}

$null = [Windows.Storage.Streams.InMemoryRandomAccessStream, Windows.Storage.Streams, ContentType=WindowsRuntime]
$null = [Windows.Storage.Streams.DataWriter, Windows.Storage.Streams, ContentType=WindowsRuntime]
$null = [Windows.Graphics.Imaging.BitmapDecoder, Windows.Graphics.Imaging, ContentType=WindowsRuntime]
$null = [Windows.Graphics.Imaging.BitmapTransform, Windows.Graphics.Imaging, ContentType=WindowsRuntime]
$null = [Windows.Graphics.Imaging.SoftwareBitmap, Windows.Graphics.Imaging, ContentType=WindowsRuntime]
$null = [Windows.Graphics.Imaging.BitmapPixelFormat, Windows.Graphics.Imaging, ContentType=WindowsRuntime]
$null = [Windows.Graphics.Imaging.BitmapAlphaMode, Windows.Graphics.Imaging, ContentType=WindowsRuntime]
$null = [Windows.Graphics.Imaging.ExifOrientationMode, Windows.Graphics.Imaging, ContentType=WindowsRuntime]
$null = [Windows.Graphics.Imaging.ColorManagementMode, Windows.Graphics.Imaging, ContentType=WindowsRuntime]
$null = [Windows.Media.FaceAnalysis.FaceDetector, Windows.Media.FaceAnalysis, ContentType=WindowsRuntime]
$null = [Windows.Media.FaceAnalysis.DetectedFace, Windows.Media.FaceAnalysis, ContentType=WindowsRuntime]

$script:FaceDetector = Await-WinRT ([Windows.Media.FaceAnalysis.FaceDetector]::CreateAsync()) ([Windows.Media.FaceAnalysis.FaceDetector])

function Count-Faces([byte[]]$bytes) {
    $ras = New-Object Windows.Storage.Streams.InMemoryRandomAccessStream
    try {
        $writer = New-Object Windows.Storage.Streams.DataWriter($ras.GetOutputStreamAt(0))
        $writer.WriteBytes($bytes)
        $null = Await-WinRT ($writer.StoreAsync()) ([uint32])
        $ras.Seek(0)
        $decoder = Await-WinRT ([Windows.Graphics.Imaging.BitmapDecoder]::CreateAsync($ras)) ([Windows.Graphics.Imaging.BitmapDecoder])
        $w = [double]$decoder.OrientedPixelWidth
        $h = [double]$decoder.OrientedPixelHeight
        $transform = New-Object Windows.Graphics.Imaging.BitmapTransform
        if ($w -gt 1024 -or $h -gt 1024) {
            $scale = [Math]::Min(1024.0 / $w, 1024.0 / $h)
            $transform.ScaledWidth = [uint32][Math]::Max(1, [Math]::Round($decoder.PixelWidth * $scale))
            $transform.ScaledHeight = [uint32][Math]::Max(1, [Math]::Round($decoder.PixelHeight * $scale))
        }
        $bmp = Await-WinRT ($decoder.GetSoftwareBitmapAsync(
            [Windows.Graphics.Imaging.BitmapPixelFormat]::Bgra8,
            [Windows.Graphics.Imaging.BitmapAlphaMode]::Premultiplied,
            $transform,
            [Windows.Graphics.Imaging.ExifOrientationMode]::RespectExifOrientation,
            [Windows.Graphics.Imaging.ColorManagementMode]::DoNotColorManage
        )) ([Windows.Graphics.Imaging.SoftwareBitmap])
        $gray = [Windows.Graphics.Imaging.SoftwareBitmap]::Convert($bmp, [Windows.Graphics.Imaging.BitmapPixelFormat]::Gray8)
        try {
            $faces = Await-WinRT ($script:FaceDetector.DetectFacesAsync($gray)) ([System.Collections.Generic.IList[Windows.Media.FaceAnalysis.DetectedFace]])
            return $faces.Count
        } finally {
            $gray.Dispose()
            $bmp.Dispose()
        }
    } finally {
        $ras.Dispose()
    }
}

$qrAssembly = Join-Path $env:USERPROFILE ".nuget\packages\qrcoder\1.6.0\lib\net40\QRCoder.dll"
if (-not (Test-Path $qrAssembly)) { throw "QRCoder 1.6.0 topilmadi. Avval dotnet restore server/UrduYoshlarServer.csproj buyrug'ini bajaring." }
Add-Type -Path $qrAssembly
Add-Type -Path @(
    (Join-Path $serverDir "VerificationQr.cs"),
    (Join-Path $serverDir "ModelsAndDb.cs"),
    (Join-Path $serverDir "SeedData.cs"),
    (Join-Path $serverDir "CertificateRenderer.cs"),
    (Join-Path $serverDir "Program.cs")
) -ReferencedAssemblies "System.Web.Extensions.dll", "System.Drawing.dll", $qrAssembly

[UrduYoshlarServer.Program]::UseFaceQueue = $true
[UrduYoshlarServer.Program]::Start($rootDir, $ClientPort, $AdminPort, $false)

foreach ($job in [UrduYoshlarServer.Program]::FaceQueue.GetConsumingEnumerable()) {
    try {
        $job.Count = Count-Faces $job.Bytes
    } catch {
        $job.Count = -1
        $job.Error = "Rasm formatini o'qib bo'lmadi. Iltimos, JPG yoki PNG inson rasmini yuklang."
    } finally {
        $job.Done.Set()
    }
}
