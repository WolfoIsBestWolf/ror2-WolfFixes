using RoR2;
using RoR2.EntitlementManagement;
using RoR2.UI;
using RoR2.Stats;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Networking;

namespace WolfoLibrary.Testing
{
    class Commands
    {
        public static bool cheatsEnabled = false;

        public static void Awake()
        {

            On.RoR2.EntitlementManagement.EntitlementAbstractions.VerifyLocalSteamUser += EntitlementAbstractions_VerifyLocalSteamUser;
            On.RoR2.ModelSkinController.CCApplySkin += ModelSkinController_CCApplySkin;
        }

        private static void ModelSkinController_CCApplySkin(On.RoR2.ModelSkinController.orig_CCApplySkin orig, ConCommandArgs args)
        {
            orig(args);
            int num = args.TryGetArgInt(0).GetValueOrDefault(0);
            CharacterBody characterBody = args.TryGetSenderBody();
            if (characterBody)
            {
                characterBody.skinIndex = (uint)num;
            }
        }

        public static List<EntitlementDef> disabledDefs;

        private static bool EntitlementAbstractions_VerifyLocalSteamUser(On.RoR2.EntitlementManagement.EntitlementAbstractions.orig_VerifyLocalSteamUser orig, EntitlementDef entitlementDef)
        {
            if (disabledDefs != null && disabledDefs.Contains(entitlementDef))
            {
                return false;
            }
            return orig(entitlementDef);
        }


        [ConCommand(commandName = "effect_pooling", flags = (ConVarFlags.None), helpText = "Toggle pooling of effects")]
        private static void CCEffectsPool(ConCommandArgs args)
        {
            EffectManager.ClearAllPools(true);
            EffectManager._UsePools = !EffectManager._UsePools;
            Debug.Log("Effects are pooled: " + EffectManager._UsePools);
        }

        [ConCommand(commandName = "load", flags = (ConVarFlags.None), helpText = "Load given asset")]
        private static void CCLoad(ConCommandArgs args)
        {
            Debug.Log("Loading: " + args.TryGetArgString(0));
            Debug.Log(Addressables.LoadAssetAsync<UnityEngine.Object>(key: args.TryGetArgString(0)).WaitForCompletion());
        }
        [ConCommand(commandName = "kill_player", flags = (ConVarFlags.None), helpText = "Kill all players")]
        private static void CCkill_player(ConCommandArgs args)
        {
            if (!cheatsEnabled)
            {
                Debug.Log("WolfoLibrary commands are only available with DebugToolkit installed");
                return;
            }
            foreach (PlayerCharacterMasterController player in PlayerCharacterMasterController.instances)
            {
                player.master.godMode = false;
                player.master.TrueKill();
            }
        }
    
        [ConCommand(commandName = "random_equipment", flags = (ConVarFlags.None), helpText = "RandomEquipment")]
        private static void CCRandomEq(ConCommandArgs args)
        {
            if (!cheatsEnabled)
            {
                Debug.Log("WolfoLibrary commands are only available with DebugToolkit installed");
                return;
            }
            args.senderBody.inventory.GiveRandomEquipment();
        }
        [ConCommand(commandName = "random_unlocks", flags = (ConVarFlags.None), helpText = "RandomUnlocks (amount)")]
        private static void CCRandomUnlock(ConCommandArgs args)
        {
            if (!cheatsEnabled)
            {
                Debug.Log("WolfoLibrary commands are only available with DebugToolkit installed");
                return;
            }
            int a = args.TryGetArgInt(0).GetValueOrDefault(1);
            int done = 0;
            while (done < a)
            {
                int random = Run.instance.runRNG.RangeInt(0, UnlockableCatalog.unlockableCount);
                var def = UnlockableCatalog.GetUnlockableDef((UnlockableIndex)random);
                if (!def.hidden)
                {
                    done++;
                    foreach (NetworkUser networkUser in NetworkUser.readOnlyInstancesList)
                    {
                        if (networkUser.isParticipating)
                        {
                            networkUser.ServerHandleUnlock(def);
                        }
                    }
                }

            }
        }

        [ConCommand(commandName = "remove_equip", flags = (ConVarFlags.None), helpText = "Remove Equipment")]
        private static void CCRemoveEquip(ConCommandArgs args)
        {
            if (!cheatsEnabled)
            {
                Debug.Log("WolfoLibrary commands are only available with DebugToolkit installed");
                return;
            }
            args.senderBody.inventory.SetEquipmentIndex(EquipmentIndex.None, true);
        }


