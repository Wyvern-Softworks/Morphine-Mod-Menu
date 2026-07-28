using System.Collections.Generic;
using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Utilities;
using Photon.Pun;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.SuperInfectionCasualMASTERCLIENT;

[Mod("Gadget Aura", "Super Infection/Casual [MASTERCLIENT]", "Spawns gadgets around you.", true, 33, ModType.Action, false)]
internal class GadgetAuraModule : MonoBehaviour
{
	private void OnEnable()
	{
		GameEntityCreateData setActivityIdSignatureToken = default(GameEntityCreateData);
		Vector3 vector = default(Vector3);
		GameEntityCreateData item = setActivityIdSignatureToken;
		Object obj;
		if (!PhotonNetwork.InRoom || !GameUtilities.IsSuperInfectionOrCasualRoom() || !PhotonNetwork.IsMasterClient)
		{
			obj = this;
			Object.Destroy(obj);
			return;
		}
		GameUtilities.InitializeGameEntityPrefabMap();
		List<GameEntityCreateData> list = new List<GameEntityCreateData>();
		Vector3 position = ((Component)GorillaTagger.Instance.offlineVRRig).transform.position;
		string[] string_ = GameUtilities.string_4;
		foreach (string key in string_)
		{
			if (GameUtilities.dictionary_2.ContainsKey(key))
			{
				int entityTypeId = GameUtilities.dictionary_2[key];
				for (int j = 0; j < 100; j++)
				{
					Vector3 vector2 = position;
					float x = vector2.x + Random.Range(-15f, 15f);
					vector2 = position;
					float y = vector2.y + Random.Range(0f, 15f);
					vector2 = position;
					vector = new Vector3(x, y, vector2.z + Random.Range(-15f, 15f));
					item.entityTypeId = entityTypeId;
					vector2 = vector;
					item.position = vector2;
					Quaternion rotation = Random.rotation;
					item.rotation = rotation;
					long createData = 0L;
					item.createData = createData;
					list.Add(item);
				}
			}
		}
		GameUtilities.CreateGameEntities(list);
		obj = this;
		Object.Destroy(obj);
	}
}
