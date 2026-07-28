using HarmonyLib;
using PlayFab;

namespace Morphine_Menu.Core.Patches;

[HarmonyPatch(typeof(PlayFabClientAPI), "AttributeInstall")]
public class DisablePlayFabInstallAttributionPatch
{
	private static bool Prefix()
	{
		return false;
	}
}
