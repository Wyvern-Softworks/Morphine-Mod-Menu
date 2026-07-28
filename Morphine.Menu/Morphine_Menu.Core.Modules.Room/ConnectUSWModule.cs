using Morphine_Menu.Core.Attributes;
using Photon.Pun;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.Room;

[Mod("Connect USW", "Room", "Connect to USW servers.", true, 3, ModType.Action, false)]
internal class ConnectUSWModule : MonoBehaviour
{
	private void OnEnable()
	{
		PhotonNetwork.Disconnect();
		PhotonNetwork.ConnectToRegion("usw");
		Object.Destroy(this);
	}
}
