using HarmonyLib;

namespace Morphine_Menu.Core.Patches;

[HarmonyPatch(typeof(MonkeAgent), "IncrementRPCCallLocal")]
public class NoIncrementRPCCallLocal
{
	private static bool Prefix(PhotonMessageInfoWrapped infoWrapped, string rpcFunction)
	{
		return false;
	}
}
