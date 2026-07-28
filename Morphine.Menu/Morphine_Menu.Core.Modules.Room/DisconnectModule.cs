using Morphine_Menu.Core.Attributes;
using Photon.Pun;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.Room;

[Mod("Disconnect", "Room", "Leaves the current lobby.", false, 0, ModType.Action, false)]
internal class DisconnectModule : MonoBehaviour
{
	private void OnEnable()
	{
		if (PhotonNetwork.InRoom)
		{
			NetworkSystem.Instance.ReturnToSinglePlayer();
		}
	}
}
