using HarmonyLib;

namespace Morphine_Menu.Core.Patches;

[HarmonyPatch(typeof(GorillaGameManager), "ForceStopGame_DisconnectAndDestroy")]
public class NoQuitOnBan
{
	private static bool Prefix()
	{
		return false;
	}
}
