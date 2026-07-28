using HarmonyLib;

namespace Morphine_Menu.Core.Modules.Safety;

[HarmonyPatch(typeof(VRRig), "GrabbedByPlayer")]
internal class AntiGuardianGrabPatch
{
	private static bool Prefix(VRRig __instance)
	{
		if (AntiGuardian.bool_0 && __instance.isOfflineVRRig)
		{
			return false;
		}
		return true;
	}
}
