using TaleWorlds.MountAndBlade;
using TaleWorlds.CampaignSystem;
using HarmonyLib;

namespace IKnowEveryone
{
    public class MySubModule : MBSubModuleBase
    {
        protected override void OnSubModuleLoad()
        {
            base.OnSubModuleLoad();

            
            Harmony harmony = new Harmony("com.rypekgrief.iknoweveryone");
            harmony.PatchAll();
        }
    }

    [HarmonyPatch(typeof(Hero), "IsKnownToPlayer", MethodType.Getter)]
    public class HeroIsKnownPatch
    {
        public static void Postfix(ref bool __result)
        {
            __result = true;
        }
    }
}