using System.Collections.Generic;
using HarmonyLib;
using Verse;
using UnityEngine;

namespace Loreweaver
{
    [HarmonyPatch(typeof(Pawn), "GetGizmos")]
    public static class Pawn_GetGizmos_Patch
    {
        [HarmonyPostfix]
        public static IEnumerable<Gizmo> Postfix(IEnumerable<Gizmo> values, Pawn __instance)
        {
            // Yield original gizmos first
            foreach (var gizmo in values)
            {
                yield return gizmo;
            }

            // Only add our gizmo if it's a colonist we control
            if (__instance.IsColonistPlayerControlled)
            {
                var comp = __instance.Map?.GetComponent<DirectControlComponent>();
                if (comp != null)
                {
                    bool isPossessed = comp.PossessedPawn == __instance;

                    yield return new Command_Action
                    {
                        defaultLabel = isPossessed ? "Unpossess" : "Possess",
                        defaultDesc = isPossessed ? "Release direct control." : "Take direct WASD control of this colonist.",
                        icon = RimWorld.TexCommand.Draft, // Using built-in draft texture as placeholder
                        action = () =>
                        {
                            if (isPossessed)
                            {
                                comp.Unpossess();
                            }
                            else
                            {
                                comp.Possess(__instance);
                            }
                        }
                    };
                }
            }
        }
    }
}
