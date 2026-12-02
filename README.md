# Rouge Tanks Game

A Unity 2D roguelike tank game.

## Requirements

- [Git](https://git-scm.com/downloads)
- [Unity Hub](https://unity.com/download)
- Unity Editor **6000.4.0f1**
- An IDE such as Visual Studio or JetBrains Rider (optional)

## Setup

1. Clone the repository:

   ```bash
   git clone https://github.com/JanisKimenis/KvalifikacijasDarbs-JK.git
   cd KvalifikacijasDarbs-JK
   ```

2. Open Unity Hub and install Unity Editor **6000.4.0f1** under **Installs**.

3. In Unity Hub, select **Add project from disk** and choose the cloned repository folder.

4. Open the project with Unity **6000.4.0f1** and wait for the initial asset import and package restore to finish.

5. If Unity asks to enable the new Input System, choose **Yes** and let the editor restart. This project uses the Unity Input System.

6. Open `Assets/Game/Scenes/MainMenu.unity` from the Project window.

7. Press **Play** to run the game in the editor.

## Building the Game

1. Open **File > Build Profiles** (or **Build Settings**).
2. Add the required scenes, starting with `Assets/Game/Scenes/MainMenu.unity`.
3. Select your target platform and click **Build**.

## Troubleshooting

- **Unity version mismatch:** Install exactly Unity **6000.4.0f1**; using another version may trigger an upgrade prompt.
- **Missing packages:** Open **Window > Package Manager** and allow Unity to resolve packages from `Packages/manifest.json`.
- **Input errors:** Confirm the project uses the new Input System via **Edit > Project Settings > Player > Active Input Handling**.
- **Scene missing from build:** Add it manually under **File > Build Profiles**.
