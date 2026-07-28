using HarmonyLib;

namespace Morphine_Menu.Core.Patches;

[HarmonyPatch(typeof(GorillaGameManager), "ValidGameMode")]
public static class ValidGameModePatch
{
	public static bool bool_0;

	public static void Postfix(GorillaGameManager __instance, ref bool __result)
	{
		if (bool_0)
		{
			__result = true;
		}
	}
}
