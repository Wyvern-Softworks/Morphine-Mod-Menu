using System;
using HarmonyLib;
using Morphine_Menu.Core.Networking;
using Morphine_Menu_Mat;
using Photon.Pun;
using Photon.Realtime;

namespace Morphine_Menu.Core.Patches;

[HarmonyPatch(typeof(PhotonView), "RpcSecure", new Type[]
{
	typeof(string),
	typeof(Player),
	typeof(bool),
	typeof(object[])
})]
public static class PhotonSecureRpcPlayerPatch
{
	private static bool Prefix(string methodName, Player targetPlayer, bool encrypt, object[] parameters)
	{
		if (MatBridge.GetCRPC())
		{
			return false;
		}
		RpcNameFilter.IsGameEntityRpc(methodName);
		return true;
	}
}
