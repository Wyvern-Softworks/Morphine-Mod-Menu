using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Modules.Projectiles;
using Morphine_Menu.Core.Utilities;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.ProjectilesMOUNTAINS;

[Mod("Shoot Nearest Player", "Projectiles [MOUNTAINS]", "Shoots at nearest player.", false, 5, ModType.Toggle, false)]
internal class ShootNearestPlayerModule : MonoBehaviour
{
	private float float_0;

	private void Update()
	{
		if (!PhotonNetwork.InRoom)
		{
			return;
		}
		object obj = null;
		float num = float.MaxValue;
		VRRig vRRig = GorillaGameManager.instance.FindPlayerVRRig(PhotonNetwork.LocalPlayer);
		Player[] playerListOthers = PhotonNetwork.PlayerListOthers;
		Object obj2;
		foreach (Player player in playerListOthers)
		{
			VRRig vRRig2 = GorillaGameManager.instance.FindPlayerVRRig(player);
			obj2 = vRRig2;
			if (!(obj2 != null))
			{
				continue;
			}
			obj2 = vRRig;
			if (obj2 != null)
			{
				Component component = vRRig;
				Vector3 position = component.transform.position;
				component = vRRig2;
				float num2 = Vector3.Distance(position, component.transform.position);
				if (!(num2 >= num))
				{
					num = num2;
					obj = vRRig2;
				}
			}
		}
		obj2 = (Object)obj;
		if (obj2 != null && ((!GameUtilities.bool_1) ? (Time.time > float_0 + 0.4f) : (Time.time > float_0 + 0.0333f)))
		{
			float_0 = Time.time;
			Vector3 position2 = GorillaTagger.Instance.rightHandTransform.position;
			Component component = (Component)obj;
			Vector3 position3 = component.transform.position;
			Vector3 vector = position2;
			Vector3 vector2 = position3;
			Vector3 vector3 = (vector2 - vector).normalized * GameUtilities.CurrentProjectileSpeed;
			Color currentProjectileColor = GameUtilities.CurrentProjectileColor;
			vector = vector3;
			vector2 = position2;
			GameUtilities.LaunchSnowballProjectile(vector2, vector, currentProjectileColor);
		}
	}
}
