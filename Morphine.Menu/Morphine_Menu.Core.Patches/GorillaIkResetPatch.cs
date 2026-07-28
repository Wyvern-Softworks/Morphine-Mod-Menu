using HarmonyLib;
using Morphine_Menu.Core.Modules.Overpowered;
using Morphine_Menu.Core.Utilities;
using UnityEngine;

namespace Morphine_Menu.Core.Patches;

[HarmonyPatch(typeof(GorillaIK), "ResetIKData")]
public class GorillaIkResetPatch
{
	public static bool Prefix(GorillaIK __instance)
	{
		if (!GameUtilities.IsModEnabled(typeof(UpsideDownRigModule)))
		{
			return true;
		}
		if (UpsideDownRigModule.bool_0)
		{
			Object obj = UpsideDownRigModule.gorillaIK_0;
			if (__instance == obj)
			{
				return false;
			}
		}
		return true;
	}
}
