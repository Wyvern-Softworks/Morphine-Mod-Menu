using System;
using System.Collections;
using System.Collections.Generic;
using GorillaNetworking;
using Morphine_Menu.Core.Attributes;
using Photon.Pun;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.Room;

[Mod("Rejoin", "Room", "Rejoins the room you're in.", false, 1, ModType.Action, false)]
internal class RejoinModule : MonoBehaviour
{
	private sealed class _003CRejoinRoom_003Ed__1 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int int_0;

		private WaitForSeconds waitForSeconds_0;

		private string string_0;

		object IEnumerator<object>.Current => waitForSeconds_0;

		object IEnumerator.Current => waitForSeconds_0;

		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}

		void IDisposable.Dispose()
		{
			string_0 = null;
			int_0 = -2;
		}

		public _003CRejoinRoom_003Ed__1(int _003C_003E1__state)
		{
			int_0 = _003C_003E1__state;
		}

		private bool MoveNext()
		{
			switch (int_0)
			{
			default:
				return false;
			case 0:
				int_0 = -1;
				string_0 = PhotonNetwork.CurrentRoom.Name;
				PhotonNetwork.Disconnect();
				waitForSeconds_0 = new WaitForSeconds(3f);
				int_0 = 1;
				return true;
			case 1:
				int_0 = -1;
				PhotonNetworkController.Instance.AttemptToJoinSpecificRoom(string_0, JoinType.Solo);
				return false;
			}
		}

		bool IEnumerator.MoveNext()
		{
			
			return this.MoveNext();
		}
	}

	private void OnEnable()
	{
		if (PhotonNetwork.InRoom)
		{
			GorillaTagger instance = GorillaTagger.Instance;
			IEnumerator routine = method_0();
			((MonoBehaviour)instance).StartCoroutine(routine);
		}
	}

	private IEnumerator method_0()
	{
		return new _003CRejoinRoom_003Ed__1(0);
	}
}
