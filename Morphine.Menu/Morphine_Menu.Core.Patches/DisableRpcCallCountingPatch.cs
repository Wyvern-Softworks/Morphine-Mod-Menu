using System;
using HarmonyLib;
using Photon.Pun;

namespace Morphine_Menu.Core.Patches;

[HarmonyPatch(typeof(MonkeAgent), "IncrementRPCCall", new Type[]
{
	typeof(PhotonMessageInfo),
	typeof(string)
})]
public class DisableRpcCallCountingPatch
{
	private static bool Prefix(PhotonMessageInfo info, string callingMethod = "")
	{
		return false;
	}
}
