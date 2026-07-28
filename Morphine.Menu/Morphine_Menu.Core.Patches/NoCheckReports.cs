using HarmonyLib;

namespace Morphine_Menu.Core.Patches;

[HarmonyPatch(typeof(MonkeAgent), "CheckReports")]
public class NoCheckReports
{
	private static bool Prefix()
	{
		return false;
	}
}
