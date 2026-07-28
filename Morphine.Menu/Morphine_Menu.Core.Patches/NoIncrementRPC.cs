using System;
using HarmonyLib;

namespace Morphine_Menu.Core.Patches;

[HarmonyPatch(typeof(VRRig), "IncrementRPC", new Type[]
{
	typeof(PhotonMessageInfoWrapped),
	typeof(string)
})]
public class NoIncrementRPC
{
	private static bool Prefix(PhotonMessageInfoWrapped info, string sourceCall)
	{
		return false;
	}
}
