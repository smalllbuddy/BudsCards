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