        [ConCommand(commandName = "run_complete_wave", flags = (ConVarFlags.SenderMustBeServer | ConVarFlags.Cheat), helpText = "Complete the current Simulacrum wave.")]
        private static void CCRunEndWave(ConCommandArgs args)
        {
            if (!cheatsEnabled)
            {
                Debug.Log("WolfoLibrary commands are only available with DebugToolkit installed");
                return;
            }
            InfiniteTowerRun infiniteTowerRun = Run.instance as InfiniteTowerRun;
            if (!infiniteTowerRun)
            {
                throw new ConCommandException("No Infinite Tower run is currently in progress.");
            }
            infiniteTowerRun.waveController.KillSquad();
            if ((bool)infiniteTowerRun.waveController.combatDirector)
            {
                infiniteTowerRun.waveController.combatDirector.monsterCredit = 0f;
            }
            infiniteTowerRun.waveController.totalWaveCredits = 0f;
        }

        [ConCommand(commandName = "remove_all_unlocks", flags = ConVarFlags.None, helpText = "Removes all unlockables and achievements on current profile")]
        public static void CC_RemoveUnlocks(ConCommandArgs args)
        {
            if (!cheatsEnabled)
            {
                Debug.Log("WolfoLibrary commands are only available with DebugToolkit installed");
                return;
            }
            var a = LocalUserManager.GetFirstLocalUser();
            var b = a.userProfile;
            var c = b.statSheet;

            if (b != null)
            {
                for (int i = 0; UnlockableCatalog.unlockableCount > i; i++)
                {
                    c.RemoveUnlockable((UnlockableIndex)i);
                }
                for (int i = b.achievementsList.Count - 1; 0 <= i; i--)
                {
                    b.RevokeAchievement(b.achievementsList[i]);
                }
                b.RequestEventualSave();
            }

        }

        [ConCommand(commandName = "clear_notifs", flags = ConVarFlags.None, helpText = "Clear Notifications")]
        public static void CC_clear_notifs(ConCommandArgs args)
        {

            var a = LocalUserManager.GetFirstLocalUser();
            var b = a.userProfile;
            var c = b.statSheet;
            if (b != null)
            {
                b.ClearAllAchievementNotifications();
            }
        }

        [ConCommand(commandName = "grant_all_unlocks", flags = ConVarFlags.None, helpText = "Grants all unlockables and achievements on current profile")]
        public static void CC_AllUnlocks(ConCommandArgs args)
        {
            if (!cheatsEnabled)
            {
                Debug.Log("WolfoLibrary commands are only available with DebugToolkit installed");
                return;
            }
            var a = LocalUserManager.GetFirstLocalUser();
            var b = a.userProfile;
            var c = b.statSheet;
            if (b != null)
            {
                for (int i = 0; AchievementManager.achievementDefs.Length > i; i++)
                {
                    b.AddAchievement(AchievementManager.achievementDefs[i].identifier, false);
                }
                for (int i = 0; UnlockableCatalog.unlockableCount > i; i++)
                {
                    c.AddUnlockable((UnlockableIndex)i);
                }
                for (int i = 0; BodyCatalog.bodyCount > i; i++)
                {
                    c.PushStatValue(PerBodyStatDef.timesSummoned, (BodyIndex)i, 1);
                }
                for (int i = 0; SurvivorCatalog.survivorCount > i; i++)
                {
                    c.PushStatValue(PerBodyStatDef.totalWins, SurvivorCatalog.survivorIndexToBodyIndex[i], 1);
                }
                for (int i = 0; PickupCatalog.pickupCount > i; i++)
                {
                    b.SetPickupDiscovered(new PickupIndex(i), true);
                }
                b.ClearAllAchievementNotifications();
                b.RequestEventualSave();
            }
        }

