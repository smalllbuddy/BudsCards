using Jotunn.Utils;
using BepInEx;
using UnboundLib;
using BudsCards;
using CardChoiceSpawnUniqueCardPatch.CustomCategories;
using System;
using System.Collections.Generic;
using System.Text;
using HarmonyLib;
using UnboundLib.Cards;
using UnityEngine;

namespace BudsCards
{
    internal class Assets
    {
        private static readonly AssetBundle Bundle = AssetUtils.LoadAssetBundleFromResources("budscardsart", typeof(BudsCards).Assembly);
        public static GameObject ActualBulletsArt = Assets.Bundle.LoadAsset<GameObject>("C_ActualBullets");
        public static GameObject HealthTonicArt = Assets.Bundle.LoadAsset<GameObject>("C_HealthTonic");
        public static GameObject FirepowerTonicArt = Assets.Bundle.LoadAsset<GameObject>("C_FirepowerTonic");
        public static GameObject BlockTonicArt = Assets.Bundle.LoadAsset<GameObject>("C_BlockTonic");
        public static GameObject DualMagArt = Assets.Bundle.LoadAsset<GameObject>("C_DualMag");
        public static GameObject BoltActionArt = Assets.Bundle.LoadAsset<GameObject>("C_BoltAction");
        public static GameObject UnicellularOrganismArt = Assets.Bundle.LoadAsset<GameObject>("C_UnicellularOrganism");
        public static GameObject ShrapnelBasedRoundsArt = Assets.Bundle.LoadAsset<GameObject>("C_ShrapnelBasedRounds");
        public static GameObject GunHammerArt = Assets.Bundle.LoadAsset<GameObject>("C_GunHammer");
        public static GameObject RadioactiveArt = Assets.Bundle.LoadAsset<GameObject>("C_Radioactive");
        public static GameObject SawedOffBarrelArt = Assets.Bundle.LoadAsset<GameObject>("C_SawedOffBarrel");
        public static GameObject WindyRoundsArt = Assets.Bundle.LoadAsset<GameObject>("C_WindyBullets");
        public static GameObject CloudInABottleArt = Assets.Bundle.LoadAsset<GameObject>("C_CloudInABottle");
        public static GameObject LightRoundsArt = Assets.Bundle.LoadAsset<GameObject>("C_LightRounds");
        public static GameObject AmmunitionCrateArt = Assets.Bundle.LoadAsset<GameObject>("C_AmmunitionCrate");
        public static GameObject DoublePointsArt = Assets.Bundle.LoadAsset<GameObject>("C_DoublePoints");
        public static GameObject PackAPowerArt = Assets.Bundle.LoadAsset<GameObject>("C_PackAPower");
        public static GameObject StormInABottleArt = Assets.Bundle.LoadAsset<GameObject>("C_StormInABottle");
        public static GameObject SentienceArt = Assets.Bundle.LoadAsset<GameObject>("C_Sentience");
        public static GameObject WeepingAngelArt = Assets.Bundle.LoadAsset<GameObject>("C_WeepingAngel");
        public static GameObject TimeSlipArt = Assets.Bundle.LoadAsset<GameObject>("C_TimeSlip");
    }
}
