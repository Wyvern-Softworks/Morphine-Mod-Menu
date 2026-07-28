using HarmonyLib;
using Morphine_Menu.Core.Modules.Overpowered;
using Morphine_Menu.Core.Utilities;

namespace Morphine_Menu.Core.Patches;

[HarmonyPatch(typeof(OVRManager), "systemHeadsetType", MethodType.Getter)]
public class OvrHeadsetTypePatch
{
	public static bool Prefix(ref OVRManager.SystemHeadsetType __result)
	{
		if (!GameUtilities.IsModEnabled(typeof(UpsideDownRigModule)))
		{
			return true;
		}
		__result = OVRManager.SystemHeadsetType.Meta_Link_Quest_3;
		return false;
	}
}
