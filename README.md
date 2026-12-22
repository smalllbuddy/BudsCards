# Bud's Cards

By [SmalllBuddy](https://github.com/smalllbuddy) for ROUNDS

[Download Bud's Cards on Thunderstore](https://thunderstore.io/c/rounds/p/BudsCards/BudsCards/)

Checkout BudsMaps for some cool maps too!

###############

There are currently 20 cards included.

###############

BUILDING LOCALLY:

1. Install a .NET SDK with .NET Standard 2.1 support.
2. Place the game and mod assemblies at the paths listed in BudsCards.csproj under Dependencies.
3. Supply the Unity asset bundle at AssetsEmbedded/budscardsart. The generated bundle and external assemblies are excluded from this source snapshot.
4. Run `dotnet build BudsCards.csproj -c Release`.
