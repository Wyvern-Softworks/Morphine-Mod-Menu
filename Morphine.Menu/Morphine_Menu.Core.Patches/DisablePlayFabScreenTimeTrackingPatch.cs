using HarmonyLib;
using PlayFab.Internal;

namespace Morphine_Menu.Core.Patches;

[HarmonyPatch(typeof(PlayFabHttp), "InitializeScreenTimeTracker")]
public class DisablePlayFabScreenTimeTrackingPatch
{
	private static bool Prefix()
	{
		return false;
	}
}
