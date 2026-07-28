using Morphine_Menu.Core.Attributes;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.Rig;

[Mod("Rigid Arms", "Rig", "Arms don't bend at elbows.", false, 14, ModType.Toggle, false)]
internal class RigidArms : MonoBehaviour
{
	private void Update()
	{
		VRRig offlineVRRig = GorillaTagger.Instance.offlineVRRig;
		Component component = GorillaTagger.Instance.bodyCollider;
		Transform transform = component.transform;
		((Behaviour)offlineVRRig).enabled = false;
		component = offlineVRRig;
		component.transform.position = transform.position + new Vector3(0f, 0.15f, 0f);
		component = offlineVRRig;
		component.transform.rotation = transform.rotation;
		component = offlineVRRig.head.rigTarget;
		Transform obj = component.transform;
		component = GorillaTagger.Instance.headCollider;
		obj.rotation = component.transform.rotation;
		component = offlineVRRig.leftHand.rigTarget;
		component.transform.position = transform.position + transform.right * -0.08f + transform.up * 0.12f;
		component = offlineVRRig.rightHand.rigTarget;
		component.transform.position = transform.position + transform.right * 0.08f + transform.up * 0.12f;
		component = offlineVRRig.leftHand.rigTarget;
		component.transform.rotation = transform.rotation * Quaternion.Euler(0f, 180f, 180f);
		component = offlineVRRig.rightHand.rigTarget;
		component.transform.rotation = transform.rotation * Quaternion.Euler(0f, 180f, 180f);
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
