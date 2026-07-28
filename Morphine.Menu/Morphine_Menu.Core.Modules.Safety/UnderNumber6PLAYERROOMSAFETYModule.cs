using Morphine_Menu.Core.Attributes;
using Photon.Pun;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.Safety;

[Mod("<6 PLAYER ROOM SAFETY", "Safety", "Auto-disconnects if room goes from <6 to >6 players", false, 5, ModType.Toggle, false)]
internal class UnderNumber6PLAYERROOMSAFETYModule : MonoBehaviour
{
	private bool bool_0;

	private bool bool_1;

	private void Update()
	{
		if (!PhotonNetwork.InRoom)
		{
			bool_1 = false;
			bool_0 = false;
			return;
		}
		int num = PhotonNetwork.PlayerList.Length;
		if (!bool_1)
		{
			bool_0 = num < 6;
			bool_1 = true;
		}
		else if (bool_0 && num > 6)
		{
			PhotonNetwork.Disconnect();
			bool_1 = false;
			bool_0 = false;
		}
	}

	private void OnDisable()
	{
		bool_1 = false;
		bool_0 = false;
	}
}
