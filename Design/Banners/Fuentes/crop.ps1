param([string]$dir)
Add-Type -AssemblyName System.Drawing
Get-ChildItem "$dir\raw-*.png" | % { $n=$_.BaseName.Substring(4); if($n -match '-(\d+)x(\d+)'){ $w=[int]$Matches[1];$h=[int]$Matches[2]; $i=New-Object Drawing.Bitmap $_.FullName
 $b=New-Object Drawing.Bitmap $w,$h,([Drawing.Imaging.PixelFormat]::Format24bppRgb);$g=[Drawing.Graphics]::FromImage($b);$g.DrawImage($i,(New-Object Drawing.Rectangle 0,0,$w,$h),0,0,$w,$h,'Pixel');$g.Dispose();$i.Dispose();$b.Save("$dir\out\$n.png");$b.Dispose()
 $c=New-Object Drawing.Bitmap "$dir\out\$n.png"; $wh=0; foreach($x in 0..9){ $q=$c.GetPixel([int]($x*($w-1)/9),$h-1); if($q.R -gt 250 -and $q.G -gt 250 -and $q.B -gt 250){$wh++} }; "{0}  {1}x{2}  {3} KB  blancos abajo {4}" -f $n,$c.Width,$c.Height,[int]((Get-Item "$dir\out\$n.png").Length/1KB),$wh; $c.Dispose() } }
