using HarmonyLib;
using PlayFab;

namespace Morphine_Menu.Core.Patches;

[HarmonyPatch(typeof(PlayFabClientAPI), "ReportDeviceInfo")]
public class DisablePlayFabStaticDeviceInfoPatch
{
	private static bool Prefix()
	{
		return false;
	}
}
