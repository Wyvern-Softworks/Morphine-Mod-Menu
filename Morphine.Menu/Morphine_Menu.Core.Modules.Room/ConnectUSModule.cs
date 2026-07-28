using Morphine_Menu.Core.Attributes;
using Photon.Pun;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.Room;

[Mod("Connect US", "Room", "Connect to US servers.", true, 2, ModType.Action, false)]
internal class ConnectUSModule : MonoBehaviour
{
	private void OnEnable()
	{
		PhotonNetwork.Disconnect();
		PhotonNetwork.ConnectToRegion("us");
		Object.Destroy(this);
	}
}
