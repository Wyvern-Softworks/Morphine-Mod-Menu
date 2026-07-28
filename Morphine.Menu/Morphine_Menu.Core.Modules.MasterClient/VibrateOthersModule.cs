using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Utilities;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.Masterclient;

[Mod("Vibrate Others", "Masterclient", "Vibrates all other players.", false, 1, ModType.Toggle, false)]
internal class VibrateOthersModule : MonoBehaviour
{
	private float float_0;

	private void Update()
	{
		if (PhotonNetwork.InRoom && PhotonNetwork.IsMasterClient && !(Time.time <= float_0 + 0.5f))
		{
			float_0 = Time.time;
			RaiseEventOptions raiseEventOptions2;
			RaiseEventOptions raiseEventOptions = (raiseEventOptions2 = new RaiseEventOptions());
			raiseEventOptions2.Receivers = ReceiverGroup.Others;
			raiseEventOptions2 = raiseEventOptions;
			GameUtilities.SendStatusEffect(1, raiseEventOptions2);
		}
	}
}
