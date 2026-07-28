using GorillaLocomotion;
using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Modules.Projectiles;
using Morphine_Menu.Core.Utilities;
using Photon.Pun;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.ProjectilesMOUNTAINS;

[Mod("Projectile Rain", "Projectiles [MOUNTAINS]", "Rain projectiles from above.", false, 3, ModType.Toggle, false)]
internal class ProjectileRainModule : MonoBehaviour
{
	private float float_0;

	private void Update()
	{
		if (PhotonNetwork.InRoom && ((!GameUtilities.bool_1) ? (Time.time > float_0 + 0.4f) : (Time.time > float_0 + 0.0333f)))
		{
			float_0 = Time.time;
			Vector3 position = ((Component)GTPlayer.Instance).transform.position;
			Vector3 vector = position;
			float x = vector.x + Random.Range(-2f, 2f);
			vector = position;
			float y = vector.y + Random.Range(3f, 4f);
			vector = position;
			GameUtilities.LaunchSnowballProjectile(new Vector3(x, y, vector.z + Random.Range(-2f, 2f)), Vector3.zero, GameUtilities.CurrentProjectileColor);
		}
	}
}
