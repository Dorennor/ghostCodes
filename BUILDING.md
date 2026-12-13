# Building (unofficial V81 fix fork)

Private fork of [darmuh/ghostcodes](https://github.com/darmuh/ghostcodes) (Thunderstore: darmuh-ghostCodes 2.5.2).

V81 fixes (2.5.3):
- Netcode: rebuilt with NetcodePatcher 4.5.0 (`-uv 2022.3.62 -nv 1.12.0`). V81 Netcode only dispatches RPCs registered
  via `NetworkBehaviour.__registerRpc`; the 3.x-patched 2.5.2 build registered into the legacy
  `NetworkManager.__rpc_func_table`, so every `NetHandler` RPC silently did nothing.
- `Interactions/Items.cs`: `ActivateItemServerRpc` (removed in V81) -> `ActivateItemRpc` (haunted scrap).
- `Compatibility/TerminalStuff.cs`: darmuhsTerminalStuff 3.10.x moved `ShortcutBindings` to `TerminalStuff.SpecialStuff`.
- `Interactions/Items.cs` `PlayerAffectBatteries`: also the utility slot item (`ItemOnlySlot`, not part of `ItemSlots`).
- Manifest dependency `darmuh-OpenLib-0.4.3` (0.2.11 still loads, but 0.4.3 is the current V81-checked one).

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
