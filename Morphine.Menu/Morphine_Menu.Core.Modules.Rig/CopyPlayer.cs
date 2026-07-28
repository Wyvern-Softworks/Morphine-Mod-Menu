using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Networking;
using Morphine_Menu.Core.Utilities;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.Rig;

[Mod("Copy Player", "Rig", "Mirrors targeted player's rig.", false, 10, ModType.Toggle, false)]
internal class CopyPlayer : MonoBehaviour
{
	private void Update()
	{
		GunUtilities.GunResult gunResult = GunUtilities.ProcessGunInput("CopyPlayer", bool_7: true, 0f, bool_8: true);
		GunUtilities.GunResult gunResult2 = gunResult;
		if (gunResult2.LockedTarget == null)
		{
			method_0();
			return;
		}
		gunResult2 = gunResult;
		VRRig vRRig = NetworkExtensions.GetVRRig(NetPlayer.Get(gunResult2.LockedTarget));
		if (vRRig == null)
		{
			method_0();
			return;
		}
		VRRig offlineVRRig = GorillaTagger.Instance.offlineVRRig;
		((Behaviour)offlineVRRig).enabled = false;
		Component component = offlineVRRig;
		component.transform.position = vRRig.syncPos;
		component = offlineVRRig;
		component.transform.rotation = vRRig.syncRotation;
		component = offlineVRRig.leftHand.rigTarget;
		Transform obj = component.transform;
		component = vRRig.leftHand.rigTarget;
		obj.position = component.transform.position;
		component = offlineVRRig.rightHand.rigTarget;
		Transform obj2 = component.transform;
		component = vRRig.rightHand.rigTarget;
		obj2.position = component.transform.position;
		component = offlineVRRig.leftHand.rigTarget;
		Transform obj3 = component.transform;
		component = vRRig.leftHand.rigTarget;
		obj3.rotation = component.transform.rotation;
		component = offlineVRRig.rightHand.rigTarget;
		Transform obj4 = component.transform;
		component = vRRig.rightHand.rigTarget;
		obj4.rotation = component.transform.rotation;
		component = offlineVRRig.head.rigTarget;
		Transform obj5 = component.transform;
		component = vRRig.head.rigTarget;
		obj5.rotation = component.transform.rotation;
	}

	private void OnDisable()
	{
		GunUtilities.ReleaseGun("CopyPlayer");
		method_0();
	}

	private void OnDestroy()
	{
		GunUtilities.ReleaseGun("CopyPlayer");
		method_0();
	}

	private void method_0()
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
