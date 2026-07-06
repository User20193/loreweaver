using System;
using System.Reflection;
using HarmonyLib;
using Verse;

namespace Loreweaver
{
    [StaticConstructorOnStartup]
    public static class Loreweaver
    {
        static Loreweaver()
        {
            var harmony = new Harmony("Loreweaver.AI.Mod");
            harmony.PatchAll(Assembly.GetExecutingAssembly());

            Log.Message("[Loreweaver] Initialized successfully. The Weaver is watching...");
        }
    }

    // A simple test patch to demonstrate Harmony working
    [HarmonyPatch(typeof(Verse.Game), "InitNewGame")]
    public static class Game_InitNewGame_Patch
    {
        [HarmonyPostfix]
        public static void Postfix()
        {
            Log.Message("[Loreweaver] A new story begins. Initializing AI components...");
        }
    }
}
