using HarmonyLib;

namespace Morphine_Menu.Core.Patches;

[HarmonyPatch(typeof(GorillaNetworkPublicTestsJoin), "GracePeriod")]
public class DisablePublicTestJoinGracePeriodPatch
{
	private static bool Prefix()
	{
		return false;
	}
}
