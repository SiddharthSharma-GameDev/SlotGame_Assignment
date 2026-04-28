# Unity Slot Game Assignment

## Game Overview

This is a Unity-based slot machine game prototype created for the Unity Developer Intern assignment at Underpin Technology.

The game features a 3-reel slot machine where the player spends credits to spin the reels. The player wins when all three reels land on the same symbol. The game also includes a bonus symbol reward, suspense-based reel spinning, result sounds, lever touch feedback, and an out-of-credits restart popup.

## Features

- 3-reel slot machine gameplay
- Randomized symbol outcomes using Unity RNG
- Smooth reel spinning with gradual slowdown
- Suspense-based final reel spin for better game feel
- Winning logic when all three symbols match
- Credit system with spin cost and payout rewards
- Bonus symbol reward feature
- Result sounds for win, bonus, and no-win outcomes
- Lever touch sound feedback
- Out-of-credits popup with restart confirmation
- Yes/No popup interaction
- Clean UI using provided assets
- Organized Unity project structure
- Commented and readable C# scripts

## Controls
- Click/touch the lever to spin

## Gameplay Rules

- Each spin costs 50 credits.
- The player wins only when all three reels stop on the same symbol.
- If a Bonus symbol appears on any reel without a jackpot, the player receives a small bonus reward.
- When credits are lower than the spin cost, an out-of-credits popup appears and allows the player to restart.

## Payouts

- Seven: 500 credits
- Cherry: 300 credits
- TripleBar: 200 credits
- Bonus: 150 credits
- Bonus symbol appearing on any reel gives a small reward of 25 credits if it is not a jackpot.

## How to Run in Unity

1. Clone or download this repository.
2. Open the project in Unity.
3. Open the scene located at `Assets/Scenes/MainScene.unity`.
4. Press Play in the Unity Editor.
5. Click the spin button to play.

## WebGL Build Instructions

The WebGL build is included inside the repository under:

`Build/WebGL`

To run the WebGL build locally:

1. Open the `Build/WebGL` folder.
2. Start a local server in that folder.
3. Open the local server URL in a browser.

Note: WebGL builds may not run correctly by directly opening `index.html` due to browser security restrictions. A local server is recommended.

## Project Structure

```text
Assets/
├── Prefabs/
├── Scenes/
├── Scripts/
├── Sprites/
└── UI/
Scripts
SlotSymbol.cs
Stores symbol data such as symbol name, sprite, and payout.
ReelController.cs
Controls individual reel spinning, randomized symbol switching, gradual slowdown, suspense timing, and reel tick sounds.
SlotMachineManager.cs
Handles spin button input, credits, spin cost, payouts, win checking, bonus reward logic, result sounds, and out-of-credits popup flow.
LeverTouchSound.cs
Plays a heavy lever-like sound when the lever is touched or clicked.
Thought Process / Approach

I focused on building the assignment in a clean and modular way. The slot symbol data is separated from reel logic using a serializable SlotSymbol class. Each reel has its own ReelController, while the main gameplay flow is handled by SlotMachineManager.

The reel animation was designed to feel more like a real slot machine. The first reel stops earlier, the second reel stops after a longer delay, and the final reel spins for a longer time with gradual slowdown to create suspense before the result appears.

To improve game feel, I added procedural reel tick sounds that slow down with the reel timing. I also added different result sounds for win, bonus, and no-win outcomes. The lever has touch sound feedback to make the slot machine feel more interactive.

For user experience, I added an out-of-credits popup with Yes and No buttons. When the player does not have enough credits to spin, the popup allows them to restart the game and reset credits.

Bonus Features
Suspense-based long final reel spin
Reel tick sound synced with slowdown
Win, bonus, and no-win result sounds
Bonus symbol reward system
Credit and spin cost system
Out-of-credits restart popup
Yes/No popup interaction
Lever touch sound feedback
Meaningful comments in scripts