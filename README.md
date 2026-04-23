# DeskGuard 🛡️

**DeskGuard** is a stealthy security application for Windows designed to catch "pranksters" or unauthorized users who try to access your computer when you leave it unlocked.

## How it Works
1. **Invisible Lock**: When activated, the app takes a screenshot of all your monitors and displays it in full screen. To anyone walking by, the computer looks exactly as you left it.
2. **Detection**: The moment someone moves the mouse or presses a key, a PIN entry overlay appears.
3. **Capture**: If the intruder fails to enter the correct PIN within the configured time or exceeds the maximum attempts, the app silently takes a photo using the webcam and displays it in full screen while remaining locked.
4. **Security**: Common system shortcuts like `Win`, `Alt+Tab`, and `Ctrl+Esc` are hooked and disabled to prevent easy bypassing.

## Features
- **Global Hotkey**: Press `Ctrl + Shift + L` to activate the lock instantly from anywhere.
- **Grace Period**: Configurable delay before the app starts monitoring, giving you time to leave your desk.
- **Multi-Monitor Support**: Covers all connected screens and centers the PIN entry on the primary monitor.
- **Intruder Alert**: Full-screen "mugshot" of the intruder if they fail to unlock.
- **English Interface**: Clean and professional UI.

## Configuration
- **Unlock PIN**: Set your secret code.
- **Timeout**: How many seconds the user has to enter the PIN once detected.
- **Max Attempts**: Number of wrong PINs allowed before a photo is taken.
- **Wait Time**: Delay (in seconds) after activation before monitoring begins.

## Installation & Running
### Prerequisites
- .NET 10.0 SDK
- Windows OS (WPF-based)

### Run from Source
1. Clone the repository.
2. Open a terminal in the project folder.
3. Run:
   ```bash
   dotnet run
   ```

## Technical Details
- **Framework**: C# / .NET WPF
- **Libraries**: 
  - `OpenCvSharp4`: For webcam capture.
  - `System.Drawing.Common`: For screen capture.
- **Win32 API**: Uses `SetWindowsHookEx` for keyboard hooking and `RegisterHotKey` for the global shortcut.

## Disclaimer
This tool is intended for personal security and educational purposes. Use it responsibly and in compliance with your local privacy laws regarding camera usage.

---
Created by Gemini CLI.
