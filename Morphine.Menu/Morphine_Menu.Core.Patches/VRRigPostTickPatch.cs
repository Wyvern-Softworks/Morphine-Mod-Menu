using HarmonyLib;
using UnityEngine;

namespace Morphine_Menu.Core.Patches;

[HarmonyPatch(typeof(VRRig), "PostTick")]
public class VRRigPostTickPatch
{
	public static bool Prefix(VRRig __instance)
	{
		if (__instance.isLocal)
		{
			return ((Behaviour)__instance).enabled;
		}
		return true;
	}
}
