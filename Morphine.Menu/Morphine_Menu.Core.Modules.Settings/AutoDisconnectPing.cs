using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Utilities;
using Photon.Pun;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.Settings;

[Mod("Auto DC High Ping", "Settings", "Disconnects if ping exceeds 500ms.", false, 21, ModType.Toggle, false)]
internal class AutoDisconnectPing : MonoBehaviour
{
	private float float_0 = -1f;

	private void Update()
	{
		if (!PhotonNetwork.InRoom)
		{
			float_0 = -1f;
		}
		else if (PhotonNetwork.GetPing() > 500)
		{
			if (!(float_0 >= 0f))
			{
				float_0 = Time.time;
			}
			if (Time.time - float_0 >= 3f)
			{
				NotificationManager.Show("Ping > 500ms for 3s, disconnecting...");
				PhotonNetwork.Disconnect();
				float_0 = -1f;
			}
		}
		else
		{
			float_0 = -1f;
		}
	}

	private void OnDisable()
	{
		float_0 = -1f;
	}
}
