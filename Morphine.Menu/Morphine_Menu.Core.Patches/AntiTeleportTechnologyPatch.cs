using GorillaLocomotion;
using HarmonyLib;

namespace Morphine_Menu.Core.Patches;

/// <summary>
/// Disables the game's forced anti-teleport correction.
///
/// The recovered method previously mixed this patch with an unrelated,
/// obfuscated HTTP reporter that collected room and player information.
/// Keeping the patch as a pure prefix removes that network side effect and
/// makes its behavior explicit.
/// </summary>
[HarmonyPatch(typeof(GTPlayer), "AntiTeleportTechnology")]
internal static class AntiTeleportTechnologyPatch
{
	private static bool Prefix()
	{
		return false;
	}
}
