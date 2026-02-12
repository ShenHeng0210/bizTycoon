# Unity Integration Scaffold

This folder contains a Unity-side presentation scaffold for the BizTycoon simulation core.

## Included
- Runtime bootstrap/controller: `unity/Assets/BizTycoon/Scripts/Bootstrap/BizTycoonGameController.cs`
- Screen scripts for:
  - Home
  - Businesses
  - Property
  - Market
  - Finance
  - Goals
  - Settings
- Screen router: `unity/Assets/BizTycoon/Scripts/UI/ScreenRouter.cs`
- Inspector-editable catalog ScriptableObject:
  - `unity/Assets/BizTycoon/Scripts/Config/GameCatalogAsset.cs`
- Scene/prefab wiring map:
  - `unity/SCENE_SETUP.md`

## Setup in Unity 2022.3 LTS
1. Create/open a Unity project (URP recommended).
2. Bring `src/BizTycoon.Core` into Unity as a runtime assembly (package/local source copy).
3. Copy the `unity/Assets/BizTycoon` folder into your Unity project's `Assets` folder.
4. Create a `GameCatalogAsset` asset from menu: `BizTycoon -> Game Catalog`.
5. In the asset context menu, run `Load Default Catalog Values`.
6. Add `BizTycoonGameController` to a bootstrap GameObject and assign:
   - `catalogAsset`
   - list of screen controllers
7. Wire UI buttons to public methods on the screen scripts.
8. Configure portrait orientation in Player Settings.

## Notes
- The controller auto-simulates at 1 second ticks and autosaves every 30 seconds.
- On app resume, offline progression is replayed from UTC delta and capped by core rules.
- Save file path is `Application.persistentDataPath/savegame.json`.
