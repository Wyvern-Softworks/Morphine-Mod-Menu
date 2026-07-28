using BepInEx;
using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Modules.Projectiles;
using Morphine_Menu.Core.Utilities;
using Photon.Pun;
using UnityEngine;
using UnityEngine.XR;

namespace Morphine_Menu.Core.Modules.ProjectilesMOUNTAINS;

[Mod("Projectile Spammer", "Projectiles [MOUNTAINS]", "Spam projectiles from hand.", false, 2, ModType.Toggle, false)]
internal class ProjectileSpammerModule : MonoBehaviour
{
	private float float_0;

	private void Update()
	{
		if (PhotonNetwork.InRoom)
		{
			bool flag = ((!XRSettings.isDeviceActive) ? UnityInput.Current.GetMouseButton(1) : (ControllerInputPoller.GripFloat(XRNode.RightHand) > 0.2f));
			if (flag && ((!GameUtilities.bool_1) ? (Time.time > float_0 + 0.4f) : (Time.time > float_0 + 0.0333f)))
			{
				float_0 = Time.time;
				GameUtilities.LaunchSnowballProjectile(GorillaTagger.Instance.rightHandTransform.position, Vector3.zero, GameUtilities.CurrentProjectileColor);
			}
		}
	}
}
