# Control Panel

A small Windows Forms app written in C# (.NET) with a dark theme, two working toggle switches, a side scroll bar and a few little animations.

I built it to practise the basics of C#: events, custom controls and timers. I kept it simple on purpose.

## What it does

- **Dashboard navigation:** switch between Overview, Settings and Activity views.
- **System overview:** live-style CPU, memory, disk and uptime summary cards.
- **Quick controls:** manage Focus Mode and Smooth Animations from the dashboard.
- **Settings:** notification and compact-interface switches with saved preferences.
- **Activity log:** timestamped record of control-panel actions.

- **Focus Mode switch:** lights up the reading panel with a bright border and dims the title, so your eyes go to the text.
- **Smooth Animations switch:** turns every animation on or off. With it off, everything happens instantly.
- **Side scroll bar:** drag it, click the track, use the arrow keys, or use the mouse wheel to scroll the text in the reading panel.
- **Small animations:** the switch knob slides, the text glides to its new position when you scroll, and the window fades in when the app opens.

## How to run

You need Windows 10 or 11 and the [.NET SDK](https://dotnet.microsoft.com/download) (version 8 or newer).

**With Visual Studio:** open `DarkControlPanel.csproj` and press `F5`.

**From the command line:**

```
cd DarkControlPanel
dotnet run
```

## Project structure

```
DarkControlPanel/
  Program.cs                 starts the app
  MainForm.cs                the main window and all the logic
  Theme.cs                   all the dark theme colours in one place
  Controls/
    ToggleSwitch.cs          my own on/off switch, drawn with GDI+
    DarkScrollBar.cs         my own side scroll bar, drawn with GDI+
```

## What I learned

- How events and event handlers connect the UI to the code.
- How to build my own controls by overriding `OnPaint` and the mouse and keyboard methods.
- How timers and easing make an animation feel smooth.
- Why keeping colours in one `Theme` class makes changes easy.

## Ideas for next

- Save the switch settings to a file so they are remembered.
- Add a light theme option.
