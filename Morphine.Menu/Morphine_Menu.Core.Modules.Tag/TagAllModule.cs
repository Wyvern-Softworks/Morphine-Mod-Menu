using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GorillaGameModes;
using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Utilities;
using Morphine_Menu_Mat;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.Tag;

[Mod("Tag All", "Tag", "Tags all players.", true, 2, ModType.Action, false)]
internal class TagAllModule : MonoBehaviour
{
	private void OnEnable()
	{
		UnityEngine.Object obj;
		if (!PhotonNetwork.InRoom)
		{
			obj = this;
			UnityEngine.Object.Destroy(obj);
			return;
		}
		if (PhotonNetwork.IsMasterClient)
		{
			method_0();
		}
		else
		{
			method_1();
		}
		obj = this;
		UnityEngine.Object.Destroy(obj);
	}

	private void method_0()
	{
		GorillaTagManager gorillaTagManager = GameUtilities.GetTagManager();
		if (gorillaTagManager == null)
		{
			return;
		}
		object obj = null;
		Player[] playerList = PhotonNetwork.PlayerList;
		foreach (Player player in playerList)
		{
			Player[] playerList2 = PhotonNetwork.PlayerList;
			foreach (Player player_ in playerList2)
			{
				if (GameUtilities.CanPlayerTag(player, player_))
				{
					obj = player;
					break;
				}
			}
			if (obj != null)
			{
				break;
			}
		}
		playerList = PhotonNetwork.PlayerList;
		foreach (Player player2 in playerList)
		{
			if (obj != null && player2 != obj)
			{
				GorillaGameManager.instance.AddLastTagged(player2, (Player)obj);
			}
			gorillaTagManager.AddInfectedPlayer(player2);
		}
	}

	private void method_1()
	{
		if (!MatBridge.IsInfected(PhotonNetwork.LocalPlayer))
		{
			return;
		}
		Component component = VRRig.LocalRig;
		Vector3 position = component.transform.position;
		IReadOnlyList<VRRig> activeRigs = VRRigCache.ActiveRigs;
		object enumerator = Enumerable.Where(predicate: method_3, source: activeRigs).GetEnumerator();
		try
		{
			while (((IEnumerator)enumerator).MoveNext())
			{
				VRRig current = ((IEnumerator<VRRig>)enumerator).Current;
				try
				{
					component = VRRig.LocalRig;
					Transform obj = component.transform;
					component = current;
					obj.position = component.transform.position;
					component = current;
					GameUtilities.SendRigPositionToPlayers(component.transform.position, new int[1] { PhotonNetwork.MasterClient.ActorNumber });
					GameMode.ReportTag(current.Creator);
				}
				catch
				{
				}
			}
		}
		finally
		{
			if (enumerator != null)
			{
				((IDisposable)enumerator).Dispose();
			}
		}
		component = VRRig.LocalRig;
		component.transform.position = position;
		GameUtilities.SendRigPositionToPlayers(position, new int[1] { PhotonNetwork.MasterClient.ActorNumber });
		GameUtilities.FlushOutgoingCommands();
		GameUtilities.TriggerHapticFeedback(bool_5: false, 0.5f, 0.2f);
	}

	private bool method_2(VRRig vrrig_0)
	{
		try
		{
			if (!(vrrig_0 == null))
			{
				VRRig vRRig = vrrig_0;
				if (vRRig.Creator != null)
				{
					vRRig = vrrig_0;
					return MatBridge.IsInfected(vRRig.Creator.GetPlayerRef());
				}
			}
			return true;
		}
		catch
		{
			return true;
		}
	}

	private bool method_3(VRRig vrrig_0)
	{
		UnityEngine.Object obj = null;
		UnityEngine.Object obj2 = vrrig_0;
		if (obj2 != obj)
		{
			obj = VRRig.LocalRig;
			obj2 = vrrig_0;
			if (obj2 != obj)
			{
				return !method_2(vrrig_0);
			}
		}
		return false;
	}
}
