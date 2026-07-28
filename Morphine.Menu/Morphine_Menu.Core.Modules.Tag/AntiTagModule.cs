using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Utilities;
using Morphine_Menu_Mat;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.Tag;

[Mod("Anti Tag", "Tag", "Prevents getting tagged.", false, 4, ModType.Toggle, false)]
internal class AntiTagModule : MonoBehaviour
{
	private float float_0 = -1f;

	private bool bool_0;

	private bool bool_1;

	private void Update()
	{
		if (!PhotonNetwork.InRoom || PhotonNetwork.IsMasterClient)
		{
			return;
		}
		float num = (bool_1 ? 4f : 2f);
		object obj = null;
		float num2 = float.MaxValue;
		VRRig offlineVRRig = GorillaTagger.Instance.offlineVRRig;
		object obj2 = null;
		Player[] playerListOthers = PhotonNetwork.PlayerListOthers;
		Object obj3;
		foreach (Player player in playerListOthers)
		{
			if (!GameUtilities.CanPlayerTag(player, PhotonNetwork.LocalPlayer))
			{
				continue;
			}
			VRRig vRRigFor = MatBridge.GetVRRigFor(player);
			obj3 = vRRigFor;
			if (!(obj3 == null))
			{
				Component component = offlineVRRig;
				float a = Vector3.Distance(component.transform.position, vRRigFor.rightHandTransform.position);
				component = offlineVRRig;
				float b = Vector3.Distance(component.transform.position, vRRigFor.leftHandTransform.position);
				float num3 = Mathf.Min(a, b);
				if (!(num3 >= num2))
				{
					num2 = num3;
					obj = vRRigFor;
					obj2 = player;
				}
			}
		}
		obj3 = (Object)obj;
		if (obj3 != null && obj2 != null && num2 <= num)
		{
			bool_1 = true;
			if (!(float_0 >= 0f))
			{
				float_0 = Time.time;
			}
			GameUtilities.SetPhotonSerializeTick(9999f);
			if (!(Time.time > float_0 + 0.1f) && bool_0)
			{
				return;
			}
			float_0 = Time.time;
			bool_0 = true;
			Component component = (Component)obj;
			GameUtilities.SendRigPositionToPlayers(component.transform.position + new Vector3(0f, -15f, 0f), new int[1] { PhotonNetwork.MasterClient.ActorNumber });
			component = offlineVRRig;
			Vector3 position = component.transform.position;
			playerListOthers = PhotonNetwork.PlayerListOthers;
			foreach (Player player2 in playerListOthers)
			{
				if (player2 != PhotonNetwork.MasterClient)
				{
					GameUtilities.SendRigPositionToPlayers(position, new int[1] { player2.ActorNumber });
				}
			}
			PhotonNetwork.SendAllOutgoingCommands();
		}
		else if (bool_1)
		{
			bool_1 = false;
			float_0 = -1f;
			bool_0 = false;
			GameUtilities.SetPhotonSerializeTick(1000f);
			PhotonNetwork.SendAllOutgoingCommands();
		}
	}

	private void OnDisable()
	{
		GameUtilities.SetPhotonSerializeTick(1000f);
		float_0 = -1f;
		bool_0 = false;
		bool_1 = false;
	}

	private void OnDestroy()
	{
		GameUtilities.SetPhotonSerializeTick(1000f);
		float_0 = -1f;
		bool_0 = false;
		bool_1 = false;
	}
}
