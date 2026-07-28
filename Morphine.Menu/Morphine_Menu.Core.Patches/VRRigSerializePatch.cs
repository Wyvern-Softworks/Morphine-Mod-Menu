using HarmonyLib;
using Morphine_Menu.Core.Modules.Overpowered;
using Morphine_Menu.Core.Utilities;
using UnityEngine;

namespace Morphine_Menu.Core.Patches;

[HarmonyPatch(typeof(VRRig), "SerializeWriteShared")]
public class VRRigSerializePatch
{
	public static void Prefix(VRRig __instance)
	{
		if (GameUtilities.IsModEnabled(typeof(UpsideDownRigModule)) && UpsideDownRigModule.bool_0 && __instance.isOfflineVRRig)
		{
			if (__instance.myIk == null)
			{
				__instance.myIk = ((Component)__instance).GetComponent<GorillaIK>();
			}
			__instance.myIk.usingUpdatedIK = true;
			__instance.myIk.targetBodyRot = UpsideDownRigModule.quaternion_0;
		}
	}
}
