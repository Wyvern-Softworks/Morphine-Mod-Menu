using System.Collections.Generic;
using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Utilities;
using Photon.Pun;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.SuperInfectionCasualMASTERCLIENT;

[Mod("Crash All", "Super Infection/Casual [MASTERCLIENT]", "Crashes all players.", true, 30, ModType.Action, false)]
internal class CrashAllModule : MonoBehaviour
{
	private void OnEnable()
	{
		GameEntityCreateData topWdiDiagnostic = default(GameEntityCreateData);
		Vector3 iClientResponseChannelSinkStackSingleTypeInfo = default(Vector3);
		GameEntityCreateData item = topWdiDiagnostic;
		Object obj;
		if (!PhotonNetwork.InRoom || !GameUtilities.IsSuperInfectionOrCasualRoom() || !PhotonNetwork.IsMasterClient)
		{
			obj = this;
			Object.Destroy(obj);
			return;
		}
		GameUtilities.InitializeGameEntityPrefabMap();
		iClientResponseChannelSinkStackSingleTypeInfo = new Vector3(-61.9586f, 230.2118f, -61.7674f);
		List<GameEntityCreateData> list = new List<GameEntityCreateData>();
		string[] string_ = GameUtilities.string_4;
		foreach (string key in string_)
		{
			if (GameUtilities.dictionary_2.ContainsKey(key))
			{
				int entityTypeId = GameUtilities.dictionary_2[key];
				for (int j = 0; j < 100; j++)
				{
					item.entityTypeId = entityTypeId;
					Vector3 position = iClientResponseChannelSinkStackSingleTypeInfo;
					item.position = position;
					Quaternion rotation = Quaternion.LookRotation(Vector3.down);
					item.rotation = rotation;
					long createData = 0L;
					item.createData = createData;
					list.Add(item);
				}
			}
		}
		GameUtilities.CreateGameEntities(list, null, bool_5: true);
		obj = this;
		Object.Destroy(obj);
	}
}
