using HarmonyLib;
using UnityEngine;

namespace Morphine_Menu.Core.Patches;

[HarmonyPatch(typeof(VRRig), "Awake")]
public class VRRigAwakePatch
{
	public static bool Prefix(VRRig __instance)
	{
		return ((Object)((Component)__instance).gameObject).name != "Local Gorilla Player(Clone)";
	}
}
