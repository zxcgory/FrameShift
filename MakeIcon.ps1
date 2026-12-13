Add-Type -AssemblyName PresentationCore,WindowsBase
$shape=[Windows.Media.Geometry]::Parse('M0,23 L9,1 29,1 26,7 14,7 12,12 22,12 19,18 10,18 8,23 Z')
$brush=[Windows.Media.BrushConverter]::new().ConvertFromString('#9875FF')
$sizes=16,20,24,32,40,48,64,96,128,256
$buf=[IO.MemoryStream]::new()
$bw=[IO.BinaryWriter]::new($buf)
$bw.Write([int]65536)
$bw.Write([uint16]$sizes.Count)
$offset=6+16*$sizes.Count
foreach($n in $sizes){
 $v=[Windows.Media.DrawingVisual]::new()
 $c=$v.RenderOpen()
 $scale=$n/32
 $c.PushTransform([Windows.Media.ScaleTransform]::new($scale,$scale))
 $c.PushTransform([Windows.Media.TranslateTransform]::new(1.5,4))
 $c.DrawGeometry($brush,$null,$shape)
 $c.Pop();$c.Pop();$c.Close()
 $b=[Windows.Media.Imaging.RenderTargetBitmap]::new($n,$n,96,96,[Windows.Media.PixelFormats]::Pbgra32)
 $b.Render($v)
 $enc=[Windows.Media.Imaging.PngBitmapEncoder]::new()
 $enc.Frames.Add([Windows.Media.Imaging.BitmapFrame]::Create($b))
 $pos=$buf.Position
 $buf.Position=$offset
 $enc.Save($buf)
 $len=$buf.Length-$offset
 $buf.Position=$pos
 $bw.Write([int](257*($n%256)))
 $bw.Write([int]2097153)
 $bw.Write([int]$len)
 $bw.Write([int]$offset)
 $offset+=$len
}
[IO.File]::WriteAllBytes((Join-Path $PSScriptRoot 'FrameShift.ico'),$buf.ToArray())
$bw.Dispose()
