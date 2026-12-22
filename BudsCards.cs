using BepInEx;
using UnboundLib;
using BudsCards;
using CardChoiceSpawnUniqueCardPatch.CustomCategories;
using Jotunn.Utils;
using HarmonyLib;
using UnboundLib.Cards;

namespace BudsCards
{
    [BepInPlugin("com.Smalllbuddy.BudsCards", "BudsCards", "1.2.0")]
    [BepInProcess("Rounds.exe")]
    public class BudsCards : BaseUnityPlugin
    {
        private const string ModId = "com.Smalllbuddy.BudsCards";
        private const string ModName = "BudsCards";
        public const string Version = "1.2.1";
        public const string ModInitials = "BC";

        public static BudsCards instance { get; private set; }

        private void Awake() => new Harmony("com.Smalllbuddy.BudsCards").PatchAll();

        private void Start()
        {
            instance = this;
            CustomCard.BuildCard<ActualBullets>();
            CustomCard.BuildCard<FirepowerTonic>();
            CustomCard.BuildCard<HealthTonic>();
            CustomCard.BuildCard<BlockTonic>();
            CustomCard.BuildCard<DualMag>();
            CustomCard.BuildCard<UnicellularOrganism>();
            CustomCard.BuildCard<ShrapnelBasedRounds>();
            CustomCard.BuildCard<BoltAction>();
            CustomCard.BuildCard<GunHammer>();
            CustomCard.BuildCard<SawedOffBarrel>();
            CustomCard.BuildCard<AtomicRounds>();
            CustomCard.BuildCard<AmmunitionCrate>();
            CustomCard.BuildCard<LightRounds>();
            CustomCard.BuildCard<CloudInABottle>();
            CustomCard.BuildCard<WindyRounds>();
            CustomCard.BuildCard<PackAPower>();
            CustomCard.BuildCard<DoublePoints>();
            CustomCard.BuildCard<StormInABottle>();
            CustomCard.BuildCard<WeepingAngel>();
            CustomCard.BuildCard<TimeSlip>();
        }
    }
}
