# Reduce el icono y monta el .ico: 16, 24 y 32 con la version pequena; el resto, con la completa
param([string]$dir)
Add-Type -AssemblyName System.Drawing
function Resize-Png($src,$n){$i=[Drawing.Image]::FromFile($src);$cur=New-Object Drawing.Bitmap $i;$i.Dispose()
 while($true){$w=[Math]::Max($n,[int]($cur.Width/2));$b=New-Object Drawing.Bitmap $w,$w;$g=[Drawing.Graphics]::FromImage($b);$g.InterpolationMode='HighQualityBicubic';$g.PixelOffsetMode='HighQuality';$g.CompositingMode='SourceCopy'
 $a=New-Object Drawing.Imaging.ImageAttributes;$a.SetWrapMode('TileFlipXY');$g.DrawImage($cur,(New-Object Drawing.Rectangle 0,0,$w,$w),0,0,$cur.Width,$cur.Height,'Pixel',$a);$g.Dispose();$cur.Dispose();$cur=$b;if($w -eq $n){break}}
 $m=New-Object IO.MemoryStream;$cur.Save($m,[Drawing.Imaging.ImageFormat]::Png);$cur.Dispose();,$m.ToArray()}
$sizes=16,24,32,48,64,128,256;$data=@()
foreach($n in $sizes){$s=if($n -le 32){'small'}else{'full'};$b=Resize-Png "$dir\$s.png" $n;[IO.File]::WriteAllBytes("$dir\s$n.png",$b);$data+=,$b}
$o=New-Object IO.MemoryStream;$w=New-Object IO.BinaryWriter $o;$w.Write([uint16]0);$w.Write([uint16]1);$w.Write([uint16]$sizes.Count);$off=6+16*$sizes.Count
for($k=0;$k -lt $sizes.Count;$k++){$d=[byte]($sizes[$k]%256);$w.Write($d);$w.Write($d);$w.Write([uint16]0);$w.Write([uint16]1);$w.Write([uint16]32);$w.Write([uint32]$data[$k].Length);$w.Write([uint32]$off);$off+=$data[$k].Length}
foreach($b in $data){$w.Write($b)};[IO.File]::WriteAllBytes("$dir\icono.ico",$o.ToArray())
foreach($n in 16,32,48,256){$i=New-Object Drawing.Icon "$dir\icono.ico",$n,$n;"ico $n -> $($i.Width)"}
$c=(New-Object Drawing.Bitmap "$dir\full.png").GetPixel(3,3).A;"esquina alfa $c"
