using HarmonyLib;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.Safety;

[HarmonyPatch(typeof(AprilFoolsGravityFX), "Start")]
internal class AntiAprilFoolsGravityPatch
{
	private static bool Prefix(AprilFoolsGravityFX __instance)
	{
		if (AntiAprilFools.bool_0)
		{
			Object.Destroy(__instance);
			return false;
		}
		return true;
	}
}
