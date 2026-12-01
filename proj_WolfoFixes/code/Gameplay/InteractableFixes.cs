using RoR2;
using RoR2.ExpansionManagement;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Networking;
using static WolfoLibrary.DLCS;

namespace WolfoFixes
{
    internal class InteractableFixes
    {
        public static void VisualFixes()
        {
            ShrineShapingFixes.Start();

            //Avoid duplicate Golemplains & BlackBeach
            //Avoid Special Stages removing a choice for 3rd Seers.
            On.RoR2.BazaarController.SetUpSeerStations += FixDuplicateAndEmptyThirdSeers;
            //For any mods adding extra seer stations.
            //Doubt it'd come up in vanilla.
            On.RoR2.SeerStationController.SetRunNextStageToTarget += BazaarDisableAllSeers;

            //Disable Broken Missile & FlameDrone rotation, so it no longer clips in the ground all the time.
            Addressables.LoadAssetAsync<InteractableSpawnCard>(key: "749e2ff7e1839074885efb0f82197ba7").WaitForCompletion().slightlyRandomizeOrientation = false;
            Addressables.LoadAssetAsync<InteractableSpawnCard>(key: "592ddd0e913440844b42eff65663abda").WaitForCompletion().slightlyRandomizeOrientation = false;

            On.EntityStates.DroneCombiner.DroneCombinerCombining.OnDeserialize += FixBrokenAH_DroneCombinerCombining_OnDeserialize;

            BasicPickupDropTable dtMimic = PickupDropTable.CreateInstance<BasicPickupDropTable>();
            dtMimic.name = "dtMimic";
            dtMimic.tier1Weight = 0.8f;
            dtMimic.tier2Weight = 0.2f;
            dtMimic.tier3Weight = 0.01f;
            dtMimic.canDropBeReplaced = false;
            dtMimic.requiredItemTags = new ItemTag[] { ItemTag.CanBeRental };
            Addressables.LoadAssetAsync<GameObject>(key: "RoR2/DLC4/Mimic/MimicBody.prefab").WaitForCompletion().GetComponent<ChestBehavior>().dropTable = dtMimic;


            GameObject ShrineHalcyonite0 = Addressables.LoadAssetAsync<GameObject>(key: "c10fd181efcffc24f8fed4c2f246fac8").WaitForCompletion();
            GameObject ShrineHalcyonite1 = Addressables.LoadAssetAsync<GameObject>(key: "98ee933fa2ace7141b3c0948538669a6").WaitForCompletion();

            ShrineHalcyonite0.transform.GetChild(2).GetComponent<CombatDirector>().enabled = false;
            ShrineHalcyonite1.transform.GetChild(2).GetComponent<CombatDirector>().enabled = false;
            ShrineHalcyonite0.transform.GetChild(3).GetComponent<CombatDirector>().enabled = false;
            ShrineHalcyonite1.transform.GetChild(3).GetComponent<CombatDirector>().enabled = false;

        }


        public static void MissingDLCRequirements()
        {
            Addressables.LoadAssetAsync<GameObject>(key: "RoR2/DLC1/VoidCoinBarrel/VoidCoinBarrel.prefab").WaitForCompletion().AddComponent<ExpansionRequirementComponent>().requiredExpansion = DLC1;
            
            Addressables.LoadAssetAsync<GameObject>(key: "RoR2/DLC2/ShrineColossusAccess.prefab").WaitForCompletion().AddComponent<ExpansionRequirementComponent>().requiredExpansion = DLC2;
            
            Addressables.LoadAssetAsync<GameObject>(key: "RoR2/DLC3/DroneCombinerStation/DroneCombinerStation.prefab").WaitForCompletion().AddComponent<ExpansionRequirementComponent>().requiredExpansion = DLC3;
            Addressables.LoadAssetAsync<GameObject>(key: "RoR2/DLC3/DroneScrapper/DroneScrapper.prefab").WaitForCompletion().AddComponent<ExpansionRequirementComponent>().requiredExpansion = DLC3;
            Addressables.LoadAssetAsync<GameObject>(key: "RoR2/DLC3/TripleDroneShop/TripleDroneShop.prefab").WaitForCompletion().AddComponent<ExpansionRequirementComponent>().requiredExpansion = DLC3;
            Addressables.LoadAssetAsync<GameObject>(key: "RoR2/DLC3/TemporaryItemsDistributor/TemporaryItemsShopTerminal.prefab").WaitForCompletion().AddComponent<ExpansionRequirementComponent>().requiredExpansion = DLC3;

            Addressables.LoadAssetAsync<GameObject>(key: "RoR2/DLC4/ShrineCompulsion/ShrineCompulsion.prefab").WaitForCompletion().AddComponent<ExpansionRequirementComponent>().requiredExpansion = DLC4;

        }

