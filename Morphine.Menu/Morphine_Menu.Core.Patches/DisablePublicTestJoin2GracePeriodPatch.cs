using HarmonyLib;

namespace Morphine_Menu.Core.Patches;

[HarmonyPatch(typeof(GorillaNetworkPublicTestJoin2), "GracePeriod")]
public class DisablePublicTestJoin2GracePeriodPatch
{
	private static bool Prefix()
	{
		return false;
	}
}
