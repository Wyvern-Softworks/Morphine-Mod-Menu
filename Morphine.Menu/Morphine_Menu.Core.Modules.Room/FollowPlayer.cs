using System;
using System.Collections;
using System.Collections.Generic;
using GorillaNetworking;
using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Utilities;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.Room;

[Mod("[W?] Follow Player", "Room", "Auto-follows if target leaves.", false, 8, ModType.Toggle, false)]
internal class FollowPlayer : MonoBehaviour
{
	private sealed class _003CRejoinRoom_003Ed__5 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int int_0;

		private WaitForSeconds waitForSeconds_0;

		public FollowPlayer followPlayer_0;

		private string string_0;

		object IEnumerator<object>.Current => waitForSeconds_0;

		object IEnumerator.Current => waitForSeconds_0;

		void IEnumerator.Reset()
		{
			throw new System.NotSupportedException();
		}

		private bool MoveNext()
		{
			int num = int_0;
			FollowPlayer followPlayer = followPlayer_0;
			switch (num)
			{
			default:
				return false;
			case 0:
				int_0 = -1;
				followPlayer.bool_0 = true;
				string_0 = followPlayer.string_1;
				PhotonNetwork.Disconnect();
				waitForSeconds_0 = new WaitForSeconds(3f);
				int_0 = 1;
				return true;
			case 1:
				int_0 = -1;
				PhotonNetworkController.Instance.AttemptToJoinSpecificRoom(string_0, JoinType.Solo);
				followPlayer.bool_0 = false;
				followPlayer.player_0 = null;
				GunUtilities.ClearLockedTarget("FollowPlayer");
				return false;
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		void IDisposable.Dispose()
		{
			string_0 = null;
			int_0 = -2;
		}

		public _003CRejoinRoom_003Ed__5(int _003C_003E1__state)
		{
			int_0 = _003C_003E1__state;
		}
	}

	private Player player_0;

	private string string_1;

	private bool bool_0;

	private void Update()
	{
		if (!PhotonNetwork.InRoom)
		{
			GunUtilities.ReleaseGun("FollowPlayer");
			return;
		}
		GunUtilities.GunResult gunResult = GunUtilities.ProcessGunInput("FollowPlayer", bool_7: true, 0f, bool_8: true);
		GunUtilities.GunResult gunResult2 = gunResult;
		if (gunResult2.LockedTarget == null)
		{
			player_0 = null;
			return;
		}
		Player player = player_0;
		gunResult2 = gunResult;
		if (player != gunResult2.LockedTarget)
		{
			gunResult2 = gunResult;
			player_0 = gunResult2.LockedTarget;
			string_1 = PhotonNetwork.CurrentRoom.Name;
			NotificationManager.Show("Following: " + player_0.NickName);
		}
		if (player_0 == null || bool_0)
		{
			return;
		}
		bool flag = false;
		Player[] playerList = PhotonNetwork.PlayerList;
		for (int i = 0; i < playerList.Length; i++)
		{
			if (playerList[i] == player_0)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			NotificationManager.Show(player_0.NickName + " left. Rejoining...");
			StartCoroutine(method_0());
		}
	}

	private IEnumerator method_0()
	{
		return new _003CRejoinRoom_003Ed__5(0)
		{
			followPlayer_0 = this
		};
	}

	private void OnDisable()
	{
		GunUtilities.ReleaseGun("FollowPlayer");
		player_0 = null;
		bool_0 = false;
		StopAllCoroutines();
	}

	private void OnDestroy()
	{
		GunUtilities.ReleaseGun("FollowPlayer");
		player_0 = null;
		bool_0 = false;
		StopAllCoroutines();
	}
}
