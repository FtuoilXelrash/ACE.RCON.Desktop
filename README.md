# ACE RCON Desktop Client

Windows desktop RCON client for ACE (Asheron's Call Emulator) servers.

## Current Status: Phase 1 Complete ✅

**Version:** 1.0.0 (Phase 1 - Core Foundation)

### Implemented Features

- ✅ Visual Studio 2022 solution (.NET Framework 4.8)
- ✅ Dual transport support (TCP and WebSocket)
- ✅ Auto-detection of server authentication mode
- ✅ Rust-style authentication (password only)
- ✅ ACE-style authentication (account + password)
- ✅ Real-time console output
- ✅ Command execution with response handling
- ✅ Connection status indicator
- ✅ Basic logging system
- ✅ Event-driven architecture

---

## Building the Application

### Prerequisites

1. **Windows 10/11 (64-bit)**
2. **Visual Studio 2022** (Community, Professional, or Enterprise)
   - Workload: .NET desktop development
3. **.NET Framework 4.8 SDK** (usually included with VS 2022)
4. **NuGet Package Manager** (included with Visual Studio)

### Build Steps

1. **Open the solution:**
   ```
   Double-click: ACE.RCON.Desktop.sln
   ```

2. **Restore NuGet packages:**
   - Visual Studio should automatically restore packages
   - Or manually: Right-click solution → Restore NuGet Packages

3. **Build the solution:**
   - **Debug build:** Press `F6` or Build → Build Solution
   - **Release build:** Change configuration to "Release" and build

---

## Running the Application

### First Run

1. Launch `ACE.RCON.Desktop.exe`
2. The application will create a `logs` folder in the same directory

### Connecting to ACE RCON Server

**WebSocket Connection (Recommended):**
1. Address: `127.0.0.1` (or your server IP)
2. Port: `9005` (default WebSocket RCON port)
3. Password: Your RCON password
4. Account: Leave blank for Rust-style OR enter account name for ACE-style
5. Select: **WebSocket** radio button
6. Click: **Connect**

**TCP Connection:**
1. Address: `127.0.0.1` (or your server IP)
2. Port: `9004` (default TCP RCON port)
3. Password: Your RCON password
4. Account: Leave blank for Rust-style OR enter account name for ACE-style
5. Select: **TCP** radio button
6. Click: **Connect**

### Using the Console

Once connected and authenticated:
- Real-time server logs will appear in the console window
- Type commands in the command input field (bottom)
- Press `Enter` or click `Send` to execute commands

**Example Commands:**
```
status
hello
players
listplayers
world broadcast Welcome to the server!
acecommands
pop
```

---

## Testing Checklist (Phase 1)

### Connection Tests

- [ ] **WebSocket connection to localhost:9005**
  - Expected: Connection successful

- [ ] **TCP connection to localhost:9004**
  - Expected: Connection successful

- [ ] **Invalid address**
  - Expected: Connection failed with error message

- [ ] **Invalid port**
  - Expected: Connection failed with error message

### Authentication Tests

- [ ] **Rust-style auth (password only)**
  - Leave Account field blank
  - Enter password
  - Expected: Authentication successful

- [ ] **ACE-style auth (account + password)**
  - Enter account name (must have AccessLevel >= 4)
  - Enter password
  - Expected: Authentication successful

- [ ] **Invalid password**
  - Expected: Authentication failed with error message

- [ ] **ACE auth with insufficient permissions (AccessLevel < 4)**
  - Expected: Authentication failed

### Command Tests

- [ ] **Send `status` command**
  - Expected: Server status response in console

- [ ] **Send `hello` command**
  - Expected: Full server state response

- [ ] **Send `players` command**
  - Expected: List of online players

- [ ] **Send invalid command**
  - Expected: Error response in console

- [ ] **Send command while disconnected**
  - Expected: Warning message

### Real-Time Log Tests

- [ ] **Console log messages appear**
  - Expected: Server logs stream in real-time

- [ ] **Player login event**
  - Expected: "[PLAYER] PlayerName logged in" message

- [ ] **Player logoff event**
  - Expected: "[PLAYER] PlayerName logged off" message

### UI Tests

- [ ] **Connection UI disabled while connected**
  - Expected: Address, port, password fields disabled

- [ ] **Command field enabled only when connected**
  - Expected: Can only send commands when authenticated

- [ ] **Status label updates correctly**
  - Disconnected: Gray "Disconnected"
  - Connecting: Orange "Connecting..."
  - Connected: Green "Connected (WebSocket)" or "Connected (TCP)"
  - Error: Red "Connection failed" or "Authentication failed"

- [ ] **Disconnect button works**
  - Expected: Graceful disconnection, UI returns to initial state

- [ ] **Window close while connected**
  - Expected: Confirmation dialog appears

---

## Troubleshooting

### Connection Issues

**Problem:** "Connection failed"
- **Check:** Is the ACE RCON server running?
- **Check:** Is RCON enabled in server settings?
  - `RconEnabled=true` (for TCP)
  - `WebRconEnabled=true` (for WebSocket)
- **Check:** Firewall blocking the port?
- **Check:** Correct IP address and port?

**Problem:** "Authentication failed"
- **Check:** Correct password?
- **Check:** For ACE-style: Account exists and has AccessLevel >= 4 (Developer/Admin)?
- **Check:** Server auth mode matches client auth attempt?

### Log Issues

**Problem:** No logs appearing
- **Check:** `logs` folder created in application directory?
- **Check:** File permissions allow writing?
- **Check:** Check logs for errors: `logs/app_YYYY-MM-DD.log`

### Performance Issues

**Problem:** Console laggy with many messages
- This is expected in Phase 1
- Message filtering will be added in Phase 3

---

## Known Limitations (Phase 1)

- ⚠️ No message filtering (all logs shown)
- ⚠️ No color customization
- ⚠️ No command history
- ⚠️ No player list UI
- ⚠️ No chat tab
- ⚠️ No server info tab
- ⚠️ No configuration persistence
- ⚠️ No system tray support
- ⚠️ No auto-reconnect

These features will be added in subsequent phases.

---

## Log Files

Application logs are stored in: `logs/app_YYYY-MM-DD.log`

**Log Levels:**
- `DEBUG` - Detailed diagnostic information
- `INFO` - General information
- `WARNING` - Warning messages
- `ERROR` - Error messages with stack traces

**To enable debug logging:**
- Modify `Logger.EnableDebugLogging = true` in code
- Or wait for Phase 8 (Configuration & Profiles) for UI toggle

---

## Next Steps (Phases 2-10)

**Phase 2:** Console Tab (filtering, history, colors)
**Phase 3:** Message Filtering & Colors
**Phase 4:** Players Tab
**Phase 5:** Server Info & Chat Tabs
**Phase 6:** Bans & Configuration Tabs
**Phase 7:** System Tray & Mini Window
**Phase 8:** Configuration & Profiles
**Phase 9:** Theming & Polish
**Phase 10:** Testing & Optimization

---

## Development Notes

### Project Structure

```
~working/
├── ACE.RCON.Desktop.sln          # Visual Studio solution
├── source/                        # All source code
│   ├── Core/                      # Main application
│   ├── RCON/                      # RCON protocol implementation
│   │   └── Models/                # Data models
│   ├── Utilities/                 # Helper classes
│   └── Properties/                # Assembly info & resources
├── bin/                           # Build output (auto-generated)
├── logs/                          # Application logs (auto-generated)
└── research/                      # Documentation
    ├── DESKTOP_CLIENT_GUIDE.md
    └── PROJECT_ANALYSIS_AND_RECOMMENDATIONS.md
```

### Key Classes

- **`AceRconClient`** - Main RCON protocol handler
- **`WebSocketConnection`** - WebSocket transport implementation
- **`TcpConnection`** - TCP transport implementation
- **`RconRequest/RconResponse`** - Protocol message models
- **`Logger`** - File-based logging system
- **`MainWindow`** - Main application form

### Events

The `AceRconClient` raises the following events:
- `Connected` - Connection established
- `Disconnected` - Connection closed (with reason)
- `MessageReceived` - Console log message received
- `PlayerLogin` - Player logged in
- `PlayerLogoff` - Player logged off
- `ServerStatusUpdated` - Server status changed
- `ErrorOccurred` - Error occurred

---

## Support & Feedback

For issues, questions, or suggestions:
- Check the research documentation
- Review log files for errors
- Test with different connection types
- Verify server configuration

---

**Phase 1 Status:** ✅ Complete - Ready for testing!
**Next Phase:** Phase 2 - Console Tab Enhancement
