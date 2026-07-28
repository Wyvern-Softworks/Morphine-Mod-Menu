using ExitGames.Client.Photon;
using HarmonyLib;
using Morphine_Menu_Mat;
using Photon.Pun;
using Photon.Realtime;

namespace Morphine_Menu.Core.Networking;

public static class PhotonRpcExtensions
{
	public static bool SendRpc(this PhotonView photonView_0, string string_0, int[] int_0, params object[] object_0)
	{
		return SendRpcCore(photonView_0, string_0, RpcTarget.AllBuffered, null, int_0, bool_2: false, object_0);
	}

	public static bool SendRpc(this PhotonView photonView_0, string string_0, Player player_0, params object[] object_0)
	{
		return SendRpcCore(photonView_0, string_0, RpcTarget.AllBuffered, player_0, null, bool_2: false, object_0);
	}

	public static bool SendRpc(this PhotonView photonView_0, string string_0, NetPlayer netPlayer_0, params object[] object_0)
	{
		Player playerRef = netPlayer_0.GetPlayerRef();
		return SendRpcCore(photonView_0, string_0, RpcTarget.AllBuffered, playerRef, null, bool_2: false, object_0);
	}

	public static bool SendRpc(this PhotonView photonView_0, string string_0, RpcTarget rpcTarget_0, params object[] object_0)
	{
		int rpcTarget_1 = (int)rpcTarget_0;
		return SendRpcCore(photonView_0, string_0, (RpcTarget)rpcTarget_1, null, null, bool_2: false, object_0);
	}

	public static bool SendSecureRpc(this PhotonView photonView_0, string string_0, int[] int_0, params object[] object_0)
	{
		return SendRpcCore(photonView_0, string_0, RpcTarget.AllBuffered, null, int_0, bool_2: true, object_0);
	}

	public static bool SendSecureRpc(this PhotonView photonView_0, string string_0, Player player_0, params object[] object_0)
	{
		return SendRpcCore(photonView_0, string_0, RpcTarget.AllBuffered, player_0, null, bool_2: true, object_0);
	}

	public static bool SendSecureRpc(this PhotonView photonView_0, string string_0, RpcTarget rpcTarget_0, params object[] object_0)
	{
		int rpcTarget_1 = (int)rpcTarget_0;
		return SendRpcCore(photonView_0, string_0, (RpcTarget)rpcTarget_1, null, null, bool_2: true, object_0);
	}

	public static bool SendRpc(this NetworkView networkView_0, string string_0, int[] int_0, params object[] object_0)
	{
		return SendRpcCore(NetworkExtensions.GetPhotonView(networkView_0), string_0, RpcTarget.AllBuffered, null, int_0, bool_2: false, object_0);
	}

	public static bool SendRpc(this NetworkView networkView_0, string string_0, Player player_0, params object[] object_0)
	{
		return SendRpcCore(NetworkExtensions.GetPhotonView(networkView_0), string_0, RpcTarget.AllBuffered, player_0, null, bool_2: false, object_0);
	}

	public static bool SendRpc(this NetworkView networkView_0, string string_0, NetPlayer netPlayer_0, params object[] object_0)
	{
		PhotonView photonView = NetworkExtensions.GetPhotonView(networkView_0);
		Player playerRef = netPlayer_0.GetPlayerRef();
		return SendRpcCore(photonView, string_0, RpcTarget.AllBuffered, playerRef, null, bool_2: false, object_0);
	}

	public static bool SendRpc(this NetworkView networkView_0, string string_0, RpcTarget rpcTarget_0, params object[] object_0)
	{
		int rpcTarget_1 = (int)rpcTarget_0;
		return SendRpcCore(NetworkExtensions.GetPhotonView(networkView_0), string_0, (RpcTarget)rpcTarget_1, null, null, bool_2: false, object_0);
	}

