using HarmonyLib;
using PlayFab.Internal;

namespace Morphine_Menu.Core.Patches;

[HarmonyPatch(typeof(PlayFabDeviceUtil), "GetAdvertIdFromUnity")]
public class DisablePlayFabAdvertisingIdPatch
{
	private static bool Prefix()
	{
		return false;
	}
}
