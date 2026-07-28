using HarmonyLib;
using UnityEngine;

namespace Morphine_Menu.Core.Patches;

[HarmonyPatch(typeof(VRRig), "IsPositionInRange")]
public class VRRigPositionRangePatch
{
	public static bool bool_0;

	public static void Postfix(VRRig __instance, ref bool __result, Vector3 position, float range)
	{
		__result = true;
	}
}
