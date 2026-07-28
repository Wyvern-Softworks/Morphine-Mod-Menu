using HarmonyLib;
using PlayFab;

namespace Morphine_Menu.Core.Patches;

[HarmonyPatch(typeof(PlayFabClientInstanceAPI), "ReportDeviceInfo")]
public class DisablePlayFabInstanceDeviceInfoPatch
{
	private static bool Prefix()
	{
		return false;
	}
}