        [ConCommand(commandName = "evolve_lemurians", flags = ConVarFlags.ExecuteOnServer, helpText = "Evolves all Devoted Lemurians")]
        public static void CC_evolve_lemurian(ConCommandArgs args)
        {
            if (!cheatsEnabled)
            {
                Debug.Log("WolfoLibrary commands are only available with DebugToolkit installed");
                return;
            }
            DevotionInventoryController.ActivateAllDevotedEvolution();
        }
        [ConCommand(commandName = "poor", flags = ConVarFlags.ExecuteOnServer, helpText = "Set money to 0")]
        public static void CC_poor(ConCommandArgs args)
        {
            if (!cheatsEnabled)
            {
                Debug.Log("WolfoLibrary commands are only available with DebugToolkit installed");
                return;
            }
            args.senderMaster.money = 0;
        }
        [ConCommand(commandName = "rich", flags = ConVarFlags.ExecuteOnServer, helpText = "Set money to max")]
        public static void CC_rich(ConCommandArgs args)
        {
            if (!cheatsEnabled)
            {
                Debug.Log("WolfoLibrary commands are only available with DebugToolkit installed");
                return;
            }
            args.senderMaster.money = (uint.MaxValue / 2);
        }

        [ConCommand(commandName = "no_cooldowns", flags = ConVarFlags.ExecuteOnServer, helpText = "Removes Skill Cooldown for current stage")]
        public static void CC_Cooldown(ConCommandArgs args)
        {
            if (!cheatsEnabled)
            {
                Debug.Log("WolfoLibrary commands are only available with DebugToolkit installed");
                return;
            }
            if (!args.senderMaster)
            {
                return;
            }
            if (!args.senderMaster.GetBody())
            {
                return;
            }
            GenericSkill[] slots = args.senderMaster.GetBody().GetComponents<GenericSkill>();
            foreach (GenericSkill slot in slots)
            {
                if (slot.cooldownOverride == 0)
                {
                    slot.cooldownOverride = 0.01f;
                }
                else
                {
                    slot.cooldownOverride = 0;
                }
            }
        }


        [ConCommand(commandName = "set_skill", flags = ConVarFlags.ExecuteOnServer, helpText = "Switch Skills of current survivor Shorthand")]
        public static void CC_Skill(ConCommandArgs args)
        {
            if (!cheatsEnabled)
            {
                Debug.Log("WolfoLibrary commands are only available with DebugToolkit installed");
                return;
            }
            if (!args.senderMaster)
            {
                return;
            }
            if (!args.senderMaster.GetBody())
            {
                return;
            }
            if (!NetworkServer.active)
            {
                return;
            }
            BodyIndex argBodyIndex = args.senderMaster.GetBody().bodyIndex;
            int argInt = args.GetArgInt(0);
            int argInt2 = args.GetArgInt(1);
            UserProfile userProfile = args.GetSenderLocalUser().userProfile;
            Loadout loadout = new Loadout();
            userProfile.loadout.Copy(loadout);
            loadout.bodyLoadoutManager.SetSkillVariant(argBodyIndex, argInt, (uint)argInt2);
            userProfile.SetLoadout(loadout);
            if (args.senderMaster)
            {
                args.senderMaster.SetLoadoutServer(loadout);
            }
            if (args.senderBody)
            {
                args.senderBody.SetLoadoutServer(loadout);
            }
        }


        [ConCommand(commandName = "invis", flags = ConVarFlags.None, helpText = "Turn off your model for screenshots")]
        [ConCommand(commandName = "model", flags = ConVarFlags.None, helpText = "Turn off your model for screenshots")]
        public static void CC_TurnOffModel(ConCommandArgs args)
        {
            if (!cheatsEnabled)
            {
                Debug.Log("WolfoLibrary commands are only available with DebugToolkit installed");
                return;
            }
            if (!args.senderMaster)
            {
                Log.log.LogMessage("No Master");
                return;
            }
            if (!args.senderMaster.GetBody())
            {
                Log.log.LogMessage("No Body");
                return;
            }
            GameObject mdl = args.senderMaster.GetBody().GetComponent<ModelLocator>().modelTransform.gameObject;
            mdl.SetActive(!mdl.activeSelf);

        }

        [ConCommand(commandName = "hud", flags = ConVarFlags.None, helpText = "Enable/disable the HUD")]
        [ConCommand(commandName = "ui", flags = ConVarFlags.None, helpText = "Enable/disable the HUD")]
        public static void CC_ToggleHUD(ConCommandArgs args)
        {
            if (!cheatsEnabled)
            {
                Debug.Log("WolfoLibrary commands are only available with DebugToolkit installed");
                return;
            }
            HUD.cvHudEnable.SetBool(!HUD.cvHudEnable.value);
        }

