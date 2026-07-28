using Morphine_Menu.Core.Attributes;
using Photon.Pun;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.Room;

[Mod("Connect EU", "Room", "Connect to EU servers.", true, 4, ModType.Action, false)]
internal class ConnectEUModule : MonoBehaviour
{
	private void OnEnable()
	{
		PhotonNetwork.Disconnect();
		PhotonNetwork.ConnectToRegion("eu");
		Object.Destroy(this);
	}
}
