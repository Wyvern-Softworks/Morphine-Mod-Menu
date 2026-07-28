using System;
using System.Collections.Generic;
using GorillaGameModes;
using GorillaNetworking;
using GorillaTagScripts;
using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Networking;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.Overpowered;

[Mod("Instant Party", "Overpowered", "Forms party with room (~4s).", false, 5, ModType.Toggle, false)]
internal class InstantPartyModule : MonoBehaviour
{
	private int int_0 = -1;

	private float float_0 = -1f;

	private bool bool_0;

	private Player method_0(int int_3)
	{
		Player[] playerList = PhotonNetwork.PlayerList;
		foreach (Player player in playerList)
		{
			if (player.ActorNumber == int_3)
			{
				return player;
			}
		}
		return null;
	}

	private void Update()
	{
		if (!PhotonNetwork.InRoom)
		{
			return;
		}
		FriendshipGroupDetection instance = FriendshipGroupDetection.Instance;
		if ((UnityEngine.Object)(object)instance == null)
		{
			return;
		}
		List<int> playersInProvisionalGroup = instance.playersInProvisionalGroup;
		if (playersInProvisionalGroup == null || playersInProvisionalGroup.Count < 2)
		{
			int_0 = -1;
			float_0 = -1f;
			bool_0 = false;
			return;
		}
		int actorNumber = PhotonNetwork.LocalPlayer.ActorNumber;
		if (playersInProvisionalGroup[0] != actorNumber)
		{
			return;
		}
		int num = -1;
		for (int i = 0; i < playersInProvisionalGroup.Count; i++)
		{
			if (playersInProvisionalGroup[i] != actorNumber)
			{
				num = playersInProvisionalGroup[i];
				break;
			}
		}
		if (num == -1)
		{
			int_0 = -1;
			float_0 = -1f;
			bool_0 = false;
			return;
		}
		if (num != int_0)
		{
			int_0 = num;
			float_0 = Time.time;
			bool_0 = false;
		}
		if (!bool_0 && Time.time - float_0 >= 4f)
		{
			Player player = method_0(num);
			if (player != null)
			{
				method_1(player, num);
				bool_0 = true;
			}
		}
	}

	private static Color smethod_6(short short_0)
	{
		char c = default(char);
		return new Color((float)(c % 10) / 9f, (float)(c / 10 % 10) / 9f, (float)(c / 100 % 10) / 9f);
	}

	private static short smethod_8(Color color_0)
	{
		Color color = color_0;
		int num = Mathf.RoundToInt(color.r * 9f);
		color = color_0;
		int num2 = num + Mathf.RoundToInt(color.g * 9f) * 10;
		color = color_0;
		return (short)(num2 + Mathf.RoundToInt(color.b * 9f) * 100);
	}

	private void method_1(Player player_0, int int_3)
	{
		int actorNumber = PhotonNetwork.LocalPlayer.ActorNumber;
		int num = actorNumber;
		short num2 = smethod_8(UnityEngine.Random.ColorHSV(0f, 1f, 0.7f, 1f, 0.8f, 1f));
		short num3 = num2;
		int[] array = new int[2] { num, int_3 };
		int[] array2 = array;
		GameModeType gameModeType = (GameModeType)Enum.Parse(
			typeof(GameModeType),
			GorillaComputer.instance.currentGameMode.Value,
			ignoreCase: true);
		GameModeType gameModeType2 = gameModeType;
		string text = gameModeType2.ToString();
		FriendshipGroupDetection instance = FriendshipGroupDetection.Instance;
		if (!instance.partyMergeIDs.ContainsKey(int_3))
		{
			instance.partyMergeIDs[int_3] = array2;
			instance.photonView.SendRpc("PartyFormedSuccessfully", player_0, text, num3, array2, false);
			PhotonNetwork.SendAllOutgoingCommands();
			instance.myPartyMemberIDs = new List<string>
			{
				PhotonNetwork.LocalPlayer.UserId,
				player_0.UserId
			};
			instance.myBraceletColor = smethod_6(num3);
			instance.myPartyMembersHash.Clear();
			instance.myPartyMembersHash.Add(PhotonNetwork.LocalPlayer.UserId);
			instance.myPartyMembersHash.Add(player_0.UserId);
			instance.OnPartyMembershipChanged();
			GorillaTagger.Instance.offlineVRRig.UpdateFriendshipBracelet();
		}
		else
		{
			instance.photonView.SendRpc("PartyFormedSuccessfully", player_0, text, num3, array2, false);
			PhotonNetwork.SendAllOutgoingCommands();
			instance.myPartyMemberIDs = new List<string>
			{
				PhotonNetwork.LocalPlayer.UserId,
				player_0.UserId
			};
			instance.myBraceletColor = smethod_6(num3);
			instance.myPartyMembersHash.Clear();
			instance.myPartyMembersHash.Add(PhotonNetwork.LocalPlayer.UserId);
			instance.myPartyMembersHash.Add(player_0.UserId);
			instance.OnPartyMembershipChanged();
			GorillaTagger.Instance.offlineVRRig.UpdateFriendshipBracelet();
		}
	}

	private void OnDisable()
	{
		int_0 = -1;
		float_0 = -1f;
		bool_0 = false;
	}
}
