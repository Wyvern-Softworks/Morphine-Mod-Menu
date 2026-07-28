using System.Collections.Generic;
using GorillaLocomotion;
using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Utilities;
using Photon.Pun;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.SuperInfectionCasualMASTERCLIENT;

[Mod("Gadget Hollow Sphere Medium", "Super Infection/Casual [MASTERCLIENT]", "Spawns medium hollow sphere.", true, 26, ModType.Action, false)]
internal class GadgetHollowSphereMediumModule : MonoBehaviour
{
	private void OnEnable()
	{
		GameEntityCreateData windowTopSystemThreadingTasksTaskSchedulerDebugView = default(GameEntityCreateData);
		Object obj;
		if (!PhotonNetwork.InRoom || !GameUtilities.IsSuperInfectionOrCasualRoom() || !PhotonNetwork.IsMasterClient)
		{
			obj = this;
			Object.Destroy(obj);
			return;
		}
		GameUtilities.InitializeGameEntityPrefabMap();
		Component component = GTPlayer.Instance.headCollider;
		Vector3 position = component.transform.position;
		component = GTPlayer.Instance.headCollider;
		Vector3 vector = position + component.transform.forward * 5f;
		List<GameEntityCreateData> list = new List<GameEntityCreateData>();
		string[] string_ = GameUtilities.string_4;
		foreach (string key in string_)
		{
			if (GameUtilities.dictionary_2.ContainsKey(key))
			{
				int entityTypeId = GameUtilities.dictionary_2[key];
				for (int j = 0; j < 100; j++)
				{
					Vector3 vector2 = Random.onUnitSphere * 2f;
					Vector3 vector3 = vector;
					Vector3 vector4 = vector3 + vector2;
					vector2 = vector4;
					vector3 = vector;
					Quaternion rotation = Quaternion.LookRotation((vector3 - vector2).normalized);
					windowTopSystemThreadingTasksTaskSchedulerDebugView.entityTypeId = entityTypeId;
					vector3 = vector4;
					windowTopSystemThreadingTasksTaskSchedulerDebugView.position = vector3;
					windowTopSystemThreadingTasksTaskSchedulerDebugView.rotation = rotation;
					long createData = 0L;
					windowTopSystemThreadingTasksTaskSchedulerDebugView.createData = createData;
					list.Add(windowTopSystemThreadingTasksTaskSchedulerDebugView);
				}
			}
		}
		GameUtilities.CreateGameEntities(list);
		obj = this;
		Object.Destroy(obj);
	}
}
