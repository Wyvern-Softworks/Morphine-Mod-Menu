using HarmonyLib;
using Morphine_Menu.Core.Modules.Overpowered;
using Morphine_Menu.Core.Utilities;

namespace Morphine_Menu.Core.Patches;

[HarmonyPatch(typeof(GorillaIKMgr), "CopyOutput")]
public class GorillaIkCopyOutputPatch
{
	public static void Prefix()
	{
		if (GameUtilities.IsModEnabled(typeof(UpsideDownRigModule)) && UpsideDownRigModule.bool_0 && !(UpsideDownRigModule.gorillaIK_0 == null))
		{
			UpsideDownRigModule.gorillaIK_0.lerpBodyRot = UpsideDownRigModule.quaternion_0;
		}
	}
}
