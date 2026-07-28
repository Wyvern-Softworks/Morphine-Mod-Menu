using HarmonyLib;

namespace Morphine_Menu.Core.Modules.Safety;

[HarmonyPatch(typeof(GorillaGuardianManager), "LaunchPlayer")]
internal class AntiGuardianLaunchPatch
{
	private static bool Prefix()
	{
		if (AntiGuardian.bool_0)
		{
			return false;
		}
		return true;
	}
}
