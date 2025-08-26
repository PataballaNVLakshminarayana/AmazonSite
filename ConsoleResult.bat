@Echo Off

set Test result in Console

Call "C:\Program Files (x86)\Microsoft Visual Studio\2019\Professional\Common7\Tools\VsDevCmd.bat"

VSTest.Console.Exe F:\Practice_Final\SeleniumWithC#_GitHub\TestPro2_AmazonSite\TestPro2_AmazonSite\bin\Debug\netcoreapp3.1\TestPro2_AmazonSite.dll

Pause