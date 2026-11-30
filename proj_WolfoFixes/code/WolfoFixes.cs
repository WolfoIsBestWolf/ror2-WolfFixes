using BepInEx;
using BepInEx.Logging;
using R2API;
using R2API.Utils;
using RoR2;
using System.Linq;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace WolfoFixes
{

    [BepInDependency("com.bepis.r2api")]
    [BepInDependency("com.Wolfo.WolfoLibrary")]
    [BepInPlugin("com.Wolfo.WolfFixes", "WolfoBugFixes", "1.4.0")]
    [NetworkCompatibility(CompatibilityLevel.NoNeedForSync, VersionStrictness.DifferentModVersionsAreOk)]
    //[BepInDependency(RiskOfOptions.PluginInfo.PLUGIN_GUID, BepInDependency.DependencyFlags.SoftDependency)]
    public class WolfFixes : BaseUnityPlugin
    {
        public static ManualLogSource log;

        public static bool riskyFixes;
        public static bool riskyTweaks;
        public void Awake()
        {
            WConfig.Awake();
            log = base.Logger;
            Assets.Init(base.Info);
            riskyFixes = BepInEx.Bootstrap.Chainloader.PluginInfos.ContainsKey("com.Moffein.RiskyFixes");
            riskyTweaks = BepInEx.Bootstrap.Chainloader.PluginInfos.ContainsKey("com.Moffein.RiskyTweaks");


        }


        public void Start()
        {
            log.LogMessage("Start");
            RoR2Application.onLoad += addRiskConfigLatest;

            //POT MOBILE JUMP SCARE
            Addressables.LoadAssetAsync<GameObject>(key: "525b404e87c469f4ab8034de0913d11a").WaitForCompletion().transform.GetChild(4).gameObject.SetActive(false);

            InteractableFixes.MissingDLCRequirements();

            if (WConfig.cfgDisable.Value)
            {
                WolfFixes.log.LogMessage("WolfoFixes disabled");
                return;
            }
            if (!WConfig.cfgDisableGameplay.Value)
            {
                BodyFixes.Start();
                ArtifactFixes.Start();
                DevotionFixes.Start();
                GameplayMisc.Start();

                ItemFixes.Start();
                EquipmentFixes.VisualFixes();
                EquipmentFixes.GameplayFixes();
                DCCS_SpawnPool.Main();

                PrayerBeads.Start();
                Simualcrum.Start();


                On.RoR2.BuffCatalog.Init += BuffCatalog_Init;
            }

            Visuals.Start();
            InteractableFixes.VisualFixes();
            TextFixes.Start();
            Audio.Start();
            RandomFixes.Start();

            LogFixes.Start();

            OptionPickupStuff.Start();
            SkinFixes.Start();

            //EquipmentCatalog.availability.CallWhenAvailable(MissingEliteDisplays.Start);

            GameModeCatalog.availability.CallWhenAvailable(ModSupport_CallLate);

            Language.onCurrentLanguageChanged += Language_onCurrentLanguageChanged;


        }



        private void BuffCatalog_Init(On.RoR2.BuffCatalog.orig_Init orig)
        {
            try
            {
                DLC2Content.Buffs.TeleportOnLowHealthActive.isCooldown = false;
                DLC2Content.Buffs.TeleportOnLowHealthVictim.isCooldown = false;
                //DLC2Content.Buffs.Oiled.isDebuff = true;

                //Dont allow in Tinker, because they do NOT do anything.
                DLC3Content.Buffs.AccelerantIgnited.flags = BuffDef.Flags.ExcludeFromNoxiousThorns;
                DLC3Content.Buffs.Electrocuted.flags = BuffDef.Flags.ExcludeFromNoxiousThorns;
                DLC3Content.Buffs.Conductive.flags = 0;



                DLC3Content.Buffs.Brittle.isDebuff = false; //Removing all fire effects is not a debuff bro

                //They forgot to tag like all these buffs.
                /*DLC3Content.Buffs.Accelerant.ignoreGrowthNectar = true;
                DLC3Content.Buffs.AccelerantIgnited.ignoreGrowthNectar = true;
                DLC3Content.Buffs.Conductive.ignoreGrowthNectar = true;
                DLC3Content.Buffs.Electrocuted.ignoreGrowthNectar = true;
                DLC3Content.Buffs.GravitySlow.ignoreGrowthNectar = true;
                DLC3Content.Buffs.InventoryDisable.ignoreGrowthNectar = true;
                DLC3Content.Buffs.Jailed.ignoreGrowthNectar = true;
                DLC2Content.Buffs.KnockUpHitEnemiesJuggleCount.ignoreGrowthNectar = true;
                DLC3Content.Buffs.NanoBug.ignoreGrowthNectar = true;
                DLC3Content.Buffs.SolusWingWeakpointDestroyed.ignoreGrowthNectar = true;
                DLC3Content.Buffs.Taunted.ignoreGrowthNectar = true;
                DLC3Content.Buffs.Underclock.ignoreGrowthNectar = true;
                DLC3Content.Buffs.VultureRoot.ignoreGrowthNectar = true;*/
                DLC3Content.Buffs.TrashToTreasureWhite.isCooldown = false;
                DLC3Content.Buffs.TrashToTreasureGreen.isCooldown = false;
                DLC3Content.Buffs.TrashToTreasureRed.isCooldown = false;
                DLC3Content.Buffs.TrashToTreasureYellow.isCooldown = false;

                DLC3Content.Buffs.PowerCubeBuff.isCooldown = false;
                DLC3Content.Buffs.PowerPyramidBuff.isCooldown = false;
                DLC3Content.Buffs.PowerOrbBuff.isCooldown = false;

            }
            catch { }

            orig();



            //var listPre = BuffCatalog.ignoreGrowthNectarIndices.ToList();

            //For better support with DLC3, because forgot to tag a bunch of buffs.
            //For better support with, literally all modded content.
            BuffCatalog.ignoreGrowthNectarIndices = (from buffDef in BuffCatalog.buffDefs
                                                     where (buffDef.ignoreGrowthNectar || buffDef.isDebuff || buffDef.isDOT)
                                                     select buffDef.buffIndex).ToArray<BuffIndex>();

            /*var listPost = BuffCatalog.ignoreGrowthNectarIndices.ToList();
            foreach (var index in listPost)
            {
                if (!listPre.Contains(index))
                {
                    Debug.Log(BuffCatalog.GetBuffDef(index));
                }
            }*/

        }

        private void Language_onCurrentLanguageChanged()
        {

            Language.onCurrentLanguageChanged -= Language_onCurrentLanguageChanged;
            if (!riskyFixes && Language.currentLanguage.TokenIsRegistered("_ITEM_BEARVOID_DESC"))
            {
                LanguageAPI.Add("ITEM_BEARVOID_DESC", Language.GetString("_ITEM_BEARVOID_DESC"));
            }
        }

        void addRiskConfigLatest()
        {
            RoR2Application.onLoad -= addRiskConfigLatest;
            bool riskOfOptions = BepInEx.Bootstrap.Chainloader.PluginInfos.ContainsKey("com.rune580.riskofoptions");
            if (riskOfOptions)
            {
                WConfig.RiskConfig();
            }

        }

        internal static void ModSupport_CallLate()
        {
            if (WConfig.cfgDisable.Value)
            {
                return;
            }
            if (!WConfig.cfgDisableGameplay.Value)
            {
                ItemTags.CallLate();
                BodyFixes.CallLate();
                Simualcrum.CallLate();

                //Prevent scrapping regen scrap.
                /*var pdtUnscrappableItems = Addressables.LoadAssetAsync<ExplicitPickupDropTable>(key: "6db5e5eb0ec0c394da95229ad89cea29").WaitForCompletion();
                HG.ArrayUtils.ArrayAppend(ref pdtUnscrappableItems.pickupEntries, new ExplicitPickupDropTable.PickupDefEntry()
                {
                    pickupDef = DLC1Content.Items.RegeneratingScrap,
                });*/
            }


            //Only ever possible to get 1 stack so shouldn't show x1.
            DLC2Content.Buffs.Boosted.canStack = false;
            DLC4Content.Buffs.MidasTouchFrozen.canStack = false;


            RoR2.Stats.StatDef.highestLunarPurchases.displayToken = "STATNAME_HIGHESTLUNARPURCHASES";
            RoR2.Stats.StatDef.highestBloodPurchases.displayToken = "STATNAME_HIGHESTBLOODPURCHASES";


            //Fix color having alpha of 0.
            RoR2Content.DroneDefs.MissileDrone.bodyPrefab.GetComponent<CharacterBody>().bodyColor.a = 1;
            RoR2Content.DroneDefs.MissileDrone.remoteOpBody.GetComponent<CharacterBody>().bodyColor.a = 1;


            //Fix Soulbound alt objective 
            DLC4Content.CursedBookSpells.Clarity.requiredPage = false;
            DLC4Content.CursedBookSpells.Die.requiredPage = true;
            DLC4Content.CursedBookSpells.SwarmOfFeralToddlers.requiredPage = false;
            DLC4Content.CursedBookSpells.UpgradeItem.requiredPage = false;
            DLC4Content.CursedBookSpells.WarpGate.requiredPage = false;
            DLC4Content.CursedBookSpells.TeamInvisibility.requiredPage = false;
            DLC4Content.CursedBookSpells.Purify.requiredPage = false;
        }



    }

}