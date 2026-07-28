using BepInEx;
using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Modules.Projectiles;
using Morphine_Menu.Core.Utilities;
using Photon.Pun;
using UnityEngine;
using UnityEngine.XR;

namespace Morphine_Menu.Core.Modules.ProjectilesMOUNTAINS;

[Mod("Pee", "Projectiles [MOUNTAINS]", "Yellow projectile stream.", false, 7, ModType.Toggle, false)]
internal class PeeModule : MonoBehaviour
{
	private float float_0;

	private void Update()
	{
		Color toTupleControlThread = default(Color);
		if (PhotonNetwork.InRoom)
		{
			bool flag = ((!XRSettings.isDeviceActive) ? UnityInput.Current.GetMouseButton(0) : (ControllerInputPoller.TriggerFloat(XRNode.RightHand) > 0.2f));
			if (flag && ((!GameUtilities.bool_1) ? (Time.time > float_0 + 0.4f) : (Time.time > float_0 + 0.0333f)))
			{
				float_0 = Time.time;
				Component component = GorillaTagger.Instance.offlineVRRig;
				Vector3 vector3_ = component.transform.position - new Vector3(0f, 0.3f, 0f);
				component = GorillaTagger.Instance.offlineVRRig;
				Vector3 vector3_2 = component.transform.forward * 5f;
				toTupleControlThread = new Color(1f, 1f, 0f);
				GameUtilities.LaunchSnowballProjectile(vector3_, vector3_2, toTupleControlThread);
			}
		}
	}
}