        [ConCommand(commandName = "buddha_enemy", flags = ConVarFlags.ExecuteOnServer, helpText = "Buddha for all enemies.")]
        public static void CCGodEnemy(ConCommandArgs args)
        {
            if (!cheatsEnabled)
            {
                Debug.Log("WolfoLibrary commands are only available with DebugToolkit installed");
                return;
            }
            foreach (CharacterBody body in CharacterBody.instancesList)
            {
                if (body.teamComponent && body.teamComponent.teamIndex == TeamIndex.Monster)
                {
                    body.bodyFlags |= CharacterBody.BodyFlags.Buddha;
                }
            }
        }

        [ConCommand(commandName = "test_damage", flags = ConVarFlags.ExecuteOnServer, helpText = "Sets damage for testing.")]
        public static void CC_Damage(ConCommandArgs args)
        {
            if (!cheatsEnabled)
            {
                Debug.Log("WolfoLibrary commands are only available with DebugToolkit installed");
                return;
            }
            if (!args.senderMaster)
            {
                return;
            }
            if (!args.senderMaster.GetBody())
            {
                Log.log.LogMessage("No Body");
                return;
            }
            float newDamage = (float)Convert.ToInt16(args[0]);
            args.senderMaster.GetBody().baseDamage = newDamage;
            args.senderMaster.GetBody().levelDamage = 0;
            args.senderMaster.GetBody().damage = newDamage;

        }

        [ConCommand(commandName = "test_health", flags = ConVarFlags.ExecuteOnServer, helpText = "Sets health and removes regen, for testing.")]
        public static void CC_SetHP(ConCommandArgs args)
        {
            if (!cheatsEnabled)
            {
                Debug.Log("WolfoLibrary commands are only available with DebugToolkit installed");
                return;
            }
            if (!args.senderMaster)
            {
                return;
            }
            if (!args.senderMaster.GetBody())
            {
                Log.log.LogMessage("No Body");
                return;
            }
            float newDamage = (float)Convert.ToInt16(args[0]);
            var body = args.senderMaster.GetBody();
            body.baseMaxHealth = newDamage;
            body.levelMaxHealth = 0;
            body.maxHealth = newDamage;
            body.baseRegen = 0;
            body.levelRegen = 0;
            body.regen = 0;

            body.healthComponent.health = body.maxHealth;
        }


        [ConCommand(commandName = "toggle_voidfiend", flags = ConVarFlags.ExecuteOnServer, helpText = "Void Fiend no longer gains corruption.")]
        public static void CCToggleVoidFiend(ConCommandArgs args)
        {
            if (!args.senderBody)
            {
                Debug.Log("No Body");
                return;
            }
            VoidSurvivorController voidFiend = args.senderBody.GetComponent<VoidSurvivorController>();
            if (!voidFiend)
            {
                Debug.Log("No Void Fiend");
                return;
            }
            voidFiend.corruptionPerCrit *= -1;
            voidFiend.corruptionForFullDamage *= -1;
            voidFiend.corruptionPerSecondOutOfCombat *= -1;
            voidFiend.corruptionPerSecondInCombat *= -1;
            voidFiend._corruption = 0;
            Debug.Log(voidFiend.corruptionPerCrit > 0 ? "Enabled" : "Disabled" + "Void Fiend Corruption");
        }

        [ConCommand(commandName = "lock_dlc", flags = (ConVarFlags.None), helpText = "Disables given DLC by number")]
        private static void CCToggleDLC(ConCommandArgs args)
        {
            int expansion = args.TryGetArgInt(0).GetValueOrDefault(0);
            expansion--;
            if (expansion == -1)
            {
                Debug.Log("Need expansion number");
                return;
            }
            if (disabledDefs == null)
            {
                disabledDefs = new List<EntitlementDef>();
            }
            var expand = EntitlementCatalog.GetEntitlementDef((EntitlementIndex)expansion);

            if (disabledDefs.Contains(expand))
            {
                disabledDefs.Remove(expand);
                Debug.Log("Reallowing" + Language.GetString(expand.nameToken));
            }
            else
            {
                disabledDefs.Add(expand);
                Debug.Log("Disabling" + Language.GetString(expand.nameToken));
            }
            EntitlementManager.CCEntitlementForceRefresh(args);
        }

        [ConCommand(commandName = "purchase_all", flags = (ConVarFlags.None), helpText = "Purchase everything on the map")]
        private static void CCPurchaseAll(ConCommandArgs args)
        {
            if (!cheatsEnabled)
            {
                Debug.Log("WolfoLibrary commands are only available with DebugToolkit installed");
                return;
            }
            Interactor me = args.senderBody.GetComponent<Interactor>();
            foreach (PurchaseInteraction purchaseInteraction in InstanceTracker.GetInstancesList<PurchaseInteraction>())
            {
                purchaseInteraction.OnInteractionBegin(me);
            }
           
        }

