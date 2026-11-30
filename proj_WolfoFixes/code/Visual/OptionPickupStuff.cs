using RoR2;
using UnityEngine;
using UnityEngine.AddressableAssets;


namespace WolfoFixes
{

    internal class OptionPickupStuff
    {
        public static void Start()
        {
            On.RoR2.PickupPickerController.SetOptionsInternal += OptionPickup_Fixes;

            PickupDisplay CommandCube = Addressables.LoadAssetAsync<GameObject>(key: "RoR2/Base/Command/CommandCube.prefab").WaitForCompletion().transform.GetChild(0).GetComponent<PickupDisplay>();
            var temp = CommandCube.hexParticleEffect;
            CommandCube.hexParticleEffect = CommandCube.cursedParticleEffect;
            CommandCube.cursedParticleEffect = temp;
        }

        private static void OptionPickup_Fixes(On.RoR2.PickupPickerController.orig_SetOptionsInternal orig, PickupPickerController self, PickupPickerController.Option[] newOptions)
        {
            orig(self, newOptions);
            PickupIndexNetworker index = self.GetComponent<PickupIndexNetworker>();
            if (index != null)
            {
                //Void Command Essence lacks particles.
                if (!self.name.StartsWith("Command"))
                {
                    //Fix Aur fragment not spinning on clients
                    if (self.transform.childCount == 0)
                    {
                        return;
                    }
                    PickupDisplay pickupDisplay = self.transform.GetChild(0).GetComponent<PickupDisplay>();
                    if (pickupDisplay)
                    {
                        pickupDisplay.pickupState = index.pickupState;
                        MeshRenderer mesh = self.GetComponentInChildren<MeshRenderer>();
                        if (mesh != null)
                        {
                            pickupDisplay.modelObject = mesh.gameObject;
                        }
                    }
                    Highlight highlight = self.GetComponent<Highlight>();
                    if (highlight != null)
                    {
                        highlight.pickupState = index.pickupState;
                        highlight.isOn = true;
                    }
                }

            }






        }



    }
}