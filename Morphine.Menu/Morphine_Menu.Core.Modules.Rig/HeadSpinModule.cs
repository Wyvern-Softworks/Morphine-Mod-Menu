using Morphine_Menu.Core.Attributes;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.Rig;

[Mod("Head Spin", "Rig", "Spins your head.", false, 3, ModType.Toggle, false)]
internal class HeadSpinModule : MonoBehaviour
{
	private float float_0;

	private void Update()
	{
		float_0 += Time.deltaTime * 500f;
		if (!(float_0 <= 360f))
		{
			float_0 -= 360f;
		}
		VRRig offlineVRRig = GorillaTagger.Instance.offlineVRRig;
		if (offlineVRRig != null && offlineVRRig.head != null)
		{
			offlineVRRig.head.trackingRotationOffset.y = float_0;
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
		GorillaTagger instance = GorillaTagger.Instance;
		VRRig vRRig;
		if ((object)instance != null)
		{
			vRRig = instance.offlineVRRig;
			Object obj = vRRig;
			if (!(obj != null))
			{
				return;
			}
		}
		else
		{
			vRRig = null;
			Object obj = vRRig;
			if (!(obj != null))
			{
				return;
			}
		}
		if (vRRig.head != null)
		{
			vRRig.head.trackingRotationOffset.y = 0f;
		}
	}
}
