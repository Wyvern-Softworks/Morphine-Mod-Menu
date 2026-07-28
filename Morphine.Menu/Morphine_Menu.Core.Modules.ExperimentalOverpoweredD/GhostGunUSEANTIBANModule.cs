using System;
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

[Mod("Ghost Gun [USE ANTIBAN]", "Experimental Overpowered [D?]", "Ghosts target.", false, 5, ModType.Toggle, false)]
internal class GhostGunUSEANTIBANModule : MonoBehaviour
{
	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003Ec_0 = new _003C_003Ec();

		internal bool method_0(string string_0)
		{
			_003C_003Ec__DisplayClass2_1 _003C_003Ec__DisplayClass2_2 = new _003C_003Ec__DisplayClass2_1();
			_003C_003Ec__DisplayClass2_2.string_0 = string_0;
			Player[] playerList = PhotonNetwork.PlayerList;
			return !Enumerable.Any(predicate: _003C_003Ec__DisplayClass2_2.method_0, source: playerList);
		}

		internal int method_1(Player player_0)
		{
			return player_0.ActorNumber;
		}
	}

	private sealed class _003C_003Ec__DisplayClass2_0
	{
		public GunUtilities.GunResult gunResult_0;

		internal bool method_0(Player player_0)
		{
			return player_0.ActorNumber != gunResult_0.Target.ActorNumber;
		}
	}

	private sealed class _003C_003Ec__DisplayClass2_1
	{
		public string string_0;

		internal bool method_0(Player player_0)
		{
			return player_0.UserId == string_0;
		}
	}

	private static string string_0;

	internal static Dictionary<string, int> dictionary_0;

	private void Update()
	{
		object obj = new _003C_003Ec__DisplayClass2_0();
		if (!PhotonNetwork.InRoom)
		{
			dictionary_0.Clear();
			GunUtilities.ReleaseGun("GhostGunDETECTED");
			return;
		}
		try
		{
			if (!((RoomInfo)PhotonNetwork.CurrentRoom).CustomProperties["gameMode"].ToString().Contains("MODDED_") && !ValidGameModePatch.bool_0)
			{
				return;
			}
		}
		catch
		{
			if (!ValidGameModePatch.bool_0)
			{
				return;
			}
		}
		Dictionary<string, int>.KeyCollection keys = dictionary_0.Keys;
		foreach (string item in Enumerable.Where(predicate: _003C_003Ec._003C_003Ec_0.method_0, source: keys).ToList())
		{
			dictionary_0.Remove(item);
		}
		GunUtilities.GunResult gunResult_ = GunUtilities.ProcessGunInput("GhostGunDETECTED", bool_7: true, 0.5f);
		((_003C_003Ec__DisplayClass2_0)obj).gunResult_0 = gunResult_;
		if (!((_003C_003Ec__DisplayClass2_0)obj).gunResult_0.IsActive || !((_003C_003Ec__DisplayClass2_0)obj).gunResult_0.CanFire || !((_003C_003Ec__DisplayClass2_0)obj).gunResult_0.IsShooting || ((_003C_003Ec__DisplayClass2_0)obj).gunResult_0.Target == null)
		{
			return;
		}
		GunUtilities.RecordShot("GhostGunDETECTED");
		string userId = ((_003C_003Ec__DisplayClass2_0)obj).gunResult_0.Target.UserId;
		GameUtilities.BroadcastSplashEffect();
		if (dictionary_0.ContainsKey(userId))
		{
			int num = dictionary_0[userId];
			PhotonNetwork.NetworkingClient.OpRaiseEvent(204, new Hashtable { { 0, num } }, new RaiseEventOptions
			{
				TargetActors = new int[1] { ((_003C_003Ec__DisplayClass2_0)obj).gunResult_0.Target.ActorNumber }
			}, SendOptions.SendReliable);
			dictionary_0.Remove(userId);
			return;
		}
		VRRig vRRig = NetworkExtensions.GetVRRig(((_003C_003Ec__DisplayClass2_0)obj).gunResult_0.Target);
		UnityEngine.Object obj3 = vRRig;
		if (obj3 == null)
		{
			return;
		}
		PhotonView photonView = NetworkExtensions.GetPhotonView(vRRig);
		obj3 = photonView;
		if (!(obj3 == null) && photonView.Owner != null)
		{
			Player[] playerList = PhotonNetwork.PlayerList;
			int[] array = Enumerable.Where(predicate: ((_003C_003Ec__DisplayClass2_0)obj).method_0, source: playerList).Select(_003C_003Ec._003C_003Ec_0.method_1).ToArray();
			if (array.Length != 0)
			{
				PhotonNetwork.NetworkingClient.OpRaiseEvent(204, new Hashtable { { 0, photonView.ViewID } }, new RaiseEventOptions
				{
					TargetActors = array
				}, SendOptions.SendReliable);
			}
			dictionary_0[userId] = photonView.ViewID;
		}
	}

	private void OnDisable()
	{
		GunUtilities.ReleaseGun("GhostGunDETECTED");
	}

	private void OnDestroy()
	{
		GunUtilities.ReleaseGun("GhostGunDETECTED");
	}

	static GhostGunUSEANTIBANModule()
	{
		char[] array;
		char[] value = (array = new char[16]);
		array[0] = 'G';
		array[1] = 'h';
		array[2] = 'o';
		array[3] = 's';
		array[4] = 't';
		array[5] = 'G';
		array[6] = 'u';
		array[7] = 'n';
		array[8] = 'D';
		array[9] = 'E';
		array[10] = 'T';
		array[11] = 'E';
		array[12] = 'C';
		array[13] = 'T';
		array[14] = 'E';
		array[15] = 'D';
		string_0 = new string(value);
		dictionary_0 = new Dictionary<string, int>();
	}
}
