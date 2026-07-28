using BepInEx;
using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Modules.Projectiles;
using Morphine_Menu.Core.Utilities;
using Photon.Pun;
using UnityEngine;
using UnityEngine.XR;

namespace Morphine_Menu.Core.Modules.ProjectilesMOUNTAINS;

[Mod("Poop", "Projectiles [MOUNTAINS]", "Drop brown projectiles.", false, 6, ModType.Toggle, false)]
internal class PoopModule : MonoBehaviour
{
	private float float_0;

	private void Update()
	{
		Color targetTypeAssemblyIDLFLAGFIN = default(Color);
		Vector3 vector3_ = default(Vector3);
		Color color_ = targetTypeAssemblyIDLFLAGFIN;
		if (PhotonNetwork.InRoom)
		{
			bool flag = ((!XRSettings.isDeviceActive) ? UnityInput.Current.GetMouseButton(0) : (ControllerInputPoller.TriggerFloat(XRNode.RightHand) > 0.2f));
			if (flag && ((!GameUtilities.bool_1) ? (Time.time > float_0 + 0.4f) : (Time.time > float_0 + 0.0333f)))
			{
				float_0 = Time.time;
				Vector3 vector3_2 = ((Component)GorillaTagger.Instance.offlineVRRig).transform.position - new Vector3(0f, 0.3f, 0f);
				float z = 0f;
				float y = -1f;
				float x = 0f;
				vector3_ = new Vector3(x, y, z);
				z = 0.1f;
				y = 0.3f;
				x = 0.5f;
				color_ = new Color(x, y, z);
				GameUtilities.LaunchSnowballProjectile(vector3_2, vector3_, color_);
			}
		}
	}
}
