# Neon Arcade | Jackpot

![Jackpot gameplay](jackpot.jpg)

▶ **[Watch the gameplay video](Jackpot_demo.mp4)**

A three-reel slot machine made in Unity 6. Match three identical symbols on the centre row to win. Virtual credits only.

## How to run

Open the project in Unity 6000.6.8f1, open Assets/Scenes/SampleScene and press Play.

## Controls

Choose a bet of 10, 50 or 100. Click Spin, press Space or click the red lever. The Music and SFX buttons are at the top right. You start with 1,000 credits, and they refill to 1,000 when they run out.

## Scoring

Three cherries pay 5x the bet, bells 10x, BAR 15x and sevens 30x. Any other result pays nothing. Last Win shows the most recent payout.

## How it works

Assets/scripts/SlotMachine.cs picks a random symbol for each reel, takes the bet, spins the reels with eased scrolling, stops them one after another, checks for three matching symbols, pays out and plays the sounds.

Assets/scripts/ArcadeLayout.cs lays out and colours the screen (panel, buttons, pay table) in the burgundy and gold theme.

Assets/UI/Resources holds the machine, lever and symbol art from the assignment pack. Assets/Sounds/Resources holds the sound effects and the music loop.

The reels, lever and win flash are animated in code (coroutines in SlotMachine.cs), so the project needs no Prefabs or Animations folders.

## Credits

The idea, design and testing are mine. I used ChatGPT and Claude to help write and fix the code and polish the visuals.

## License

Copyright © 2026 Varsha B S Acharya. All rights reserved. This code is shared for viewing only; see [LICENSE](LICENSE). Please don't copy or reuse it without my written permission.
