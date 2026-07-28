using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Utilities;
using Morphine_Menu.Interface;
using Morphine_Menu_Mat;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.Tag;

[Mod("Tag Self", "Tag", "Gets yourself tagged.", false, 3, ModType.Toggle, false)]
internal class TagSelfModule : MonoBehaviour
{
	private float float_0 = -1f;

	private bool bool_0;

	private bool bool_1;

	private void OnEnable()
	{
		if (!PhotonNetwork.InRoom)
		{
			method_2();
			return;
		}
		if (MatBridge.IsInfected(PhotonNetwork.LocalPlayer))
		{
			method_2();
			return;
		}
		float_0 = -1f;
		bool_0 = false;
		bool_1 = true;
	}

	private void Update()
	{
		if (bool_1)
		{
			if (!PhotonNetwork.InRoom)
			{
				method_2();
			}
			else if (MatBridge.IsInfected(PhotonNetwork.LocalPlayer))
			{
				GameUtilities.SetPhotonSerializeTick(1000f);
				method_2();
			}
			else if (PhotonNetwork.IsMasterClient)
			{
				method_0();
				method_2();
			}
			else
			{
				method_1();
			}
		}
	}

	private void method_0()
	{
		object obj = null;
		Player[] playerList = PhotonNetwork.PlayerList;
		foreach (Player player in playerList)
		{
			if (GameUtilities.CanPlayerTag(player, PhotonNetwork.LocalPlayer))
			{
				obj = player;
				break;
			}
		}
		if (obj != null && PhotonNetwork.LocalPlayer != obj)
		{
			GorillaGameManager.instance.AddLastTagged(PhotonNetwork.LocalPlayer, (Player)obj);
		}
		GorillaTagManager gorillaTagManager = GameUtilities.GetTagManager();
		if (gorillaTagManager != null)
		{
			gorillaTagManager.AddInfectedPlayer(PhotonNetwork.LocalPlayer);
		}
	}

	private void method_1()
	{
		object obj = null;
		float num = float.MaxValue;
		VRRig offlineVRRig = GorillaTagger.Instance.offlineVRRig;
		object obj2 = null;
		Player[] playerListOthers = PhotonNetwork.PlayerListOthers;
		Object obj3;
		Component component;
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
				component = offlineVRRig;
				Vector3 position = component.transform.position;
				component = vRRigFor;
				float num2 = Vector3.Distance(position, component.transform.position);
				if (!(num2 >= num))
				{
					num = num2;
					obj = vRRigFor;
					obj2 = player;
				}
			}
		}
		obj3 = (Object)obj;
		if (obj3 == null || obj2 == null)
		{
			return;
		}
		if (!(float_0 >= 0f))
		{
			float_0 = Time.time;
		}
		if (!(Time.time > float_0 + 0.1f) && bool_0)
		{
			return;
		}
		float_0 = Time.time;
		bool_0 = true;
		GameUtilities.SetPhotonSerializeTick(9999f);
		Vector3 vector = ((VRRig)obj).rightHandTransform.position + new Vector3(0f, 0.4f, 0f);
		int[] int_ = new int[1] { PhotonNetwork.MasterClient.ActorNumber };
		Vector3 vector3_ = vector;
		GameUtilities.SendRigPositionToPlayers(vector3_, int_);
		int_ = new int[1] { ((Player)obj2).ActorNumber };
		vector3_ = vector;
		GameUtilities.SendRigPositionToPlayers(vector3_, int_);
		component = offlineVRRig;
		Vector3 position2 = component.transform.position;
		playerListOthers = PhotonNetwork.PlayerListOthers;
		foreach (Player player2 in playerListOthers)
		{
			if (player2 != PhotonNetwork.MasterClient && player2 != obj2)
			{
				int_ = new int[1] { player2.ActorNumber };
				vector3_ = position2;
				GameUtilities.SendRigPositionToPlayers(vector3_, int_);
			}
		}
		PhotonNetwork.SendAllOutgoingCommands();
	}

	private void method_2()
	{
		GameUtilities.SetPhotonSerializeTick(1000f);
		float_0 = -1f;
		bool_0 = false;
		bool_1 = false;
		Object.Destroy(this);
		BundleManager.RefreshMenu();
		ModConfiguration.SaveIfEnabled();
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
