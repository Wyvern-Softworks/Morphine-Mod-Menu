using Morphine_Menu.Core.Attributes;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.Rig;

[Mod("Upside Down Head", "Rig", "Flips your head upside down.", false, 5, ModType.Toggle, false)]
internal class UpsideDownHeadModule : MonoBehaviour
{
	private bool bool_0;

	private void Update()
	{
		GorillaTagger.Instance.offlineVRRig.head.trackingRotationOffset.z = 180f;
		bool_0 = false;
	}

	private void OnDisable()
	{
		if (!bool_0)
		{
			bool_0 = true;
			GorillaTagger.Instance.offlineVRRig.head.trackingRotationOffset.z = 0f;
		}
	}
}
