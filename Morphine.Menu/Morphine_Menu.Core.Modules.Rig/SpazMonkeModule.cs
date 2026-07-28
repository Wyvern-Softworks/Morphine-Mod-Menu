using Morphine_Menu.Core.Attributes;
using Photon.Pun;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.Rig;

[Mod("Spaz Monke", "Rig", "Makes your rig spaz out.", false, 4, ModType.Toggle, false)]
internal class SpazMonkeModule : MonoBehaviour
{
	private void Update()
	{
		if (PhotonNetwork.InRoom)
		{
			VRRig offlineVRRig = GorillaTagger.Instance.offlineVRRig;
			if (!(offlineVRRig == null))
			{
				offlineVRRig.headBodyOffset = new Vector3(Random.Range(-0.3f, 0.3f), Random.Range(-0.3f, 0.3f), Random.Range(-0.3f, 0.3f));
			}
		}
	}

	private void OnDisable()
	{
		method_0();
	}

	private void OnDestroy()
	{
		method_0();
	}

	private void method_0()
	{
		if (PhotonNetwork.InRoom)
		{
			VRRig offlineVRRig = GorillaTagger.Instance.offlineVRRig;
			if (offlineVRRig != null)
			{
				offlineVRRig.headBodyOffset = Vector3.zero;
			}
		}
	}
}
