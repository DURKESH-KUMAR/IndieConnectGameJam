# IndieConnect Game Jam

> An endless driving game made for the IndieConnect Game Jam: steer, dodge rockets and stay ahead of the police.

The car drives forward along a road that is generated as you go. Avoid obstacles and rockets for as long as possible.

## Features

- Endless road built from pooled platform pieces
- Police cars that follow behind and rockets that explode
- Drift particles, engine audio and camera shake
- Intro video, garage menu, loading screen and game-over screen
- Saved music and effects volume

## Controls

| Action | Input |
| --- | --- |
| Steer | A / D |
| Settings / back | Esc |

## Files

- `Assets/Scripts/Car/` - car controllers, camera and audio
- `Assets/Scripts/PlatformSpawner.cs` - endless road generation
- `Assets/Scripts/PoliceCars.cs`, `Assets/Scripts/Rocket.cs` - threats
- `Assets/Scripts/IntroManager.cs`, `Assets/Scripts/LoadingScreen.cs`, `Assets/Scripts/SceneLoader.cs`, `Assets/Scripts/GameOver.cs` - scene flow
- `Assets/Scripts/UI/UiManager.cs` - menu and settings
- `Assets/Scenes/` - Intro, Garage, Loading, Game, DualPlay and GameOver
- `Sprites/`, `Test-Unity-Assets/` - extra art and test assets

## Getting started

```bash
git clone https://github.com/DURKESH-KUMAR/IndieConnectGameJam.git
cd IndieConnectGameJam
```

1. Install Unity **6000.4.7f1** through Unity Hub.
2. In Unity Hub choose **Add project from disk** and select the project folder.
3. Open `Assets/Scenes/Intro.unity` and press **Play**.

## License

Shared for educational and portfolio purposes. Unless otherwise specified, all content remains the property of the repository owner.

## Author

**Durkesh Kumar S** - [GitHub](https://github.com/DURKESH-KUMAR) | [LinkedIn](https://www.linkedin.com/in/durkeshkumar)
