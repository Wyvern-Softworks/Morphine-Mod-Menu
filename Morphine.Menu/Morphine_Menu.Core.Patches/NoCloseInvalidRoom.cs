using HarmonyLib;

namespace Morphine_Menu.Core.Patches;

[HarmonyPatch(typeof(MonkeAgent), "CloseInvalidRoom")]
public class NoCloseInvalidRoom
{
	private static bool Prefix()
	{
		return false;
	}
}
