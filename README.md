<p align="center">
  <img src="docs/logo.png" width="128" alt="Not The Matrix logo, a green fork">
</p>

<h1 align="center">Not The Matrix</h1>

<p align="center">
  A simple Matrix-style screensaver for Windows, written in C#.<br>
  <em>There is no spoon. There is, however, a fork.</em>
</p>

<p align="center">
  <img src="docs/rain.png" width="400" alt="Mirrored green katakana raining down a black screen">
  &nbsp;
  <img src="docs/rain-rainbow.png" width="400" alt="The same rain in rainbow colors with letters and digits">
</p>

I really just did this for fun. All the others are overly complicated and too "busy". I just wanted something minimal. Out of the box it's green characters falling down a black screen and nothing else. Everything below is optional.

## Features

**Looks**
- **Themes:** Green, Amber, Red, Blue Screen, and Rainbow (every column run picks its own color).
- **Character sets:** letters and digits, half-width katakana, binary, hex, or your own custom string.
- **Mirror characters:** flips every character horizontally, like the rain in the movie. Best with katakana.
- **Fading trails:** characters fade out behind the head of each column instead of the whole column clearing at once.
- **Random glitches:** characters already on screen occasionally flip to something else.
- **Font picker:** any monospace font installed on your system, with size and bold.

**Behavior**
- **Speed** and **density** sliders, from calm to frantic and sparse to packed.
- **Max start delay:** how long columns can wait before they start falling. Turn it down if you want a full screen fast.
- **Exit when the mouse moves:** off by default, so a cat bumping the desk doesn't end the show. A click or a key always exits.
- **Primary monitor only:** blacks out the other screens and keeps the rain on your main one.

**Windows integration**
- Works across multiple monitors of any size or arrangement, including stacked and left-of-primary.
- Runs in the little preview box in Windows' screen saver settings.
- The **Settings** button in that dialog opens the config window, which follows your light/dark theme.

<p align="center">
  <img src="docs/settings.png" width="380" alt="The settings window in dark mode">
</p>

## Install

1. Download the latest `NotTheMatrix-x.y.z-win-x64.zip` from [Releases](../../releases).
2. Unzip it, right-click **NotTheMatrix.scr** and choose **Install**. Or copy it to `C:\Windows\System32` to keep it there for good.
3. Pick **NotTheMatrix** in Windows' screen saver settings and click **Settings** to make it yours.

It's a single self-contained file, so you don't need .NET installed. The `.scr` isn't code-signed, so Windows SmartScreen may warn you the first time.

Settings are saved to `%AppData%\NotTheMatrix\settings.json`.

## Build from source

Requires the [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0) on Windows.

```
dotnet build
```

`publish.cmd` builds the single-file screensaver and installs it as `C:\Windows\System32\NotTheMatrix.scr`. It asks for admin rights for the copy only.

To try it without installing, run the exe with one of the standard screensaver switches:

| Switch | What it does |
|---|---|
| `/s` | Run fullscreen |
| `/p` | Run in a 500×500 test window (with a window handle, Windows uses it for the preview box) |
| `/c` | Open the settings, same as running with no switch |

VS Code launch configs for all three are in `.vscode/launch.json`.

## Releases

Pushing a version tag builds the screensaver and publishes a GitHub release with the zip attached:

```
git tag v1.2.3
git push origin v1.2.3
```

Tags with a suffix, like `v1.2.3-test`, are published as pre-releases.

## License

Public domain, see [LICENSE](LICENSE). Do whatever you like with it.
