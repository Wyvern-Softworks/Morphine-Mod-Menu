using HarmonyLib;

namespace Morphine_Menu.Core.Patches;

[HarmonyPatch(typeof(VRRig), "OnDisable")]
public class VRRigDisablePatch
{
	public static bool Prefix(VRRig __instance)
	{
		return !__instance.isLocal;
	}
}
