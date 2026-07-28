using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using ExitGames.Client.Photon;
using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Networking;
using Morphine_Menu.Core.Patches;
using Morphine_Menu.Core.Utilities;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.ExperimentalOverpoweredD;

[Mod("Ghost All [USE ANTIBAN]", "Experimental Overpowered [D?]", "Ghosts all players.", true, 6, ModType.Action, false)]
internal class GhostAllUSEANTIBANModule : MonoBehaviour
{
	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003Ec_0 = new _003C_003Ec();

		internal int method_0(Player player_0)
		{
			return player_0.ActorNumber;
		}
	}

	private sealed class _003C_003Ec__DisplayClass0_0
	{
		public int int_0;

		internal bool method_0(Player player_0)
		{
			return player_0.ActorNumber != int_0;
		}
	}

	private void OnEnable()
	{
		UnityEngine.Object obj;
		try
		{
			if (!((RoomInfo)PhotonNetwork.CurrentRoom).CustomProperties["gameMode"].ToString().Contains("MODDED_") && !ValidGameModePatch.bool_0)
			{
				obj = this;
				UnityEngine.Object.Destroy(obj);
				return;
			}
		}
		catch
		{
			if (!ValidGameModePatch.bool_0)
			{
				obj = this;
				UnityEngine.Object.Destroy(obj);
				return;
			}
		}
		GameUtilities.BroadcastSplashEffect();
		if (PhotonNetwork.InRoom)
		{
			object enumerator = ((IEnumerable<VRRig>)VRRigCache.ActiveRigs).GetEnumerator();
			try
			{
				while (((IEnumerator)enumerator).MoveNext())
				{
					VRRig current = ((IEnumerator<VRRig>)enumerator).Current;
					try
					{
						_003C_003Ec__DisplayClass0_0 _003C_003Ec__DisplayClass0_1 = new _003C_003Ec__DisplayClass0_0();
						if (current.isOfflineVRRig)
						{
							continue;
						}
						PhotonView photonView = NetworkExtensions.GetPhotonView(current);
						obj = photonView;
						if (obj == null || photonView.Owner == null)
						{
							continue;
						}
						string userId = photonView.Owner.UserId;
						if (!GhostGunUSEANTIBANModule.dictionary_0.ContainsKey(userId))
						{
							_003C_003Ec__DisplayClass0_1.int_0 = photonView.Owner.ActorNumber;
							Player[] playerList = PhotonNetwork.PlayerList;
							int[] array = Enumerable.Where(predicate: _003C_003Ec__DisplayClass0_1.method_0, source: playerList).Select(_003C_003Ec._003C_003Ec_0.method_0).ToArray();
							if (array.Length != 0)
							{
								PhotonNetwork.NetworkingClient.OpRaiseEvent(204, new ExitGames.Client.Photon.Hashtable { { 0, photonView.ViewID } }, new RaiseEventOptions
								{
									TargetActors = array
								}, SendOptions.SendReliable);
							}
							GhostGunUSEANTIBANModule.dictionary_0[userId] = photonView.ViewID;
						}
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
		}
		obj = this;
		UnityEngine.Object.Destroy(obj);
	}
}
