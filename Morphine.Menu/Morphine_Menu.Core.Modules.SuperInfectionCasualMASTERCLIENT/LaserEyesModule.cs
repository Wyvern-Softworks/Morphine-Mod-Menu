using System.Collections.Generic;
using GorillaLocomotion;
using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Networking;
using Morphine_Menu.Core.Utilities;
using Photon.Pun;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.SuperInfectionCasualMASTERCLIENT;

[Mod("Laser Eyes", "Super Infection/Casual [MASTERCLIENT]", "Shoots lasers from your eyes.", false, 28, ModType.Toggle, false)]
internal class LaserEyesModule : MonoBehaviour
{
	private float float_0;

	private void Update()
	{
		Vector3 vector = default(Vector3);
		Vector3 direction = default(Vector3);
		Vector3 direction2 = vector;
		if (!PhotonNetwork.InRoom || !GameUtilities.IsSuperInfectionOrCasualRoom() || !PhotonNetwork.IsMasterClient)
		{
			return;
		}
		GameUtilities.InitializeGameEntityPrefabMap();
		if (!GameUtilities.dictionary_2.ContainsKey("SI_Resource_VibratingSpring"))
		{
			return;
		}
		GameUtilities.DestroyAllGameEntities();
		if (Time.time <= float_0 + 0.1f)
		{
			return;
		}
		float_0 = Time.time;
		GameEntityManager gameEntityManager = GameUtilities.GetSuperInfectionEntityManager();
		Object obj = (Object)(object)gameEntityManager;
		if (obj == null)
		{
			return;
		}
		SuperInfectionManager activeSuperInfectionManager = SuperInfectionManager.activeSuperInfectionManager;
		if ((object)activeSuperInfectionManager != null)
		{
			obj = activeSuperInfectionManager.zoneSuperInfection;
			if (obj != null)
			{
				goto IL_00e2;
			}
		}
		else
		{
			obj = null;
			if (obj != null)
			{
				goto IL_00e2;
			}
		}
		goto IL_00f1;
		IL_00f1:
		gameEntityManager.SetZoneState(GameEntityManager.ZoneState.Active);
		int num = GameUtilities.dictionary_2["SI_Resource_VibratingSpring"];
		float x = 0.07f;
		direction = new Vector3(x, 0f, -0.2f);
		x = -0.07f;
		direction2 = new Vector3(x, 0f, -0.2f);
		Component component = GTPlayer.Instance.headCollider;
		Vector3 position = component.transform.position;
		component = GTPlayer.Instance.headCollider;
		Vector3 forward = component.transform.forward;
		component = GTPlayer.Instance.headCollider;
		Transform transform = component.transform;
		Vector3 vector2 = position + transform.TransformDirection(direction);
		Vector3 vector3 = position + transform.TransformDirection(direction2);
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		List<long> list3 = new List<long>();
		List<int> list4 = new List<int>();
		List<long> list5 = new List<long>();
		for (int i = 0; i < 25; i++)
		{
			float num2 = (float)i * 0.2f;
			x = num2;
			Vector3 vector4 = forward;
			Vector3 vector5 = vector4 * x;
			vector4 = vector2;
			Vector3 vector6 = vector4 + vector5;
			x = num2;
			vector4 = forward;
			vector5 = vector4 * x;
			vector4 = vector3;
			Vector3 vector7 = vector4 + vector5;
			vector4 = forward;
			Quaternion quaternion = Quaternion.LookRotation(vector4) * Quaternion.Euler(90f, 0f, 0f);
			int num3 = 1 + gameEntityManager.FactoryGetBuiltInEntityCountById(num);
			list.Add(gameEntityManager.CreateNetId(num3));
			list2.Add(num);
			vector4 = vector6;
			list3.Add(BitPackUtils.PackWorldPosForNetwork(vector4));
			Quaternion q = quaternion;
			list4.Add(BitPackUtils.PackQuaternionForNetwork(q));
			list5.Add(0L);
			list.Add(gameEntityManager.CreateNetId(num3 + 1));
			list2.Add(num);
			vector4 = vector7;
			list3.Add(BitPackUtils.PackWorldPosForNetwork(vector4));
			q = quaternion;
			list4.Add(BitPackUtils.PackQuaternionForNetwork(q));
			list5.Add(0L);
		}
		PhotonView photonView = gameEntityManager.photonView;
		object[] object_ = new object[5]
		{
			list.ToArray(),
			list2.ToArray(),
			list3.ToArray(),
			list4.ToArray(),
			list5.ToArray()
		};
		photonView.SendRpc("CreateItemRPC", RpcTarget.All, object_);
		return;
		IL_00e2:
		SuperInfectionManager.activeSuperInfectionManager.zoneSuperInfection.OnZoneInit();
		goto IL_00f1;
	}

	private void OnDisable()
	{
		GameUtilities.DestroyAllGameEntities();
	}

	private void OnDestroy()
	{
		GameUtilities.DestroyAllGameEntities();
	}
}
