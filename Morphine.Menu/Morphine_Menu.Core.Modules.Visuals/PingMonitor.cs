using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Utilities;
using Photon.Pun;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.Visuals;

[Mod("Ping Monitor", "Visuals", "Shows your ping on screen.", false, 18, ModType.Toggle, false)]
internal class PingMonitor : MonoBehaviour
{
	private float float_0;

	private void Update()
	{
		if (Time.time - float_0 >= 1f)
		{
			float_0 = Time.time;
			if (PhotonNetwork.IsConnected)
			{
				int ping = PhotonNetwork.GetPing();
				object obj = ((ping >= 50) ? ((ping >= 150) ? "#f55" : "#ff5") : "#5f5");
				object arg = ping;
				object arg2 = obj;
				string format = "<color={0}>{1}ms</color>";
				string string_ = string.Format(format, arg2, arg);
				format = "Ping";
				NotificationManager.ShowTagged(format, string_, 1.5f);
			}
		}
	}
}