	private static bool SendRpcCore(PhotonView photonView_0, string string_0, RpcTarget rpcTarget_0, Player player_0, int[] int_0, bool bool_2, params object[] object_0)
	{
		bool flag = bool_2;
		int num = (int)rpcTarget_0;
		SendOptions sendOptions = default(SendOptions);
		if (!MatBridge.ShouldSendRPC(string_0))
		{
			return false;
		}
		if (photonView_0 != null && object_0 != null && !string.IsNullOrEmpty(string_0))
		{
			int value = Traverse.Create(typeof(PhotonNetwork)).Field<byte>("keyByteZero").Value;
			int value2 = Traverse.Create(typeof(PhotonNetwork)).Field<byte>("keyByteOne").Value;
			int value3 = Traverse.Create(typeof(PhotonNetwork)).Field<byte>("keyByteTwo").Value;
			int value4 = Traverse.Create(typeof(PhotonNetwork)).Field<byte>("keyByteFour").Value;
			int value5 = Traverse.Create(typeof(PhotonNetwork)).Field<byte>("keyByteFive").Value;
			Hashtable hashtable = new Hashtable
			{
				{
					(byte)value,
					photonView_0.ViewID
				},
				{
					(byte)value5,
					(byte)PhotonNetwork.PhotonServerSettings.RpcList.IndexOf(string_0)
				}
			};
			if (photonView_0.Prefix > 0)
			{
				hashtable[(byte)value2] = (byte)photonView_0.Prefix;
			}
			if (object_0 != null && object_0.Length != 0 && object_0 != new object[1])
			{
				hashtable[(byte)value4] = object_0;
			}
			int num2 = -2147483646;
			if (string_0 == "JoinWithItemsRPC" || string_0 == "OwnershipRequested")
			{
				num2 = 0;
			}
			hashtable[(byte)value3] = num2;
			if (string_0 == "RPC_PlaySplashEffect" || string_0 == "AddPartyMembers")
			{
				hashtable[(byte)value3] = PhotonNetwork.ServerTimestamp;
			}
			if (player_0 == null && (int_0 == null || int_0.Length == 0))
			{
				switch (num)
				{
				case 0:
				{
					LoadBalancingPeer loadBalancingPeer7 = PhotonNetwork.NetworkingClient.LoadBalancingPeer;
					RaiseEventOptions raiseEventOptions8 = new RaiseEventOptions();
					ReceiverGroup receivers = ReceiverGroup.All;
					RaiseEventOptions raiseEventOptions2 = raiseEventOptions8;
					raiseEventOptions2.Receivers = receivers;
					raiseEventOptions8.InterestGroup = photonView_0.Group;
					sendOptions.Reliability = true;
					DeliveryMode deliveryMode = (flag ? DeliveryMode.Reliable : DeliveryMode.ReliableUnsequenced);
					sendOptions.DeliveryMode = deliveryMode;
					sendOptions.Encrypt = false;
					loadBalancingPeer7.OpRaiseEvent(200, hashtable, raiseEventOptions8, sendOptions);
					MatBridge.GetCRPC();
					break;
				}
				case 1:
				{
					LoadBalancingPeer loadBalancingPeer3 = PhotonNetwork.NetworkingClient.LoadBalancingPeer;
					RaiseEventOptions raiseEventOptions4 = new RaiseEventOptions();
					ReceiverGroup receivers = ReceiverGroup.Others;
					RaiseEventOptions raiseEventOptions2 = raiseEventOptions4;
					raiseEventOptions2.Receivers = receivers;
					raiseEventOptions4.InterestGroup = photonView_0.Group;
					sendOptions.Reliability = true;
					DeliveryMode deliveryMode = (flag ? DeliveryMode.Reliable : DeliveryMode.ReliableUnsequenced);
					sendOptions.DeliveryMode = deliveryMode;
					sendOptions.Encrypt = false;
					loadBalancingPeer3.OpRaiseEvent(200, hashtable, raiseEventOptions4, sendOptions);
					break;
				}
				case 3:
				{
					LoadBalancingPeer loadBalancingPeer2 = PhotonNetwork.NetworkingClient.LoadBalancingPeer;
					RaiseEventOptions raiseEventOptions3 = new RaiseEventOptions();
					ReceiverGroup receivers = ReceiverGroup.All;
					RaiseEventOptions raiseEventOptions2 = raiseEventOptions3;
					raiseEventOptions2.Receivers = receivers;
					raiseEventOptions3.InterestGroup = photonView_0.Group;
					raiseEventOptions2 = raiseEventOptions3;
					raiseEventOptions2.CachingOption = EventCaching.AddToRoomCache;
					sendOptions.Reliability = true;
					DeliveryMode deliveryMode = (flag ? DeliveryMode.Reliable : DeliveryMode.ReliableUnsequenced);
					sendOptions.DeliveryMode = deliveryMode;
					sendOptions.Encrypt = false;
					loadBalancingPeer2.OpRaiseEvent(200, hashtable, raiseEventOptions3, sendOptions);
					if (!MatBridge.GetCRPC())
					{
						PhotonNetwork.ExecuteRpc(hashtable, PhotonNetwork.LocalPlayer);
					}
					break;
				}
				case 4:
				{
					LoadBalancingPeer loadBalancingPeer6 = PhotonNetwork.NetworkingClient.LoadBalancingPeer;
					RaiseEventOptions raiseEventOptions7 = new RaiseEventOptions();
					ReceiverGroup receivers = ReceiverGroup.Others;
					RaiseEventOptions raiseEventOptions2 = raiseEventOptions7;
					raiseEventOptions2.Receivers = receivers;
					raiseEventOptions7.InterestGroup = photonView_0.Group;
					raiseEventOptions2 = raiseEventOptions7;
					raiseEventOptions2.CachingOption = EventCaching.AddToRoomCache;
					sendOptions.Reliability = true;
					DeliveryMode deliveryMode = (flag ? DeliveryMode.Reliable : DeliveryMode.ReliableUnsequenced);
					sendOptions.DeliveryMode = deliveryMode;
					sendOptions.Encrypt = false;
					loadBalancingPeer6.OpRaiseEvent(200, hashtable, raiseEventOptions7, sendOptions);
					break;
				}
				case 6:
				{
					LoadBalancingPeer loadBalancingPeer4 = PhotonNetwork.NetworkingClient.LoadBalancingPeer;
					RaiseEventOptions raiseEventOptions5 = new RaiseEventOptions();
					ReceiverGroup receivers = ReceiverGroup.All;
					RaiseEventOptions raiseEventOptions2 = raiseEventOptions5;
					raiseEventOptions2.Receivers = receivers;
					raiseEventOptions5.InterestGroup = photonView_0.Group;
					sendOptions.Reliability = true;
					DeliveryMode deliveryMode = (flag ? DeliveryMode.Reliable : DeliveryMode.ReliableUnsequenced);
					sendOptions.DeliveryMode = deliveryMode;
					sendOptions.Encrypt = false;
					loadBalancingPeer4.OpRaiseEvent(200, hashtable, raiseEventOptions5, sendOptions);
					if (PhotonNetwork.OfflineMode && !MatBridge.GetCRPC())
					{
						PhotonNetwork.ExecuteRpc(hashtable, PhotonNetwork.LocalPlayer);
					}
					break;
				}
				case 5:
				{
					LoadBalancingPeer loadBalancingPeer5 = PhotonNetwork.NetworkingClient.LoadBalancingPeer;
					RaiseEventOptions raiseEventOptions6 = new RaiseEventOptions();
					ReceiverGroup receivers = ReceiverGroup.All;
					RaiseEventOptions raiseEventOptions2 = raiseEventOptions6;
					raiseEventOptions2.Receivers = receivers;
					raiseEventOptions6.InterestGroup = photonView_0.Group;
					raiseEventOptions2 = raiseEventOptions6;
					raiseEventOptions2.CachingOption = EventCaching.AddToRoomCache;
					sendOptions.Reliability = true;
					DeliveryMode deliveryMode = (flag ? DeliveryMode.Reliable : DeliveryMode.ReliableUnsequenced);
					sendOptions.DeliveryMode = deliveryMode;
					sendOptions.Encrypt = false;
					loadBalancingPeer5.OpRaiseEvent(200, hashtable, raiseEventOptions6, sendOptions);
					if (PhotonNetwork.OfflineMode && !MatBridge.GetCRPC())
					{
						PhotonNetwork.ExecuteRpc(hashtable, PhotonNetwork.LocalPlayer);
					}
					break;
				}
				case 2:
				{
					LoadBalancingPeer loadBalancingPeer = PhotonNetwork.NetworkingClient.LoadBalancingPeer;
					RaiseEventOptions raiseEventOptions = new RaiseEventOptions();
					ReceiverGroup receivers = ReceiverGroup.MasterClient;
					RaiseEventOptions raiseEventOptions2 = raiseEventOptions;
					raiseEventOptions2.Receivers = receivers;
					raiseEventOptions.InterestGroup = photonView_0.Group;
					raiseEventOptions2 = raiseEventOptions;
					raiseEventOptions2.CachingOption = EventCaching.AddToRoomCache;
					sendOptions.Reliability = true;
					DeliveryMode deliveryMode = (flag ? DeliveryMode.Reliable : DeliveryMode.ReliableUnsequenced);
					sendOptions.DeliveryMode = deliveryMode;
					sendOptions.Encrypt = false;
					loadBalancingPeer.OpRaiseEvent(200, hashtable, raiseEventOptions, sendOptions);
					break;
				}
				}
			}
			else if (int_0 != null && int_0.Length != 0)
			{
				LoadBalancingPeer loadBalancingPeer8 = PhotonNetwork.NetworkingClient.LoadBalancingPeer;
				RaiseEventOptions raiseEventOptions9 = new RaiseEventOptions
				{
					TargetActors = int_0,
					InterestGroup = photonView_0.Group
				};
				sendOptions.Reliability = true;
				DeliveryMode deliveryMode = DeliveryMode.ReliableUnsequenced;
				sendOptions.DeliveryMode = deliveryMode;
				sendOptions.Encrypt = false;
				loadBalancingPeer8.OpRaiseEvent(200, hashtable, raiseEventOptions9, sendOptions);
				if (!MatBridge.GetCRPC())
				{
					for (int i = 0; i < int_0.Length; i++)
					{
						if (int_0[i] == PhotonNetwork.LocalPlayer.ActorNumber)
						{
							PhotonNetwork.ExecuteRpc(hashtable, PhotonNetwork.LocalPlayer);
							break;
						}
					}
				}
			}
			else if (player_0 != null && (int_0 == null || int_0.Length == 0))
			{
				if (PhotonNetwork.NetworkingClient.LocalPlayer.ActorNumber == player_0.ActorNumber)
				{
					if (!MatBridge.GetCRPC())
					{
						PhotonNetwork.ExecuteRpc(hashtable, PhotonNetwork.LocalPlayer);
					}
				}
				else
				{
					LoadBalancingPeer loadBalancingPeer9 = PhotonNetwork.NetworkingClient.LoadBalancingPeer;
					RaiseEventOptions raiseEventOptions10 = new RaiseEventOptions
					{
						TargetActors = new int[1] { player_0.ActorNumber }
					};
					sendOptions.Reliability = true;
					DeliveryMode deliveryMode = DeliveryMode.ReliableUnsequenced;
					sendOptions.DeliveryMode = deliveryMode;
					sendOptions.Encrypt = false;
					loadBalancingPeer9.OpRaiseEvent(200, hashtable, raiseEventOptions10, sendOptions);
				}
			}
		}
		return false;
	}

}
