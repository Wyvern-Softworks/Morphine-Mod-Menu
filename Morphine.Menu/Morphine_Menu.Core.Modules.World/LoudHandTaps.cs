using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Networking;
using Morphine_Menu.Core.Utilities;
using Photon.Pun;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.World;

[Mod("Loud Hand Taps", "World", "Hand taps at max volume.", false, 8, ModType.Toggle, false)]
internal class LoudHandTaps : MonoBehaviour
{
	private float float_0;

	private bool bool_0;

	private void Update()
	{
		if (PhotonNetwork.InRoom && Time.time >= float_0 + 0.05f)
		{
			float_0 = Time.time;
			PhotonView getView = GorillaTagger.Instance.myVRRig.GetView;
			object[] object_ = new object[3] { 66, bool_0, 999999f };
			getView.SendRpc("RPC_PlayHandTap", RpcTarget.All, object_);
			bool_0 = !bool_0;
			GameUtilities.FlushOutgoingCommands();
		}
	}
}