        [ConCommand(commandName = "simu_softlock", flags = ConVarFlags.SenderMustBeServer, helpText = "Attempts to end current wave or otherwise spawn a portal")]
        public static void CCSimuSoftlock(ConCommandArgs args)
        {
            if (!cheatsEnabled)
            {
                Debug.Log("WolfoLibrary commands are only available with DebugToolkit installed");
                return;
            }

            if (!Run.instance)
            {
                Debug.LogWarning("No Run");
            }
            ;
            if (Run.instance is not InfiniteTowerRun)
            {
                Debug.LogWarning("No Simu Run");
            }
            ;

            InfiniteTowerRun run = (InfiniteTowerRun)Run.instance;
            try
            {
                if (run.waveController)
                {
                    run.waveController.OnAllEnemiesDefeatedServer();
                    run.waveController.ForceFinish();
                }
                else
                {
                    run.OnWaveAllEnemiesDefeatedServer(null);
                    run.CleanUpCurrentWave();
                    if (run.waveInstance)
                    {
                        GameObject.Destroy(run.waveInstance);
                    }
                    if (run.IsStageTransitionWave())
                    {
                    }
                    else
                    {
                        run.BeginNextWave();

                    }
                }
                if (run.safeWardController)
                {
                    if (run.safeWardController.wardStateMachine.state is not EntityStates.InfiniteTowerSafeWard.Active)
                    {
                        run.safeWardController.wardStateMachine.SetState(new EntityStates.InfiniteTowerSafeWard.Active());
                    }

                }
            }
            catch (System.Exception e)
            {
                run.PickNextStageSceneFromCurrentSceneDestinations();
                DirectorCore.instance.TrySpawnObject(new DirectorSpawnRequest(run.stageTransitionPortalCard, new DirectorPlacementRule
                {
                    minDistance = 0f,
                    maxDistance = run.stageTransitionPortalMaxDistance,
                    placementMode = DirectorPlacementRule.PlacementMode.Approximate,
                    position = run.safeWardController.transform.position,
                    spawnOnTarget = run.safeWardController.transform
                }, run.safeWardRng));
                Chat.AddMessage(new Chat.SimpleChatMessage
                {
                    baseToken = run.stageTransitionChatToken
                });
                if (run.safeWardController)
                {
                    run.safeWardController.WaitForPortal();
                }
                Debug.LogWarning(e.ToString());
            }
            Debug.LogWarning("Report any errors");
        }


        [ConCommand(commandName = "all_items", flags = ConVarFlags.ExecuteOnServer, helpText = "Give every single item of {TierIndex} {amount}.")]
        public static void CCAllItems(ConCommandArgs args)
        {
            if (!cheatsEnabled)
            {
                Debug.Log("WolfoLibrary commands are only available with DebugToolkit installed");
                return;
            }
            int tierInt = args.TryGetArgInt(0).GetValueOrDefault(-1);
            int amount = args.TryGetArgInt(1).GetValueOrDefault(1);
            ItemTier tier = (ItemTier)tierInt;
            if (tierInt == -1)
            {
                Debug.Log("Needs Tier ID");
                return;
            }
            if (!args.senderMaster)
            {
                return;
            }
            if (!NetworkServer.active)
            {
                return;
            }
            for (int i = 0; i < ItemCatalog.itemCount; i++)
            {
                ItemDef def = ItemCatalog.allItemDefs[i];
                if (def.tier == tier)
                {
                    args.senderMaster.inventory.GiveItemPermanent((ItemIndex)i, amount);
                }
            }
        }

        [ConCommand(commandName = "all_buffs_test", flags = ConVarFlags.ExecuteOnServer, helpText = "Give every buff.")]
        public static void CCALLBuffs(ConCommandArgs args)
        {
            if (!cheatsEnabled)
            {
                Debug.Log("WolfoLibrary commands are only available with DebugToolkit installed");
                return;
            }

            if (!args.senderBody)
            {
                return;
            }
            if (!NetworkServer.active)
            {
                return;
            }
            CharacterBody body = args.senderBody;
            for (int i = 0; i < BuffCatalog.buffCount; i++)
            {
                args.senderBody.AddBuff((BuffIndex)i);
            }


        }

    }

}
