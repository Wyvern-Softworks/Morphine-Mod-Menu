using HarmonyLib;

namespace Morphine_Menu.Core.Modules.Safety;

[HarmonyPatch(typeof(AprilFools), "GenerateSmoothTarget")]
internal class AntiAprilFoolsScalePatch
{
	private static bool Prefix(ref float __result)
	{
		if (AntiAprilFools.bool_0)
		{
			__result = 1f;
			return false;
		}
		return true;
	}
}
