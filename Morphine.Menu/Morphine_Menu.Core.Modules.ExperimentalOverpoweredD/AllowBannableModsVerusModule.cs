using System;
using ExitGames.Client.Photon;
using GorillaNetworking;
using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Patches;
using Morphine_Menu.Core.Utilities;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.ExperimentalOverpoweredD;

[Mod("Allow Bannable Mods [Verus]", "Experimental Overpowered [D?]", "Enables mods in room. You get banned - use Verus to swap accs.", true, 44, ModType.Action, false)]
internal class AllowBannableModsVerusModule : MonoBehaviour
{
	private void OnEnable()
	{
		string text = "|MODDED_Infection";
		string text2 = "MODDED_";
		string string_ = "Get Verus Accounts at discord.gg/verusaccounts";
		string string_2 = "Already an antiban room";
		string string_3 = "Not in room";
		string key = "gameMode";
		string string_4 = "AntiBan ran. You will get banned - swap to a new acc via Verus.";
		string text3 = "null";
		string string_5 = "AntiBan failed";
		bool flag = false;
		try
		{
			if (GorillaTagger.Instance != null && GorillaTagger.Instance.offlineVRRig != null && !(Mathf.Abs(GorillaTagger.Instance.offlineVRRig.bonkTime - 13371337f) >= 0.01f))
			{
				flag = true;
			}
		}
		catch (Exception)
		{
		}
		if (!flag)
		{
			NotificationManager.ShowError(string_);
			UnityEngine.Object.Destroy(this);
			return;
		}
		if (!PhotonNetwork.InRoom)
		{
			NotificationManager.ShowError(string_3);
			UnityEngine.Object.Destroy(this);
			return;
		}
		string text4 = "?";
		try
		{
			object obj = PhotonNetwork.CurrentRoom.CustomProperties[key];
			object obj2;
			if (obj != null)
			{
				obj2 = obj.ToString();
				if (obj2 != null)
				{
					goto IL_032f;
				}
			}
			else
			{
				obj2 = null;
			}
			obj2 = text3;
			goto IL_032f;
			IL_032f:
			text4 = (string)obj2;
		}
		catch (Exception)
		{
		}
		if (text4.Contains(text2))
		{
			NotificationManager.Show(string_2);
			UnityEngine.Object.Destroy(this);
			return;
		}
		try
		{
			ValidGameModePatch.bool_0 = true;
			PhotonNetwork.SetMasterClient(PhotonNetwork.LocalPlayer);
			PhotonNetwork.SendAllOutgoingCommands();
			string[] array = text4.Split('|');
			string[] array2 = array;
			string value;
			if (array2.Length >= 3)
			{
				array2[array2.Length - 1] =
					text2 + array2[array2.Length - 1];
				string text5 = string.Join("|", array2);
				value = text5;
			}
			else
			{
				try
				{
					string text6 = PhotonNetworkController.Instance.currentJoinTrigger.networkZone.TrimEnd('|');
					string text7 = GorillaComputer.instance.currentQueue.TrimEnd('|');
					string text8 = text6 + "|" + text7 + text;
					value = text8;
				}
				catch (Exception)
				{
					value = text2 + text4;
				}
			}
			Hashtable propertiesToSet = new Hashtable { { key, value } };
			PhotonNetwork.CurrentRoom.SetCustomProperties(propertiesToSet, null, new WebFlags(0));
			PhotonNetwork.SendAllOutgoingCommands();
			NotificationManager.ShowSuccess(string_4);
		}
		catch (Exception)
		{
			NotificationManager.ShowError(string_5);
		}
		UnityEngine.Object.Destroy(this);
	}
}
