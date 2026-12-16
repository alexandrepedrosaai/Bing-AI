# WinUI 3 polar tile demo

Install Visual Studio 2022 with .NET desktop development and Windows application development, then run:

```powershell
dotnet restore ./apps/Galactic.Mola.WinUI/Galactic.Mola.WinUI.csproj
dotnet build ./apps/Galactic.Mola.WinUI/Galactic.Mola.WinUI.csproj -c Release -p:Platform=x64
```

Open the project in Visual Studio for packaged deployment. Enter the local path of a downloaded MOLA polar IMG, choose a hemisphere, and select **Load tile**. The demo samples the polar raster and renders a 512 by 512 BGRA elevation image.
