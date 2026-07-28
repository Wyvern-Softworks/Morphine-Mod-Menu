using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Networking;
using Morphine_Menu.Core.Utilities;
using Photon.Pun;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.Overpowered;

[Mod("Snowball Impact Gun", "Overpowered", "Spawns snowball at target head to fling. [MOUNTAINS]", false, 41, ModType.Toggle, false)]
internal class SnowballImpactGun : MonoBehaviour
{
	private void Update()
	{
		Vector3 fridayControlBreak = default(Vector3);
		if (!PhotonNetwork.InRoom)
		{
			GunUtilities.ReleaseGun("SnowballImpactGun");
			return;
		}
		GunUtilities.GunResult gunResult = GunUtilities.ProcessGunInput("SnowballImpactGun", bool_7: true, 0.5f, bool_8: true);
		GunUtilities.GunResult gunResult2 = gunResult;
		if (gunResult2.LockedTarget == null)
		{
			return;
		}
		gunResult2 = gunResult;
		if (!gunResult2.IsShooting)
		{
			return;
		}
		gunResult2 = gunResult;
		if (gunResult2.CanFire)
		{
			GunUtilities.RecordShot("SnowballImpactGun");
			gunResult2 = gunResult;
			VRRig vRRig = NetworkExtensions.GetVRRig(gunResult2.LockedTarget);
			if (!(vRRig == null))
			{
				Vector3 vector3_ = ((Component)vRRig).transform.position + Vector3.up * 0.5f;
				fridayControlBreak = new Vector3(0f, -50f, 0f);
				Color currentProjectileColor = GameUtilities.CurrentProjectileColor;
				GameUtilities.LaunchSnowballProjectile(vector3_, fridayControlBreak, currentProjectileColor);
			}
		}
	}

	private void OnDisable()
	{
		GunUtilities.ReleaseGun("SnowballImpactGun");
	}

	private void OnDestroy()
	{
		GunUtilities.ReleaseGun("SnowballImpactGun");
	}
}
