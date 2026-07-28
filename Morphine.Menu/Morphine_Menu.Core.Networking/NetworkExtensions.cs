using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

namespace Morphine_Menu.Core.Networking;

public static class NetworkExtensions
{
	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003Ec_0 = new _003C_003Ec();

		internal bool method_0(Player player_0)
		{
			return player_0 != PhotonNetwork.LocalPlayer;
		}
	}

	public static VRRig GetLocalRig()
	{
		return GorillaTagger.Instance.offlineVRRig;
	}

	public static VRRig GetVRRig(NetPlayer netPlayer_0)
	{
		try
		{
			if (netPlayer_0 != null)
			{
				return GorillaGameManager.instance.FindPlayerVRRig(netPlayer_0);
			}
		}
		catch
		{
		}
		return null;
	}

	public static VRRig GetVRRig(Player player_0)
	{
		if (player_0 != null && player_0.ActorNumber != -1)
		{
			UnityEngine.Object obj = GorillaGameManager.instance;
			if (obj != null)
			{
				VRRig vRRig = GorillaGameManager.instance.FindPlayerVRRig(player_0);
				obj = vRRig;
				if (obj != null && ((Behaviour)vRRig).isActiveAndEnabled)
				{
					return vRRig;
				}
			}
		}
		return null;
	}

	public static Player GetPhotonPlayer(VRRig vrrig_0)
	{
		return ((NetworkView)Traverse.Create((object)vrrig_0).Field("netView").GetValue()).GetView.Owner;
	}

	public static PhotonView GetPhotonView(VRRig vrrig_0)
	{
		return ((NetworkView)Traverse.Create((object)vrrig_0).Field("netView").GetValue()).GetView;
	}

	public static NetworkView GetNetworkView(VRRig vrrig_0)
	{
		return (NetworkView)Traverse.Create((object)vrrig_0).Field("netView").GetValue();
	}

	public static NetworkView GetNetworkView(Player player_0)
	{
		return GetNetworkView(GetVRRig(player_0));
	}

	public static NetworkView GetNetworkView(PhotonView photonView_0)
	{
		return GetNetworkView(photonView_0?.Owner);
	}

	public static PhotonView GetPhotonView(NetworkView networkView_0)
	{
		return GetPhotonView(networkView_0.Owner);
	}

	public static PhotonView GetPhotonView(NetPlayer netPlayer_0)
	{
		VRRig vRRig = GetVRRig(netPlayer_0);
		if (vRRig != null)
		{
			return (PhotonView)Traverse.Create((object)vRRig).Field("photonView").GetValue();
		}
		NetworkSystem instance = NetworkSystem.Instance;
		if (netPlayer_0 == instance.LocalPlayer)
		{
			return GorillaTagger.Instance.myVRRig.GetView;
		}
		return null;
	}

	public static NetPlayer GetNetPlayer(Player player_0)
	{
		return NetworkSystem.Instance.GetNetPlayerByID(player_0.ActorNumber);
	}

	public static Player GetPhotonPlayer(NetPlayer netPlayer_0)
	{
		return netPlayer_0.GetPlayerRef();
	}

	public static PhotonView GetPhotonView(Player player_0)
	{
		NetworkSystem instance = NetworkSystem.Instance;
		UnityEngine.Object obj = instance;
		if (obj != null)
		{
			NetPlayer netPlayerByID = instance.GetNetPlayerByID(player_0.ActorNumber);
			if (netPlayerByID != null)
			{
				VRRig vRRig = GetVRRig(netPlayerByID);
				obj = vRRig;
				if (obj != null)
				{
					return ((NetworkView)Traverse.Create((object)vRRig).Field("netView").GetValue()).GetView;
				}
			}
		}
		if (player_0 == PhotonNetwork.LocalPlayer)
		{
			return GorillaTagger.Instance.myVRRig.GetView;
		}
		return null;
	}

}
