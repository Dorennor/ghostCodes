# Building (unofficial V81 fix fork)

Private fork of [darmuh/ghostcodes](https://github.com/darmuh/ghostcodes) (Thunderstore: darmuh-ghostCodes 2.5.2).

2.5.5: `TerminalAdditions.ProtectVanillaConfirmKeywords` - OpenLib 0.4.3 `AddingThings.BaseCommandCreation` (command type 1)
puts the vanilla `confirm`/`deny` keywords into `OpenLib.Plugin.KeywordsAdded`, so `RemoveThings.DeleteAllKeywords` destroyed
them on lobby exit and left dead entries in `TerminalNodesList.allKeywords`. Any new command with a confirmation needs the same call.

2.5.4: `Plugin.Awake` no longer calls bare `Assembly.GetTypes()` (threw `ReflectionTypeLoadException` without ToilHead and aborted the
`RuntimeInitializeOnLoadMethod` loop); `GetLoadableTypes` skips types of missing soft dependencies.

V81 fixes (2.5.3):
- Netcode: rebuilt with NetcodePatcher 4.5.0 (`-uv 2022.3.62 -nv 1.12.0`). V81 Netcode only dispatches RPCs registered
  via `NetworkBehaviour.__registerRpc`; the 3.x-patched 2.5.2 build registered into the legacy
  `NetworkManager.__rpc_func_table`, so every `NetHandler` RPC silently did nothing.
- `Interactions/Items.cs`: `ActivateItemServerRpc` (removed in V81) -> `ActivateItemRpc` (haunted scrap).
- `Compatibility/TerminalStuff.cs`: darmuhsTerminalStuff 3.10.x moved `ShortcutBindings` to `TerminalStuff.SpecialStuff`;
  the access sits in a NoInlining method behind try/catch, so an outdated TerminalStuff only logs a warning.
- `Interactions/Items.cs` `PlayerAffectBatteries`: also the utility slot item (`ItemOnlySlot`, not part of `ItemSlots`).
- OpenLib 0.4.3 required (manifest dependency and `BepInDependency` minimum version; built and checked against it).

Pull upstream updates: `git fetch upstream && git merge upstream/master`

Build (minimal project, NetcodePatcher 4.x is used as an MSBuild SDK; the upstream `ghostCodes.csproj` has
hardcoded paths and a netcode-patch 3.x Exec):

    dotnet build _build/ghostCodes.Build.csproj -c Release
    # -> _build/bin/Release/netstandard2.1/ghostCodes.dll (netcode-patched; *_original.dll is the unpatched input)

References (paths in the csproj): game `Lethal Company_Data/Managed` (Assembly-CSharp publicized), BepInEx core and
LethalConfig 1.4.6 from Vortex staging (`E:\Vortex Mods\lethalcompany`); from Thunderstore packages unpacked to
`D:\Documents\External Projects\_mod-packages`: darmuh-OpenLib-0.4.3, darmuh-darmuhsTerminalStuff-3.10.4,
Zehs-ToilHead-1.9.1 (the last two are soft dependencies, only needed to compile).

Package (official layout, zip root): `ghostCodes.dll`, `manifest.json`, `README.md`, `CHANGELOG.md`, `LICENSE.md`,
`icon.png` (from `PackageStuff/`). Release zip goes to `release/` (ignored).
