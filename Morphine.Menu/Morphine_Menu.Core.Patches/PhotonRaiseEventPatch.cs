using System;
using ExitGames.Client.Photon;
using HarmonyLib;
using Photon.Realtime;

namespace Morphine_Menu.Core.Patches;

[HarmonyPatch(typeof(LoadBalancingClient), "OpRaiseEvent", new Type[]
{
	typeof(byte),
	typeof(object),
	typeof(RaiseEventOptions),
	typeof(SendOptions)
})]
public static class PhotonRaiseEventPatch
{
	public static bool bool_0;

	private static bool Prefix(byte eventCode, object customEventContent, RaiseEventOptions raiseEventOptions, SendOptions sendOptions)
	{
		if (bool_0 && eventCode != 67 && eventCode != 200 && eventCode != 206 && eventCode != 201 && eventCode != 50)
		{
			return false;
		}
		return true;
	}
}
