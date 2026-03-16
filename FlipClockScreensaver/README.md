# Flip Clock Screensaver for Windows 11

A simple, visually appealing flip clock screensaver for Windows 11 built with WPF and .NET.

## Prerequisites
- Windows 11
- .NET Desktop Runtime (if you use the compiled application)

## How to Build

If you wish to build the application yourself, you will need the .NET SDK installed.

1. Open your terminal/command prompt.
2. Navigate to the `FlipClockScreensaver` directory.
3. Run the following command to build the project:

```bash
dotnet build -c Release
```

4. You can find the executable inside `bin/Release/net10.0-windows/`. Note that depending on your target framework, it might be `.NET 6/7/8` instead of `net10.0-windows`.

## How to Install

Windows expects screensaver files to have an `.scr` extension.

1. Locate the built executable (`FlipClockScreensaver.exe`) in the output folder.
2. Rename the file to `FlipClockScreensaver.scr`.
3. Right-click the `.scr` file and select **Install**. This will automatically copy it to your Windows System folder and open the Screen Saver Settings dialog.
4. Alternatively, you can move the `.scr` file to `C:\Windows\System32\` and then open "Screen saver settings" from the Windows start menu to select and configure it.

## Features
- Fully black background
- Simple Flip Clock text display for Hours, Minutes, Seconds.
- Exits correctly on mouse move, mouse click, or key press.
- Parses standard `/s`, `/c`, `/p` windows screensaver arguments.