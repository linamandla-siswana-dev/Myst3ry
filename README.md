# Myst3ry

A code-breaking game for mobile, built in C# with .NET MAUI. The app picks a secret three-digit code with no repeated digits, and you work it out from the hits and matches it gives you after each guess.

Group 23's project for the Mobile Applications Development module at the University of Fort Hare, 2026. Awarded 87%.

<p>
  <img src="docs/screenshots/play-light.png" width="19%" alt="Play screen in light mode" />
  <img src="docs/screenshots/play-dark.png" width="19%" alt="Play screen in dark mode" />
  <img src="docs/screenshots/easy-mode.png" width="19%" alt="Easy mode colouring each guessed digit" />
  <img src="docs/screenshots/code-cracked.png" width="19%" alt="Result card after winning" />
  <img src="docs/screenshots/stats.png" width="19%" alt="Statistics screen" />
</p>

[Video demo](demo/Myst3ry_VideoDemo.mp4) (about 7 minutes) · [User guide and design notes](docs/Myst3ry_User_Guide_and_Design.pdf)

## How to play

- **Hit**: a correct digit in the correct place.
- **Match**: a correct digit in the wrong place.
- Three hits cracks the code.

If the code is 586 and you guess 856, you get 1 hit (the 6) and 2 matches (the 8 and the 5).

| Level | Clues | Clock |
| --- | --- | --- |
| Easy | Hit and match counts, and each digit is coloured | Counts up |
| Normal | Hit and match counts | Counts up |
| Hard | Hit and match counts | Counts down from 60 seconds |

## Features

- Custom keypad that disables used digits and a leading zero
- Repeated guesses are rejected without being counted
- Saved statistics: win rate, best and average guesses, fastest win and recent games
- Light and dark themes that follow the phone's setting
- Haptic feedback, and screen-reader support for TalkBack and VoiceOver
- Confirmation before anything that would lose a game or saved history

## How it is built

The app follows MVVM, with services and pages supplied through dependency injection.

| Folder | Contents |
| --- | --- |
| `Models/` | Game rules, guess results and score entries |
| `ViewModels/` | Screen state, commands and the game timer |
| `Views/` | Play, Stats and How to Play pages |
| `Services/` | Score storage (Preferences and JSON) and haptics |
| `Converters/` | XAML value converter |
| `Resources/Styles/` | Colours and shared styles |

Good places to start reading are [`GameModel.cs`](Models/GameModel.cs) for the scoring rules and [`GameViewModel.cs`](ViewModels/GameViewModel.cs) for the game flow.

## Running the app

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download) and the .NET MAUI workload.

**Visual Studio (Windows):** install the *.NET Multi-platform App UI development* workload, open `Myst3ry.csproj`, choose an Android emulator or *Windows Machine*, and press F5.

**Command line, with an Android emulator or phone connected:**

```
dotnet workload install maui-android
dotnet build -t:Run -f net10.0-android
```

The *Build Android app* workflow under Actions also builds an installable APK on each push.

## About this version

The C# and XAML source comes from the group's project documentation. The project file, `Platforms/` folder and fonts come from the standard .NET 10 MAUI template, and the icons and splash screen were redrawn to match the original app.

## Team

Kamogelo Hlabisa, Linamandla Siswana, Mulanga Mukhumeni, Phumudzo Nemudivhisho, Sikelela Kese and Somila Dyam.
