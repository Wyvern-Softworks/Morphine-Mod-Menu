using HarmonyLib;

namespace Morphine_Menu.Core.Modules.Safety;

[HarmonyPatch(typeof(ForceVolume), "OnTriggerStay")]
internal class AntiForceVolumePatch
{
	private static bool Prefix()
	{
		if (AntiForce.bool_0)
		{
			return false;
		}
		return true;
	}
}
