# Rouge battle-bots Game

A Unity 2D top-down roguelite shooting duel game.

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

## Scene Setup

All scenes in `Assets/Game/Scenes` are required.

For playtesting, load only these two scenes:

1. Open `Assets/Game/Scenes/MainMenu.unity`.
2. Open `Assets/Game/Scenes/Wrapper.unity` additively so the game managers stay loaded.
3. In the Hierarchy, right-click the `MainMenu` scene and select **Set Active Scene**.
4. Press **Play** to run the game in the editor.

> The `Wrapper` scene must remain loaded; it contains the persistent `MainManager`.

## Building the Game

1. Open **File > Build Profiles** (or **Build Settings**).
2. Add all scenes from `Assets/Game/Scenes`; all are required.
3. Keep `MainMenu` as the first scene.
4. Select your target platform and click **Build**.

## Troubleshooting

- **Unity version mismatch:** Install exactly Unity **6000.4.0f1**; using another version may trigger an upgrade prompt.
- **Missing packages:** Open **Window > Package Manager** and allow Unity to resolve packages from `Packages/manifest.json`.
- **Input errors:** Confirm the project uses the new Input System via **Edit > Project Settings > Player > Active Input Handling**.
- **Scene missing from build:** Add every scene from `Assets/Game/Scenes` under **File > Build Profiles**.

## Code Coverage

The Unity Code Coverage package (`com.unity.testtools.codecoverage`) is included in the project. Starter EditMode tests are in `Assets/Tests/Editor/GameLogicTests.cs`; they cover `GameState` and `UISelectToGameVersusAI`.

Close the Unity Editor before generating coverage from the command line, then run:

```powershell
.\run-tests-coverage.ps1
```

This runs the EditMode tests in batch mode with coverage enabled and writes both the raw OpenCover reports and the combined SonarQube report to `CodeCoverage/Report/SonarQube.xml`. It fails if no lines are covered or no SonarQube report is generated. To run PlayMode tests instead, use `.\run-tests-coverage.ps1 -TestPlatform PlayMode`.

To generate coverage from the Unity Editor instead:

1. Open **Window > Analysis > Code Coverage**.
2. Enable **Code Coverage** and select `Assembly-CSharp` under **Included Assemblies**.
3. Check **Additional Reports** so `SonarQube.xml` is generated.
4. Open **Window > General > Test Runner** and run the tests.
5. Confirm the report under **Code Coverage > Results Location** is regenerated after the test run.

> Running only **Generate Report** without running tests regenerates a report from the previous test session; it does not add coverage. If the XML shows `visitedSequencePoints="0"`, coverage was not enabled while the tests ran.

`run-sonar.ps1` uploads the combined `CodeCoverage/Report/SonarQube.xml`, warns when it has 0 covered lines, and excludes `Assets/Tests/**` from coverage.

## SonarQube Analysis

Do not store the SonarCloud token in the repository. Set it only in your current PowerShell session:

```powershell
$env:SONAR_TOKEN="YOUR_TOKEN"
.\run-tests-coverage.ps1
.\run-sonar.ps1
```

Run the tests with coverage first so the scanner uploads real coverage; SonarCloud only shows coverage after an analysis that includes a non-empty report. If `SONAR_TOKEN` is not set, the script prompts for it securely. The project key and organization key are already configured in `run-sonar.ps1`.
