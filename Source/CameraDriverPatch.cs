using HarmonyLib;
using Verse;
using UnityEngine;

namespace Loreweaver
{
    [HarmonyPatch(typeof(CameraDriver), "Update")]
    public static class CameraDriver_Update_Patch
    {
        [HarmonyPostfix]
        public static void Postfix(CameraDriver __instance)
        {
            if (Find.CurrentMap == null) return;

            var comp = Find.CurrentMap.GetComponent<DirectControlComponent>();
            if (comp != null && comp.PossessedPawn != null && !comp.PossessedPawn.Dead)
            {
                // Lock the camera's root position exactly to the pawn's draw position
                // We use DrawPos instead of Position to account for the smooth graphical tweening
                Vector3 pawnPos = comp.PossessedPawn.DrawPos;

                // If direct field access fails, we can just use the public method every frame
                // It's smooth enough inside Update()
                __instance.JumpToCurrentMapLoc(pawnPos);
            }
        }
    }
}
