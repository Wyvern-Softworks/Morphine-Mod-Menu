using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Utilities;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.Movement;

[Mod("Zip To Player", "Movement", "Teleports to targeted player.", false, 10, ModType.Toggle, false)]
internal class ZipToPlayer : MonoBehaviour
{
	private void Update()
	{
		GunUtilities.GunResult gunResult = GunUtilities.ProcessGunInput("ZipToPlayer", bool_7: true, 0.5f);
		GunUtilities.GunResult gunResult2 = gunResult;
		if (!gunResult2.IsActive)
		{
			return;
		}
		gunResult2 = gunResult;
		if (!gunResult2.IsShooting)
		{
			return;
		}
		gunResult2 = gunResult;
		if (!gunResult2.CanFire)
		{
			return;
		}
		gunResult2 = gunResult;
		if (gunResult2.Target != null)
		{
			GunUtilities.RecordShot("ZipToPlayer");
			gunResult2 = gunResult;
			VRRig vRRig = GorillaGameManager.StaticFindRigForPlayer(NetPlayer.Get(gunResult2.Target));
			if (vRRig != null)
			{
				GameUtilities.TeleportLocalPlayer(((Component)vRRig).transform.position + Vector3.up * 0.5f);
			}
		}
	}

	private void OnDisable()
	{
		GunUtilities.ReleaseGun("ZipToPlayer");
	}

	private void OnDestroy()
	{
		GunUtilities.ReleaseGun("ZipToPlayer");
	}
}
