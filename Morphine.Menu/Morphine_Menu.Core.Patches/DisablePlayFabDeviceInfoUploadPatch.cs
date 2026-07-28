using HarmonyLib;
using PlayFab.Internal;

namespace Morphine_Menu.Core.Patches;

[HarmonyPatch(typeof(PlayFabDeviceUtil), "SendDeviceInfoToPlayFab")]
public class DisablePlayFabDeviceInfoUploadPatch
{
	private static bool Prefix()
	{
		return false;
	}
}
