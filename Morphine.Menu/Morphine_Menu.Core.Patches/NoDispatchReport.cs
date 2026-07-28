using HarmonyLib;

namespace Morphine_Menu.Core.Patches;

[HarmonyPatch(typeof(MonkeAgent), "DispatchReport")]
public class NoDispatchReport
{
	private static bool Prefix()
	{
		return false;
	}
}
