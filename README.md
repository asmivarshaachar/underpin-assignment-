# Neon Arcade | Jackpot

Match three identical symbols on the **center row** of a three-reel slot machine. Virtual credits only. This is a Unity 6 project.

## Run in a browser

From the repository root, run this command with Python 3 on Windows.

```powershell
py -m http.server 8000 --bind 127.0.0.1 --directory Build/WebGL
```

Open http://127.0.0.1:8000/ and click inside the game. Use Ctrl+C to stop the server. If needed, replace py with python or python3.

## Controls

Choose 10, 50 or 100. Click Spin, press Space or pull and release the red lever. A short partial drag cancels. SFX and music are independent. Music starts off. At zero credits, use Refill. Reloading starts a fresh balance of 1,000.

## Scoring

Three cherries pay 5x, bells 10x, BAR 15x and sevens 30x. These are gross payouts, including the stake. A non-match pays zero. The other rows are decorative. Last Win retains the most recent successful payout.

## Design

SlotGame selects three symbols once and charges once. ReelPath computes travel to each selected face. Reel uses masked images and eased movement. Cabinet settles the result once when the last reel stops. Animation speed cannot change the amount won. Extras include lever dragging, audio controls, a payout panel and keyboard input.

## Editor

Open Assets/Scenes/SlotMachine.unity in Unity 6.6. Press Play. The UI is generated at runtime. Use Arcade > Run rule tests to check the payout and reel logic. For a Web build, use File > Build Profiles, select Web and build into Build/WebGL.

## Credits and verification

Cabinet, background, lever, reel windows and symbols come from the assignment pack. Audio cues and the loop are synthesized. AI assistance was used for reference code, audio and documentation.

[Replace this line with your own implementation decisions, actual test results, editor and browser versions, and known limitations before publishing.]
