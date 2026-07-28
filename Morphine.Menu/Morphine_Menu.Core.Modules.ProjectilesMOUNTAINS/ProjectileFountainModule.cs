using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Modules.Projectiles;
using Morphine_Menu.Core.Utilities;
using Photon.Pun;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.ProjectilesMOUNTAINS;

[Mod("Projectile Fountain", "Projectiles [MOUNTAINS]", "Fountain of projectiles.", false, 4, ModType.Toggle, false)]
internal class ProjectileFountainModule : MonoBehaviour
{
	private float float_0;

	private void Update()
	{
		Vector3 elementCountgetOriginalException = default(Vector3);
		if (PhotonNetwork.InRoom && ((!GameUtilities.bool_1) ? (Time.time > float_0 + 0.4f) : (Time.time > float_0 + 0.0333f)))
		{
			float_0 = Time.time;
			Vector3 position = ((Component)GorillaTagger.Instance.offlineVRRig).transform.position;
			elementCountgetOriginalException = new Vector3(Random.Range(-4f, 4f), Random.Range(21f, 23f), Random.Range(-4f, 4f));
			GameUtilities.LaunchSnowballProjectile(position, elementCountgetOriginalException, GameUtilities.CurrentProjectileColor);
		}
	}
}
