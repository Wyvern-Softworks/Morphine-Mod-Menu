using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Utilities;
using Photon.Pun;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.Room;

[Mod("Room Info", "Room", "Shows room code and player count.", false, 7, ModType.Toggle, false)]
internal class RoomInfo : MonoBehaviour
{
	private float float_0;

	private void Update()
	{
		if (PhotonNetwork.InRoom && Time.time >= float_0 + 2f)
		{
			float_0 = Time.time;
			string arg = PhotonNetwork.CurrentRoom.Name;
			int num = PhotonNetwork.PlayerList.Length;
			string cloudRegion = PhotonNetwork.CloudRegion;
			NotificationManager.ShowPersistent("Room", $"{arg} | Players: {num} | Region: {cloudRegion}");
		}
	}

	private void OnDisable()
	{
		NotificationManager.ClearPersistent();
	}

	private void OnDestroy()
	{
		NotificationManager.ClearPersistent();
	}
}
