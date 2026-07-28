using System.Collections.Generic;
using GorillaLocomotion;
using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Utilities;
using Photon.Pun;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.SuperInfectionCasualMASTERCLIENT;

[Mod("Flashing Sphere", "Super Infection/Casual [MASTERCLIENT]", "Rapidly spawns flashing sphere.", false, 29, ModType.Toggle, false)]
internal class FlashingSphereModule : MonoBehaviour
{
	private float float_0;

	private static readonly string[] string_0 = new string[4] { "SI_Resource_WeirdGear", "SI_Resource_BouncySand", "SI_Resource_FloppyMetal", "SI_Resource_VibratingSpring" };

	private void Update()
	{
		GameEntityCreateData securityContextSwitchergetShouldExitCurrentIteration = default(GameEntityCreateData);
		if (!PhotonNetwork.InRoom || !GameUtilities.IsSuperInfectionOrCasualRoom() || !PhotonNetwork.IsMasterClient)
		{
			return;
		}
		GameUtilities.InitializeGameEntityPrefabMap();
		GameUtilities.DestroyAllGameEntities();
		if (Time.time <= float_0 + 0.07f)
		{
			return;
		}
		float_0 = Time.time;
		Component component = GTPlayer.Instance.headCollider;
		Vector3 position = component.transform.position;
		component = GTPlayer.Instance.headCollider;
		Vector3 vector = position + component.transform.forward * 5f;
		List<GameEntityCreateData> list = new List<GameEntityCreateData>();
		string[] array = string_0;
		foreach (string key in array)
		{
			if (GameUtilities.dictionary_2.ContainsKey(key))
			{
				int entityTypeId = GameUtilities.dictionary_2[key];
				for (int j = 0; j < 10; j++)
				{
					Vector3 vector2 = Random.onUnitSphere * 1f;
					Vector3 vector3 = vector;
					Vector3 vector4 = vector3 + vector2;
					vector2 = vector4;
					vector3 = vector;
					Quaternion rotation = Quaternion.LookRotation((vector3 - vector2).normalized);
					securityContextSwitchergetShouldExitCurrentIteration.entityTypeId = entityTypeId;
					vector3 = vector4;
					securityContextSwitchergetShouldExitCurrentIteration.position = vector3;
					securityContextSwitchergetShouldExitCurrentIteration.rotation = rotation;
					long createData = 0L;
					securityContextSwitchergetShouldExitCurrentIteration.createData = createData;
					list.Add(securityContextSwitchergetShouldExitCurrentIteration);
				}
			}
		}
		GameUtilities.CreateGameEntities(list);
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
