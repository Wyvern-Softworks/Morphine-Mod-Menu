using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Utilities;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.ExperimentalOverpoweredD;

[Mod("Set Master Client [USE ANTIBAN]", "Experimental Overpowered [D?]", "Sets you as master.", true, 8, ModType.Action, false)]
internal class SetMasterClientUSEANTIBANModule : MonoBehaviour
{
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
		if (PhotonNetwork.InRoom && !PhotonNetwork.IsMasterClient)
		{
			GameUtilities.BroadcastSplashEffect();
			PhotonNetwork.SetMasterClient(PhotonNetwork.LocalPlayer);
		}
		obj = this;
		Object.Destroy(obj);
	}
}
