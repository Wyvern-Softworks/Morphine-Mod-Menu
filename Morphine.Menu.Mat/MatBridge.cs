using System;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

namespace Morphine_Menu_Mat;
public static class MatBridge
{
	private static bool customRpcContext;

	public static VRRig GetVRRigFor(Player player)
	{
		if (player == null || player.ActorNumber == -1 || GorillaGameManager.instance == null)
		{
			return null;
		}

		VRRig rig = GorillaGameManager.instance.FindPlayerVRRig(player);
		return rig != null && rig.isActiveAndEnabled ? rig : null;
	}

	public static VRRig GetLocalRigFor()
	{
		return GorillaTagger.Instance.offlineVRRig;
	}

	public static bool IsInfected(Player player)
	{
		if (player == null || NetworkSystem.Instance == null)
		{
			return false;
		}

		NetPlayer netPlayer = NetworkSystem.Instance.GetPlayer(player);
		GorillaTagManager tagManager = GorillaGameManager.instance as GorillaTagManager;
		return netPlayer != null && tagManager != null && tagManager.IsInfected(netPlayer);
	}

	public static bool GetCRPC()
	{
		return customRpcContext;
	}

	public static void SetCRPC(bool value)
	{
		customRpcContext = value;
	}

	public static bool ShouldSendRPC(string rpcName)
	{
		return !string.IsNullOrWhiteSpace(rpcName);
	}

	public static bool IsModEnabledFor(GameObject host, Type componentType)
	{
		if (host == null || componentType == null ||
			!typeof(Behaviour).IsAssignableFrom(componentType))
		{
			return false;
		}

		Behaviour component = host.GetComponent(componentType) as Behaviour;
		return component != null && component.isActiveAndEnabled;
	}

	public static bool IsModEnabledByName(GameObject host, string typeName)
	{
		if (host == null || string.IsNullOrWhiteSpace(typeName))
		{
			return false;
		}

		foreach (MonoBehaviour component in host.GetComponents<MonoBehaviour>())
		{
			if (component == null)
			{
				continue;
			}

			Type type = component.GetType();
			if ((string.Equals(type.Name, typeName, StringComparison.Ordinal) ||
				string.Equals(type.FullName, typeName, StringComparison.Ordinal)) &&
				component.isActiveAndEnabled)
			{
				return true;
			}
		}

		return false;
	}

	public static void SetSerializationRateFor(int rate)
	{
		if (rate > 0)
		{
			PhotonNetwork.SerializationRate = rate;
		}
	}
}
