using HarmonyLib;

namespace Morphine_Menu.Core.Patches;

[HarmonyPatch(typeof(MonkeAgent), "QuitDelay", MethodType.Enumerator)]
public class NoQuitDelay
{
	private static bool Prefix()
	{
		return false;
	}
}
