using MonoMod.Cil;
using RoR2;
using RoR2.CharacterSpeech;
using UnityEngine;
using UnityEngine.AddressableAssets;
using System.Xml.Linq;
using RoR2.Stats;
using System.Collections.Generic;
using System.Linq;

namespace WolfoFixes
{

    internal class TextFixes
    {

        public static void Start()
        {
            LegacyResourcesAPI.Load<GameObject>("Prefabs/CharacterBodies/LunarExploderBody").GetComponent<CharacterBody>().subtitleNameToken = "LUNAREXPLODER_BODY_SUBTITLE";
            LegacyResourcesAPI.Load<GameObject>("Prefabs/CharacterBodies/AssassinBody").GetComponent<CharacterBody>().baseNameToken = ""; //He is not ENGI_BODY

            //Fix False Son saying PlayerKilled line instead of Death line.
            GameObject FalseSonBossFinalPhaseSpeechController = Addressables.LoadAssetAsync<GameObject>(key: "1d9905c8d70993e4f83872c3d07d89d4").WaitForCompletion();
            SimpleCombatSpeechDriver speech = FalseSonBossFinalPhaseSpeechController.GetComponent<SimpleCombatSpeechDriver>();
            speech.speechCategories[2].speechInfos = new SimpleCombatSpeechDriver.SpeechInfo[]
            {
                new SimpleCombatSpeechDriver.SpeechInfo
                {
                    nameToken = "FALSESONBOSS_DEATH_1", weight = 10
                },
                new SimpleCombatSpeechDriver.SpeechInfo
                {
                    nameToken = "FALSESONBOSS_DEATH_2", weight = 10
                },
                new SimpleCombatSpeechDriver.SpeechInfo
                {
                    nameToken = "FALSESONBOSS_DEATH_3", weight = 10
                },
                new SimpleCombatSpeechDriver.SpeechInfo
                {
                    nameToken = "FALSESONBOSS_DEATH_4", weight = 10
                },
                new SimpleCombatSpeechDriver.SpeechInfo
                {
                    nameToken = "FALSESONBOSS_DEATH_5", weight = 10
                },
                new SimpleCombatSpeechDriver.SpeechInfo
                {
                    nameToken = "FALSESONBOSS_DEATH_6", weight = 10
                }
            };

            On.RoR2.ClassicStageInfo.BroadcastFamilySelection += NoFamilyAnnouncementOnDissonance;
            IL.RoR2.BossGroup.UpdateObservations += BossSubtitleMissingSpace;

            On.RoR2.UI.ChatBox.OnEnable += FixChatScrollUpOnRespawn;

            On.RoR2.Stats.StatSheet.ToXml += RunReport_WriteUnlockables;
            On.RoR2.Stats.StatSheet.FromXml += RunReport_ReadUnlockables;


        }

        private static bool RunReport_ReadUnlockables(On.RoR2.Stats.StatSheet.orig_FromXml orig, System.Xml.Linq.XElement element, ref RoR2.Stats.StatSheet statSheet)
        {
            var temp = orig(element, ref statSheet);
            XElement xelement = element.Element("unlockables");
            if (xelement == null)
            {
                return temp;
            }
            List<UnlockableIndex> unlockables = new List<UnlockableIndex>();

            foreach(XElement x in xelement.Elements())
            {
                Debug.Log(x.Name.LocalName);
                UnlockableDef def = UnlockableCatalog.GetUnlockableDef(x.Name.LocalName);
                if (def && def.index != UnlockableIndex.None)
                {
                    unlockables.Add(def.index);
                }
            }
            statSheet.unlockables = unlockables.ToArray();
            return true;
        }

        private static void RunReport_WriteUnlockables(On.RoR2.Stats.StatSheet.orig_ToXml orig, System.Xml.Linq.XElement element, RoR2.Stats.StatSheet statSheet)
        {
            orig(element, statSheet);
            XElement xelement = new XElement("unlockables");
            element.Add(xelement);
            UnlockableIndex[] array = statSheet.unlockables;
            for (int i = 0; i < array.Length; i++)
            {
                UnlockableDef def = UnlockableCatalog.GetUnlockableDef(array[i]);
                if (def)
                {
                    xelement.Add(new XElement(def.cachedName, 0));
                }
            }
        }

        private static void FixChatScrollUpOnRespawn(On.RoR2.UI.ChatBox.orig_OnEnable orig, RoR2.UI.ChatBox self)
        {
            orig(self);
            self.Invoke("ScrollToBottom", 0.025f);
        }

        private static void BossSubtitleMissingSpace(MonoMod.Cil.ILContext il)
        {
            ILCursor c = new ILCursor(il);
            if (c.TryGotoNext(MoveType.Before,
            x => x.MatchLdstr("<sprite name=\"CloudRight\" tint=1>")))
            {
                c.Next.Operand = " <sprite name=\"CloudRight\" tint=1>";
            }
            else
            {
                WolfFixes.log.LogError("IL Failed : BossSubtitleMissingSpace");
            }
        }

        private static System.Collections.IEnumerator NoFamilyAnnouncementOnDissonance(On.RoR2.ClassicStageInfo.orig_BroadcastFamilySelection orig, ClassicStageInfo self, string familySelectionChatString)
        {
            if (RunArtifactManager.instance && RunArtifactManager.instance.IsArtifactEnabled(RoR2Content.Artifacts.MixEnemy))
            {
                familySelectionChatString = string.Empty;
            }
            return orig(self, familySelectionChatString);
        }




    }

}
