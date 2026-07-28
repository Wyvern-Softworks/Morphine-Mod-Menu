using System;
using System.Collections;
using System.Collections.Generic;
using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Networking;
using Morphine_Menu.Core.Utilities;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.Overpowered;

[Mod("Punch Fling", "Overpowered", "Flings players you punch (Guardian only).", false, 43, ModType.Toggle, false)]
internal class PunchFling : MonoBehaviour
{
	private Dictionary<int, float> dictionary_0 = new Dictionary<int, float>();

	private Vector3 vector3_0;

	private Vector3 vector3_1;

	private bool bool_0;

	private void Update()
	{
		if (!PhotonNetwork.InRoom)
		{
			return;
		}
		PunchFling punchFling = this;
		if (!punchFling.method_0())
		{
			return;
		}
		VRRig offlineVRRig = GorillaTagger.Instance.offlineVRRig;
		UnityEngine.Object obj = offlineVRRig;
		if (obj == null)
		{
			return;
		}
		Vector3 position = offlineVRRig.rightHandTransform.position;
		Vector3 position2 = offlineVRRig.leftHandTransform.position;
		Vector3 vector = Vector3.zero;
		Vector3 vector2 = Vector3.zero;
		punchFling = this;
		Vector3 vector4;
		if (punchFling.bool_0)
		{
			punchFling = this;
			Vector3 vector3 = punchFling.vector3_0;
			vector4 = position;
			vector = (vector4 - vector3) / Time.deltaTime;
			punchFling = this;
			vector3 = punchFling.vector3_1;
			vector4 = position2;
			vector2 = (vector4 - vector3) / Time.deltaTime;
		}
		vector4 = position;
		PunchFling punchFling2 = this;
		punchFling2.vector3_0 = vector4;
		vector4 = position2;
		punchFling2 = this;
		punchFling2.vector3_1 = vector4;
		punchFling2 = this;
		punchFling2.bool_0 = true;
		object enumerator = ((IEnumerable<VRRig>)VRRigCache.ActiveRigs).GetEnumerator();
		try
		{
			while (((IEnumerator)enumerator).MoveNext())
			{
				VRRig current = ((IEnumerator<VRRig>)enumerator).Current;
				obj = current;
				if (obj == null || current.isOfflineVRRig)
				{
					continue;
				}
				Player photonPlayer = NetworkExtensions.GetPhotonPlayer(current);
				if (photonPlayer == null)
				{
					continue;
				}
				int actorNumber = photonPlayer.ActorNumber;
				punchFling = this;
				if (punchFling.dictionary_0.ContainsKey(actorNumber))
				{
					float time = Time.time;
					punchFling = this;
					if (time < punchFling.dictionary_0[actorNumber] + 0.5f)
					{
						continue;
					}
				}
				Vector3 position3 = ((Component)current).transform.position;
				Vector3 vector3 = position3;
				vector4 = position;
				float num = Vector3.Distance(vector4, vector3);
				vector3 = position3;
				vector4 = position2;
				float num2 = Vector3.Distance(vector4, vector3);
				object obj2 = Vector3.zero;
				bool flag = false;
				if (!(num >= 0.3f) && !(vector.magnitude <= 1f))
				{
					obj2 = vector.normalized * 15f;
					flag = true;
				}
				else if (!(num2 >= 0.3f) && !(vector2.magnitude <= 1f))
				{
					obj2 = vector2.normalized * 15f;
					flag = true;
				}
				if (flag)
				{
					punchFling = this;
					punchFling.dictionary_0[actorNumber] = Time.time;
					int[] int_ = new int[1] { actorNumber };
					PhotonView getView = GorillaTagger.Instance.myVRRig.GetView;
					getView.SendRpc("GrabbedByPlayer", int_, true, false, false);
					getView.SendRpc("DroppedByPlayer", int_, (Vector3)obj2);
					PhotonNetwork.SendAllOutgoingCommands();
					GameUtilities.TriggerHapticFeedback(num < num2, 0.8f, 0.1f);
				}
			}
		}
		finally
		{
			if (enumerator != null)
			{
				((IDisposable)enumerator).Dispose();
			}
		}
	}

	private bool method_0()
	{
		GameObject gameObject = GameObject.Find("GT Systems/GameModeSystem/Gorilla Guardian Manager");
		UnityEngine.Object obj = gameObject;
		if (obj == null)
		{
			return false;
		}
		GorillaGuardianManager component = gameObject.GetComponent<GorillaGuardianManager>();
		obj = component;
		if (obj == null)
		{
			return false;
		}
		return component.IsPlayerGuardian(NetworkSystem.Instance.LocalPlayer);
	}

	private void OnDisable()
	{
		dictionary_0.Clear();
		bool_0 = false;
	}

	private void OnDestroy()
	{
		dictionary_0.Clear();
		bool_0 = false;
	}
}
