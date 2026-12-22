# Bud's Cards

By [SmalllBuddy](https://github.com/smalllbuddy) for ROUNDS

[Download Bud's Cards on Thunderstore](https://thunderstore.io/c/rounds/p/BudsCards/BudsCards/) · [Source on GitHub](https://github.com/smalllbuddy/BudsCards)

Checkout BudsMaps for some cool maps too!

###############

There are currently 20 cards included.

The in-game previews below include flashing effects.

![Actual Bullets](https://raw.githubusercontent.com/smalllbuddy/BudsCards/main/Previews/ActualBullets.gif) ![Ammunition Crate](https://raw.githubusercontent.com/smalllbuddy/BudsCards/main/Previews/AmmunitionCrate.gif)

![Atomic Rounds](https://raw.githubusercontent.com/smalllbuddy/BudsCards/main/Previews/AtomicRounds.gif) ![Bolt Action](https://raw.githubusercontent.com/smalllbuddy/BudsCards/main/Previews/BoltAction.gif)

![Cloud In ABottle](https://raw.githubusercontent.com/smalllbuddy/BudsCards/main/Previews/CloudInABottle.gif) ![Double Points](https://raw.githubusercontent.com/smalllbuddy/BudsCards/main/Previews/DoublePoints.gif)

![Dual Mag](https://raw.githubusercontent.com/smalllbuddy/BudsCards/main/Previews/DualMag.gif) ![Firepower Tonic](https://raw.githubusercontent.com/smalllbuddy/BudsCards/main/Previews/FirepowerTonic.gif)

![Gun Hammer](https://raw.githubusercontent.com/smalllbuddy/BudsCards/main/Previews/GunHammer.gif) ![Health Tonic](https://raw.githubusercontent.com/smalllbuddy/BudsCards/main/Previews/HealthTonic.gif)

![Light Rounds](https://raw.githubusercontent.com/smalllbuddy/BudsCards/main/Previews/LightRounds.gif) ![Pack APower](https://raw.githubusercontent.com/smalllbuddy/BudsCards/main/Previews/PackAPower.gif)

![Sawed Off Barrel](https://raw.githubusercontent.com/smalllbuddy/BudsCards/main/Previews/SawedOffBarrel.gif) ![Shield Potion](https://raw.githubusercontent.com/smalllbuddy/BudsCards/main/Previews/ShieldPotion.gif)

![Shrapnel Rounds](https://raw.githubusercontent.com/smalllbuddy/BudsCards/main/Previews/ShrapnelRounds.gif) ![Storm In ABottle](https://raw.githubusercontent.com/smalllbuddy/BudsCards/main/Previews/StormInABottle.gif)

![Time Slip](https://raw.githubusercontent.com/smalllbuddy/BudsCards/main/Previews/TimeSlip.gif) ![Unicellular](https://raw.githubusercontent.com/smalllbuddy/BudsCards/main/Previews/Unicellular.gif)

![Weeping Rounds](https://raw.githubusercontent.com/smalllbuddy/BudsCards/main/Previews/WeepingRounds.gif) ![Windy Rounds](https://raw.githubusercontent.com/smalllbuddy/BudsCards/main/Previews/WindyRounds.gif)

###############

BUILDING LOCALLY:

1. Install a .NET SDK with .NET Standard 2.1 support.
2. Place the game and mod assemblies at the paths listed in BudsCards.csproj under Dependencies.
3. Open the `CardArt` folder as a Unity project in **Unity 2018.4.34f1** with Windows build support. The editable card prefabs are under `Assets/Prefabs`.
4. Choose **Assets → Build BudsCards Art**. This builds the Windows bundle and copies it to `AssetsEmbedded/budscardsart` beside the mod project. Repeat this step after editing the art. The generated bundle and external assemblies are excluded from Git.
5. From the repository root, run `dotnet build BudsCards.csproj -c Release`. The project embeds the bundle in `bin/Release/netstandard2.1/BudsCards.dll`.

## Version history

### 1.2.9 · December 22, 2026

Added the missing 1.2.8 notes to the README and published the full version history in the Thunderstore Changelog tab. No gameplay changes.

### 1.2.8 · December 22, 2026

Updated the README with animated previews of all 20 cards, dated patch notes, a GitHub link, and instructions for building the card art. No gameplay changes.

### 1.2.7 · August 25, 2024

Corrected the description of Time Slip.

### 1.2.6 · August 25, 2024

Fixed several typos.

### 1.2.5 · August 25, 2024

Added Time Slip and adjusted the balance of Pack-A-Power.

### 1.2.4 · August 9, 2024

Fixed a bug and polished the art for Ammunition Crate.

### 1.2.3 · August 8, 2024

Removed Sentience, renamed Shield Tonic to Shield Potion, and made Gun Hammer affect attack speed instead of reload time. Slightly reduced the strength of Health Tonic, reworked several animations, and corrected card descriptions.

### 1.2.2 · March 17, 2024

Reworked Double Points and Health Tonic, gave Dual Mag a small buff, and corrected the Bolt Action text and patch notes.

### 1.2.1 · January 11, 2024

Added Weeping Rounds, brought back a reworked Sentience, and fixed the art for Unicellular.

### 1.2.0 · January 11, 2024

Rebuilt the mod after losing the original source code. Fixed card art placement and detailed stat descriptions. Reworked Double Points, removed Sentience, and buffed Cloud in a Bottle, Storm in a Bottle, and Firepower Tonic. Shortened Unicellular Organism to Unicellular and Shrapnel Based Rounds to Shrapnel Rounds.

### 1.1.4 · August 17, 2022

Added Storm in a Bottle, improved several animations, and buffed Gun Hammer. Rebalanced Cloud in a Bottle and fixed a compatibility issue with another mod.

### 1.1.3 · August 13, 2022

Fixed several minor issues.

### 1.1.2 · August 5, 2022

Added Pack-A-Power and Double Points. Adjusted card balance and fixed visual issues.

### 1.1.1 · August 1, 2022

Adjusted the balance of several cards.

### 1.1.0 · July 31, 2022

Replaced Evasive with Sentience and added Windy Rounds, Light Rounds, Cloud in a Bottle, and Ammunition Crate. Adjusted card balance.

### 1.0.3 · July 23, 2022

Corrected the mod description.

### 1.0.2 · July 23, 2022

Added Sawed Off Barrel and Atomic Bullets.

### 1.0.1 · July 20, 2022

Corrected the mod description.

### 1.0.0 · July 20, 2022

Launched with ten cards — Actual Bullets, Block Tonic, Bolt Action, Dual Mag, Evasive, Firepower Tonic, Gun Hammer, Health Tonic, Shrapnel Based Rounds, and Unicellular Organism.
