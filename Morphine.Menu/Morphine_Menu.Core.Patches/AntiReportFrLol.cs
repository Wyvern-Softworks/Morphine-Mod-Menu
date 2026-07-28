using HarmonyLib;
using Morphine_Menu.Core.Modules.Safety;
using Morphine_Menu.Core.Utilities;
using Photon.Pun;

namespace Morphine_Menu.Core.Patches;

[HarmonyPatch(typeof(MonkeAgent), "SendReport")]
internal class AntiReportFrLol
{
	public static bool Prefix(string susReason, string susId, string susNick)
	{
		try
		{
			if (PhotonNetwork.InRoom)
			{
				string userId = PhotonNetwork.LocalPlayer.UserId;
				string text = susId;
				if (!(text == userId))
				{
					_ = NetworkSystem.Instance.LocalPlayer.UserId;
				}
			}
			if (ShowReports.bool_0)
			{
				string[] array = new string[5];
				string text = "reporting ";
				int num = 0;
				string[] array2 = array;
				array2[num] = text;
				text = susReason;
				num = 1;
				array2 = array;
				array2[num] = text;
				text = " <color=#888>(";
				num = 2;
				array2 = array;
				array2[num] = text;
				text = susNick;
				num = 3;
				array2 = array;
				array2[num] = text;
				text = ")</color>";
				num = 4;
				array2 = array;
				array2[num] = text;
				NotificationManager.Show(string.Concat(array), 5f);
			}
		}
		catch
		{
			goto IL_00c8;
		}
		return true;
		IL_00c8:
		return false;
	}
}
