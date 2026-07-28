using HarmonyLib;

namespace Morphine_Menu.Core.Patches;

[HarmonyPatch(typeof(MonkeAgent), "ShouldDisconnectFromRoom")]
public class NoShouldDisconnectFromRoom
{
	private static bool Prefix()
	{
		return false;
	}
}
