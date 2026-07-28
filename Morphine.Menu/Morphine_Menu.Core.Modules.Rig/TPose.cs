using Morphine_Menu.Core.Attributes;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.Rig;

[Mod("T-Pose", "Rig", "Arms straight out.", false, 11, ModType.Toggle, false)]
internal class TPose : MonoBehaviour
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
		component = offlineVRRig.head.rigTarget;
		Transform obj3 = component.transform;
		component = GorillaTagger.Instance.bodyCollider;
		obj3.rotation = component.transform.rotation;
		component = offlineVRRig.leftHand.rigTarget;
		Transform obj4 = component.transform;
		component = offlineVRRig;
		Vector3 position = component.transform.position;
		component = offlineVRRig;
		obj4.position = position + component.transform.right * -1f;
		component = offlineVRRig.rightHand.rigTarget;
		Transform obj5 = component.transform;
		component = offlineVRRig;
		Vector3 position2 = component.transform.position;
		component = offlineVRRig;
		obj5.position = position2 + component.transform.right * 1f;
		component = offlineVRRig.leftHand.rigTarget;
		Transform obj6 = component.transform;
		component = offlineVRRig;
		obj6.rotation = component.transform.rotation;
		component = offlineVRRig.rightHand.rigTarget;
		Transform obj7 = component.transform;
		component = offlineVRRig;
		obj7.rotation = component.transform.rotation;
		component = offlineVRRig.leftHand.rigTarget;
		component.transform.rotation *= Quaternion.Euler(offlineVRRig.leftHand.trackingRotationOffset);
		component = offlineVRRig.rightHand.rigTarget;
		component.transform.rotation *= Quaternion.Euler(offlineVRRig.rightHand.trackingRotationOffset);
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
