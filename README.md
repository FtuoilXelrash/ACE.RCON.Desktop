# ACE RCON Desktop

Windows desktop RCON client for ACE (Asheron's Call Emulator) servers.

> **Work in progress.** Released as is. Some features are incomplete, and further development will happen as time allows.

## Features

- TCP and WebSocket connections
- Password only or account + password authentication
- Saved connection profiles
- Real-time console with search, filtering and export
- Command history, macros and quick command buttons
- Chat and broadcast messaging
- Mini RCON window
- Session logging and history viewer
- Color themes and sound notifications

## Requirements

- Windows 10/11 (64-bit)
- .NET Framework 4.8
- An ACE server with RCON support enabled

## Building

1. Open `ACE.RCON.Desktop.sln` in Visual Studio 2022 (with the **.NET desktop development** workload).
2. Restore NuGet packages.
3. Build the solution (`Debug` or `Release`, x64).

The executable is written to `bin\Debug` or `bin\Release`.

## Usage

1. Run `ACE.RCON.Desktop.exe`.
2. Enter the server address, port and RCON password. The default ports are `9005` for WebSocket and `9004` for TCP.
3. Enter an account name only if your server uses account authentication. The account needs an access level of 4 or higher.
4. Select **WebSocket** or **TCP** and click **Connect**.

Saved profiles, including passwords, are stored unencrypted in the `data` folder. Do not share that folder.

## Known Limitations

- The player list is not populated yet
- The ban list is not populated yet

## Planned

- Player and ban list support
- Scheduled commands and command sequences
- Alerts and notifications
- Settings import/export

## License

Licensed under the [GNU General Public License v3.0](LICENSE).
