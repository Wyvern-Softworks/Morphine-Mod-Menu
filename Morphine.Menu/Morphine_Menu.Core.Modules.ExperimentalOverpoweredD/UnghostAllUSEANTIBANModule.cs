using System.Collections.Generic;
using System.Linq;
using ExitGames.Client.Photon;
using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Utilities;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.ExperimentalOverpoweredD;

[Mod("Unghost All [USE ANTIBAN]", "Experimental Overpowered [D?]", "Unghosts all players.", true, 7, ModType.Action, false)]
internal class UnghostAllUSEANTIBANModule : MonoBehaviour
{
	private sealed class _003C_003Ec__DisplayClass0_0
	{
		public string string_0;

		internal bool method_0(Player player_0)
		{
			return player_0.UserId == string_0;
		}
	}

	private void OnEnable()
	{
		Object obj;
		try
		{
			if (!((RoomInfo)PhotonNetwork.CurrentRoom).CustomProperties["gameMode"].ToString().Contains("MODDED_"))
			{
				obj = this;
				Object.Destroy(obj);
				return;
			}
		}
		catch
		{
			obj = this;
			Object.Destroy(obj);
			return;
		}
		if (PhotonNetwork.InRoom)
		{
			List<KeyValuePair<string, int>> list;
			try
			{
				list = GhostGunUSEANTIBANModule.dictionary_0.ToList();
			}
			catch
			{
				obj = this;
				Object.Destroy(obj);
				return;
			}
			GameUtilities.BroadcastSplashEffect();
			foreach (KeyValuePair<string, int> item in list)
			{
				try
				{
					_003C_003Ec__DisplayClass0_0 _003C_003Ec__DisplayClass0_1 = new _003C_003Ec__DisplayClass0_0();
					_003C_003Ec__DisplayClass0_1.string_0 = item.Key;
					int value = item.Value;
					Player[] playerList = PhotonNetwork.PlayerList;
					Player player = Enumerable.FirstOrDefault(predicate: _003C_003Ec__DisplayClass0_1.method_0, source: playerList);
					if (player == null)
					{
						GhostGunUSEANTIBANModule.dictionary_0.Remove(_003C_003Ec__DisplayClass0_1.string_0);
						continue;
					}
					PhotonNetwork.NetworkingClient.OpRaiseEvent(204, new Hashtable { { 0, value } }, new RaiseEventOptions
					{
						TargetActors = new int[1] { player.ActorNumber }
					}, SendOptions.SendReliable);
					GhostGunUSEANTIBANModule.dictionary_0.Remove(_003C_003Ec__DisplayClass0_1.string_0);
				}
				catch
				{
				}
			}
		}
		obj = this;
		Object.Destroy(obj);
	}
}