        private static void FixBrokenAH_DroneCombinerCombining_OnDeserialize(On.EntityStates.DroneCombiner.DroneCombinerCombining.orig_OnDeserialize orig, EntityStates.DroneCombiner.DroneCombinerCombining self, NetworkReader reader)
        {
            //NetworkServer.FindLocalObject, on Client
            //This always results in Null
            //Idk how to fix it better
            NetworkInstanceId netId = reader.ReadNetworkId();
            NetworkInstanceId netId2 = reader.ReadNetworkId();
            GameObject gameObject = ClientScene.FindLocalObject(netId);
            GameObject gameObject2 = ClientScene.FindLocalObject(netId2);
            if (gameObject)
            {
                self.toUpgrade = gameObject.GetComponent<CharacterBody>();
            }
            if (gameObject2)
            {
                self.toDestroy = gameObject2.GetComponent<CharacterBody>();
            }

            self._controller = self.gameObject.GetComponent<DroneCombinerController>();
        }

        private static void BazaarDisableAllSeers(On.RoR2.SeerStationController.orig_SetRunNextStageToTarget orig, SeerStationController self)
        {
            orig(self);
            if (BazaarController.instance)
            {
                for (int i = 0; i < BazaarController.instance.seerStations.Length; i++)
                {
                    BazaarController.instance.seerStations[i].GetComponent<PurchaseInteraction>().SetAvailable(false);
                }
            }
        }
        private static void FixDuplicateAndEmptyThirdSeers(On.RoR2.BazaarController.orig_SetUpSeerStations orig, BazaarController self)
        {
            orig(self);

            List<string> takenBaseScenes = new List<string>();
            List<SeerStationController> seersToFix = new List<SeerStationController>();
            foreach (SeerStationController seer in self.seerStations)
            {
                if (seer.targetSceneDefIndex != -1)
                {
                    string a = SceneCatalog.indexToSceneDef[seer.targetSceneDefIndex].baseSceneName;
                    //WolfoMain.Logger.LogMessage(a);
                    if (takenBaseScenes.Contains(a))
                    {
                        seersToFix.Add(seer);
                    }
                    else
                    {
                        takenBaseScenes.Add(a);
                    }
                }
                else
                {
                    seersToFix.Add(seer);
                }
            }
            if (seersToFix.Count > 0)
            {
                SceneDef nextStageScene = Run.instance.nextStageScene;
                List<SceneDef> list = new List<SceneDef>();
                if (nextStageScene != null)
                {
                    int stageOrder = nextStageScene.stageOrder;
                    foreach (SceneDef sceneDef in SceneCatalog.allSceneDefs)
                    {
                        if (sceneDef.stageOrder == stageOrder && (sceneDef.requiredExpansion == null || Run.instance.IsExpansionEnabled(sceneDef.requiredExpansion)) && self.IsUnlockedBeforeLooping(sceneDef))
                        {
                            if (!takenBaseScenes.Contains(sceneDef.baseSceneName))
                            {
                                // WolfoMain.Logger.LogMessage(sceneDef);
                                list.Add(sceneDef);
                            }
                        }
                    }
                }
                if (list.Count > 0)
                {
                    foreach (var seer in seersToFix)
                    {
                        Util.ShuffleList<SceneDef>(list, self.rng);
                        int index = list.Count - 1;
                        seer.SetTargetScene(list[index]);
                        list.RemoveAt(index);
                        seer.GetComponent<PurchaseInteraction>().SetAvailable(true);
                    }
                }
            }

        }

    }


}
