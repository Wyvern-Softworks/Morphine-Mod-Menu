using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Utilities;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.Movement;

[Mod("Teleport Gun", "Movement", "Grip + trigger to teleport", false, 3, ModType.Toggle, false)]
internal class TeleportGunModule : MonoBehaviour
{
	private void Update()
	{
		GunUtilities.GunResult gunResult = GunUtilities.ProcessGunInput("TeleportGun", bool_7: false, 0.5f);
		if (gunResult.IsActive && gunResult.IsShooting && gunResult.CanFire && gunResult.Hit.point != Vector3.zero)
		{
			GunUtilities.RecordShot("TeleportGun");
			GameUtilities.TeleportLocalPlayer(gunResult.Hit.point + Vector3.up * 0.5f);
		}
	}

	private void OnDisable()
	{
		GunUtilities.ReleaseGun("TeleportGun");
	}

	private void OnDestroy()
	{
		GunUtilities.ReleaseGun("TeleportGun");
	}
}
