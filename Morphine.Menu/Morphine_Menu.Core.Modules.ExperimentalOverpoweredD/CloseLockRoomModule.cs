using System.Collections.Generic;
using ExitGames.Client.Photon;
using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Utilities;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.ExperimentalOverpoweredD;

[Mod("Close/Lock Room", "Experimental Overpowered [D?]", "Prevents new people from joining.", true, 1, ModType.Action, false)]
internal class CloseLockRoomModule : MonoBehaviour
{
	private void OnEnable()
	{
		if (!PhotonNetwork.InRoom)
		{
			Object obj = this;
			Object.Destroy(obj);
		}
		else
		{
			smethod_0(bool_3: true);
			Object obj = this;
			Object.Destroy(obj);
		}
	}

	private static void smethod_0(bool bool_3)
	{
		bool flag = bool_3;
		if (PhotonNetwork.InRoom)
		{
			Hashtable hashtable = new Hashtable();
			if (flag)
			{
				hashtable[253] = false;
				hashtable[254] = false;
				hashtable[235] = 1;
				hashtable[236] = 1;
				hashtable[249] = true;
				hashtable["platform"] = "CLOSED";
				hashtable["closed"] = true;
			}
			else
			{
				hashtable[253] = true;
				hashtable[254] = true;
				hashtable[235] = -1;
				hashtable[236] = 0;
				hashtable[249] = false;
				hashtable["platform"] = "OTHER";
				hashtable["closed"] = null;
			}
			Dictionary<byte, object> dictionary = new Dictionary<byte, object>
			{
				{ 251, hashtable },
				{ 250, true },
				{ 231, null }
			};
			LoadBalancingPeer loadBalancingPeer = PhotonNetwork.CurrentRoom.LoadBalancingClient.LoadBalancingPeer;
			SendOptions sendReliable = SendOptions.SendReliable;
			Dictionary<byte, object> operationParameters = dictionary;
			byte operationCode = 252;
			((PhotonPeer)loadBalancingPeer).SendOperation(operationCode, operationParameters, sendReliable);
			string nickName = PhotonNetwork.LocalPlayer.NickName;
			PhotonNetwork.LocalPlayer.NickName = "update";
			PhotonNetwork.LocalPlayer.NickName = nickName;
			GameUtilities.FlushOutgoingCommands();
		}
	}
}
