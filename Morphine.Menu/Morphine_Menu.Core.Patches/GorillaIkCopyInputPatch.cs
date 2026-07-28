using HarmonyLib;
using Morphine_Menu.Core.Modules.Overpowered;
using Morphine_Menu.Core.Utilities;
using UnityEngine;

namespace Morphine_Menu.Core.Patches;

[HarmonyPatch(typeof(GorillaIKMgr), "CopyInput")]
public class GorillaIkCopyInputPatch
{
	public static void Prefix()
	{
		if (!GameUtilities.IsModEnabled(typeof(UpsideDownRigModule)) || !UpsideDownRigModule.bool_0)
		{
			return;
		}
		Object obj = UpsideDownRigModule.gorillaIK_0;
		if (!(obj == null))
		{
			UpsideDownRigModule.gorillaIK_0.targetBodyRot = UpsideDownRigModule.quaternion_0;
			UpsideDownRigModule.gorillaIK_0.lerpBodyRot = UpsideDownRigModule.quaternion_0;
			obj = UpsideDownRigModule.gorillaIK_0.projectedBodyRotation;
			if (obj != null)
			{
				UpsideDownRigModule.gorillaIK_0.projectedBodyRotation.localRotation = UpsideDownRigModule.quaternion_0;
			}
		}
	}
}
