# Expansion Store Control

Change expansion store prices and turn offers on or off from an online control page. Server-side only, with no client install needed.

The editor uses the same categories as the in-game store. Search for an offer, change its TarCoin price, or disable it. Original prices are kept until you change them.

## Install

Download the ZIP from [Releases](https://github.com/VoxPhantom98/Expansion-Store-Control/releases/latest) and extract `SPT_Runtime` into your SPT folder. For Fika, only the server host installs it.

If upgrading from Vox Shop Control, remove the old mod folder first. Copy its `config.json` into `SPT_Runtime/user/mods/Expansion-Store-Control` if you want to keep your settings.

## Online control page

Open SIC and select **Mods > Expansion Store Control**, or visit `/expansion-store-control` on your server's SIC address. Sign in as an administrator to edit settings.

Save your changes, restart the server, and relaunch the game to apply them. Leaving a price blank uses the original price. Zero makes the offer free.

## Other mods

- [Expansion Store ++](https://sp-mod.com/mod/3687/expansion-store): optional support for its extra offers. Enable the integration in the control page if you use it. Not required.
- [Bosses Have TarCoins](https://sp-mod.com/mod/3666/bosses-have-tarcoins): works well alongside this mod if you want bosses to provide TarCoins to spend in the store. Not required.

For SPT 5.0.x. Does not edit SPT's original database files.

## Build

Requires the .NET 10 SDK and an SPT 5.0.x server installation.

```powershell
dotnet build src/ExpansionStoreControl.csproj -c Release -p:ServerDir="YOUR_GAME_FOLDER/SPT_Runtime"
```

The DLL is written to `src/bin/Release/net10.0/ExpansionStoreControl.dll`.

