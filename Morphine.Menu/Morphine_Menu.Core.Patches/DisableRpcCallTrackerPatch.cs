using HarmonyLib;

namespace Morphine_Menu.Core.Patches;

[HarmonyPatch(typeof(MonkeAgent), "GetRPCCallTracker")]
public class DisableRpcCallTrackerPatch
{
	private static bool Prefix()
	{
		return false;
	}
}
