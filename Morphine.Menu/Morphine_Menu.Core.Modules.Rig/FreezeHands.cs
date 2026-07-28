using Morphine_Menu.Core.Attributes;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.Rig;

[Mod("Freeze Hands", "Rig", "Hands stay frozen while body moves.", false, 15, ModType.Toggle, false)]
internal class FreezeHands : MonoBehaviour
{
	private void Update()
	{
		VRRig offlineVRRig = GorillaTagger.Instance.offlineVRRig;
		((Behaviour)offlineVRRig).enabled = false;
		Component component = offlineVRRig;
		Transform obj = component.transform;
		component = GorillaTagger.Instance.bodyCollider;
		obj.position = component.transform.position + new Vector3(0f, 0.15f, 0f);
		component = offlineVRRig;
		Transform obj2 = component.transform;
		component = GorillaTagger.Instance.bodyCollider;
		obj2.rotation = component.transform.rotation;
	}

	private void OnDisable()
	{
		GorillaTagger instance = GorillaTagger.Instance;
		if ((object)instance != null)
		{
			Object obj = instance.offlineVRRig;
			if (!(obj != null))
			{
				return;
			}
		}
		else
		{
			Object obj = null;
			if (!(obj != null))
			{
				return;
			}
		}
		((Behaviour)GorillaTagger.Instance.offlineVRRig).enabled = true;
	}

	private void OnDestroy()
	{
		GorillaTagger instance = GorillaTagger.Instance;
		if ((object)instance != null)
		{
			Object obj = instance.offlineVRRig;
			if (!(obj != null))
			{
				return;
			}
		}
		else
		{
			Object obj = null;
			if (!(obj != null))
			{
				return;
			}
		}
		((Behaviour)GorillaTagger.Instance.offlineVRRig).enabled = true;
	}
}
