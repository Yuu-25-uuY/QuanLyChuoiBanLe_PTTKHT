Add-Type -AssemblyName System.IO.Compression.FileSystem
$zip = [System.IO.Compression.ZipFile]::OpenRead("e:\THPTTKHT\DoAn\UI_QLCuaHangBanLe\UI_QLCuaHangBanLe\docx\TieuLuanDoAn.docx")
$entry = $zip.GetEntry("word/document.xml")
$reader = New-Object System.IO.StreamReader($entry.Open())
$xmlString = $reader.ReadToEnd()
$reader.Close()
$zip.Dispose()
$xmlString = $xmlString -replace '<[^>]+>', ' '
$xmlString | Out-File "e:\THPTTKHT\DoAn\UI_QLCuaHangBanLe\UI_QLCuaHangBanLe\docx\TieuLuanDoAn_text.txt" -Encoding utf8
