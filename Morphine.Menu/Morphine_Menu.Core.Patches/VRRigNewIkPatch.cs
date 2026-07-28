using HarmonyLib;
using Morphine_Menu.Core.Modules.Overpowered;
using Morphine_Menu.Core.Utilities;

namespace Morphine_Menu.Core.Patches;

[HarmonyPatch(typeof(VRRig), "ShouldUseNewIKMethod")]
public class VRRigNewIkPatch
{
	public static bool Prefix(VRRig __instance, ref bool __result)
	{
		if (!GameUtilities.IsModEnabled(typeof(UpsideDownRigModule)))
		{
			return true;
		}
		if (UpsideDownRigModule.bool_0 && __instance.isOfflineVRRig)
		{
			__result = true;
			return false;
		}
		return true;
	}
}
