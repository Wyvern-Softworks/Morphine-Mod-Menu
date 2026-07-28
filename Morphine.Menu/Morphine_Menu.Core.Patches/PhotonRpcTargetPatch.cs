using System;
using HarmonyLib;
using Morphine_Menu.Core.Networking;
using Morphine_Menu_Mat;
using Photon.Pun;

namespace Morphine_Menu.Core.Patches;

[HarmonyPatch(typeof(PhotonView), "RPC", new Type[]
{
	typeof(string),
	typeof(RpcTarget),
	typeof(object[])
})]
public static class PhotonRpcTargetPatch
{
	private static bool Prefix(string methodName, RpcTarget target, object[] parameters)
	{
		if (MatBridge.GetCRPC())
		{
			return false;
		}
		RpcNameFilter.IsGameEntityRpc(methodName);
		return true;
	}
}
