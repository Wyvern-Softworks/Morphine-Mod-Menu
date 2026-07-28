using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Modules.Projectiles;
using Morphine_Menu.Core.Utilities;
using Photon.Pun;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.ProjectilesMOUNTAINS;

[Mod("Projectile Minigun", "Projectiles [MOUNTAINS]", "Rapid fire projectiles.", false, 1, ModType.Toggle, false)]
internal class ProjectileMinigunModule : MonoBehaviour
{
	private void Update()
	{
		if (!PhotonNetwork.InRoom)
		{
			GunUtilities.ReleaseGun("ProjectileMinigun");
			return;
		}
		GunUtilities.GunResult gunResult = ((!GameUtilities.bool_1) ? GunUtilities.ProcessGunInput("ProjectileMinigun", bool_7: false, 0.4f) : GunUtilities.ProcessGunInput("ProjectileMinigun", bool_7: false, 0.0333f));
		if (gunResult.IsActive && gunResult.IsShooting && gunResult.CanFire && gunResult.Hit.point != Vector3.zero)
		{
			GunUtilities.RecordShot("ProjectileMinigun");
			Vector3 position = GorillaTagger.Instance.rightHandTransform.position;
			Vector3 point = gunResult.Hit.point;
			Vector3 vector = position;
			Vector3 vector2 = point;
			Vector3 vector3 = (vector2 - vector).normalized * GameUtilities.CurrentProjectileSpeed;
			Color currentProjectileColor = GameUtilities.CurrentProjectileColor;
			vector = vector3;
			vector2 = position;
			GameUtilities.LaunchSnowballProjectile(vector2, vector, currentProjectileColor);
		}
	}

	private void OnDisable()
	{
		GunUtilities.ReleaseGun("ProjectileMinigun");
	}

	private void OnDestroy()
	{
		GunUtilities.ReleaseGun("ProjectileMinigun");
	}
}
