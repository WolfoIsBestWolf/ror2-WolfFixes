using RoR2;
using UnityEngine;
using RoR2.ContentManagement;
using UnityEngine.AddressableAssets;

namespace WolfoFixes
{
    internal class SkinFixes
    {
        public static void Start()
        {
            On.RoR2.CharacterModel.IsAurelioniteAffix += DontRemoveGildedVisualsOnDeath;

            Addressables.LoadAssetAsync<SkinDef>(key: "RoR2/DLC4/CommandoUmbras/skinCommandoUmbraSilly.asset").WaitForCompletion().skinDefParamsAddress = new AssetReferenceT<SkinDefParams>("ddea2911124f91848843b8ed44eb5b66");
            Addressables.LoadAssetAsync<SkinDef>(key: "RoR2/DLC4/CommandoUmbras/skinCommandoUmbraMonarch.asset").WaitForCompletion().skinDefParamsAddress = new AssetReferenceT<SkinDefParams>("46385ce7b3002e44d8e6459312657919");
        }

        private static bool DontRemoveGildedVisualsOnDeath(On.RoR2.CharacterModel.orig_IsAurelioniteAffix orig, CharacterModel self)
        {
            if (self.myEliteIndex == DLC2Content.Elites.Aurelionite.eliteIndex)
            {
                return true;
            }
            return orig(self);
        }

    }

}