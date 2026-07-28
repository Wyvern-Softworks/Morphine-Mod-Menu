using System;
using System.Collections;
using System.Collections.Generic;
using GorillaGameModes;
using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Utilities;
using Morphine_Menu_Mat;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.Tag;

[Mod("Tag Gun", "Tag", "Tags player you shoot.", false, 1, ModType.Toggle, false)]
internal class TagGunModule : MonoBehaviour
{
	private sealed class _003CTagPlayerCoroutine_003Ed__5 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int int_0;

		public TagGunModule class20_0;

		public VRRig vrrig_0;

		object IEnumerator<object>.Current => default(object);

		object IEnumerator.Current => default(object);

		public _003CTagPlayerCoroutine_003Ed__5(int _003C_003E1__state)
		{
			int_0 = _003C_003E1__state;
		}

		void IDisposable.Dispose()
		{
			int_0 = -2;
		}

		private bool MoveNext()
		{
			int num = int_0;
			TagGunModule tagGunModule = class20_0;
			if (num != 0)
			{
				return false;
			}
			int_0 = -1;
			tagGunModule.bool_0 = true;
			Component component = VRRig.LocalRig;
			Vector3 position = component.transform.position;
			component = VRRig.LocalRig;
			Transform transform = component.transform;
			component = vrrig_0;
			transform.position = component.transform.position;
			component = vrrig_0;
			GameUtilities.SendRigPositionToPlayers(component.transform.position, new int[1] { PhotonNetwork.MasterClient.ActorNumber });
			GameMode.ReportTag(vrrig_0.Creator);
			component = VRRig.LocalRig;
			component.transform.position = position;
			GameUtilities.FlushOutgoingCommands();
			GameUtilities.TriggerHapticFeedback(bool_5: false, 0.5f, 0.2f);
			tagGunModule.bool_0 = false;
			tagGunModule.coroutine_0 = null;
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			
			return this.MoveNext();
		}

		void IEnumerator.Reset()
		{
			throw new System.NotSupportedException();
		}
	}

	private bool bool_0;

	private Coroutine coroutine_0;

	private void Update()
	{
		if (!PhotonNetwork.InRoom)
		{
			GunUtilities.ReleaseGun("TagGun");
			return;
		}
		GunUtilities.GunResult gunResult = GunUtilities.ProcessGunInput("TagGun", bool_7: true, 0.5f);
		GunUtilities.GunResult gunResult2 = gunResult;
		if (!gunResult2.IsActive)
		{
			return;
		}
		gunResult2 = gunResult;
		if (!gunResult2.IsShooting)
		{
			return;
		}
		gunResult2 = gunResult;
		if (!gunResult2.CanFire)
		{
			return;
		}
		gunResult2 = gunResult;
		if (gunResult2.Target == null || bool_0)
		{
			return;
		}
		GunUtilities.RecordShot("TagGun");
		if (PhotonNetwork.IsMasterClient)
		{
			gunResult2 = gunResult;
			method_0(gunResult2.Target);
			return;
		}
		gunResult2 = gunResult;
		if (GameUtilities.CanLocalPlayerTag(gunResult2.Target))
		{
			gunResult2 = gunResult;
			VRRig vRRigFor = MatBridge.GetVRRigFor(gunResult2.Target);
			if (vRRigFor != null && coroutine_0 == null)
			{
				coroutine_0 = StartCoroutine(method_1(vRRigFor));
			}
		}
	}

	private void method_0(Player player_0)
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
			if (GameUtilities.CanPlayerTag(player, player_0))
			{
				obj = player;
				break;
			}
		}
		if (obj != null && player_0 != obj)
		{
			GorillaGameManager.instance.AddLastTagged(player_0, (Player)obj);
		}
		gorillaTagManager.AddInfectedPlayer(player_0);
		GameUtilities.TriggerHapticFeedback(bool_5: false, 0.5f, 0.2f);
	}

	private IEnumerator method_1(VRRig vrrig_0)
	{
		return new _003CTagPlayerCoroutine_003Ed__5(0)
		{
			class20_0 = this,
			vrrig_0 = vrrig_0
		};
	}

	private void OnDisable()
	{
		GunUtilities.ReleaseGun("TagGun");
		bool_0 = false;
		if (coroutine_0 != null)
		{
			StopCoroutine(coroutine_0);
			coroutine_0 = null;
		}
	}

	private void OnDestroy()
	{
		GunUtilities.ReleaseGun("TagGun");
		bool_0 = false;
		if (coroutine_0 != null)
		{
			StopCoroutine(coroutine_0);
			coroutine_0 = null;
		}
	}
}
