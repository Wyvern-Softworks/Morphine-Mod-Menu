using GorillaNetworking;
using Morphine_Menu.Core.Attributes;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.Room;

[Mod("Random Room", "Room", "Joins a random public room.", true, 6, ModType.Action, false)]
internal class RandomRoom : MonoBehaviour
{
	private static readonly string string_0 = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";

	private void OnEnable()
	{
		string text = "";
		int num = 0;
		if (num < 4)
		{
			do
			{
				string text2 = text + string_0[Random.Range(0, string_0.Length)];
				text = text2;
				int num2 = num + 1;
				num = num2;
			}
			while (num < 4);
		}
		PhotonNetworkController.Instance.AttemptToJoinSpecificRoom(text, JoinType.Solo);
	}
}
