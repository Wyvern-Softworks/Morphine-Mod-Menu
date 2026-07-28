using System;
using System.Collections;
using System.Collections.Generic;
using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Utilities;
using Photon.Pun;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.Overpowered;

[Mod("Crash All", "Overpowered", "Flings all gripping players into quit box. [TARGET MUST GRIP]", false, 37, ModType.Toggle, false)]
internal class CrashAllFling : MonoBehaviour
{
	private bool bool_0;

	private VRRig vrrig_0;

	private NetPlayer netPlayer_0;

	private bool bool_1;

	private Vector3 vector3_0;

	private Vector3 vector3_1;

	private int int_0;

	private int int_1;

	private Vector3 method_0(VRRig vrrig_1)
	{
		GameObject gameObject = GameObject.Find("Environment Objects/TriggerZones_Prefab/JoinRoomTriggers_Prefab/JoinPublicRoom - Clouds");
		UnityEngine.Object obj = gameObject;
		if (obj != null)
		{
			obj = vrrig_1;
			if (obj != null)
			{
				Vector3 normalized = (((Component)vrrig_1).transform.position - gameObject.transform.position).normalized;
				Vector3 vector = normalized;
				float x = vector.x;
				vector = normalized;
				float y = vector.y * 1.4f;
				vector = normalized;
				return new Vector3(x, y, vector.z).normalized;
			}
		}
		return new Vector3(-1f, -1f, -1f).normalized;
	}

	private void Update()
	{
		GameUtilities.TentacleHelper.AdvanceFlingFrame();
		CrashAllFling crashAllFling;
		if (!PhotonNetwork.InRoom)
		{
			crashAllFling = this;
			crashAllFling.method_1();
			return;
		}
		crashAllFling = this;
		CrashAllFling crashAllFling2;
		if (!crashAllFling.bool_0)
		{
			GameUtilities.TentacleHelper.BeginHighFrequencySerialization();
			bool flag = true;
			crashAllFling2 = this;
			crashAllFling2.bool_0 = flag;
		}
		VRRig offlineVRRig = GorillaTagger.Instance.offlineVRRig;
		crashAllFling = this;
		int num;
		if (crashAllFling.int_1 > 0)
		{
			GameUtilities.TentacleHelper.ClearTentacleGrab(offlineVRRig);
			Component component = offlineVRRig;
			GameUtilities.TentacleHelper.MoveRigAndSerialize(offlineVRRig, component.transform.position);
			crashAllFling = this;
			num = crashAllFling.int_1 - 1;
			crashAllFling2 = this;
			crashAllFling2.int_1 = num;
			return;
		}
		crashAllFling = this;
		if (crashAllFling.int_0 > 0)
		{
			crashAllFling = this;
			if (crashAllFling.vrrig_0 != null)
			{
				crashAllFling = this;
				if (crashAllFling.netPlayer_0 != null)
				{
					crashAllFling = this;
					if (crashAllFling.netPlayer_0.InRoom)
					{
						crashAllFling = this;
						NetPlayer netPlayer = crashAllFling.netPlayer_0;
						crashAllFling = this;
						VRRig vrrig_ = crashAllFling.vrrig_0;
						crashAllFling = this;
						GameUtilities.TentacleHelper.ConfigureTentacleGrab(offlineVRRig, netPlayer, vrrig_, crashAllFling.bool_1);
						crashAllFling = this;
						Vector3 vector = crashAllFling.vector3_0;
						crashAllFling = this;
						Vector3 vector2 = vector + crashAllFling.vector3_1 * 3500f;
						crashAllFling = this;
						GameUtilities.TentacleHelper.MoveRigAndSerialize(offlineVRRig, vector2, crashAllFling.int_0 <= 1);
						crashAllFling = this;
						num = crashAllFling.int_0 - 1;
						crashAllFling2 = this;
						crashAllFling2.int_0 = num;
						crashAllFling = this;
						if (crashAllFling.int_0 <= 0)
						{
							GameUtilities.TentacleHelper.ClearTentacleGrab(offlineVRRig);
							crashAllFling = this;
							Vector3 vector3 = crashAllFling.vector3_0;
							crashAllFling = this;
							GameUtilities.TentacleHelper.MoveRigAndSerialize(offlineVRRig, vector3 + crashAllFling.vector3_1 * 3500f, bool_1: true);
							VRRig vRRig = null;
							crashAllFling2 = this;
							crashAllFling2.vrrig_0 = vRRig;
							NetPlayer netPlayer2 = null;
							crashAllFling2 = this;
							crashAllFling2.netPlayer_0 = netPlayer2;
							num = 3;
							crashAllFling2 = this;
							crashAllFling2.int_1 = num;
						}
						return;
					}
				}
			}
		}
		num = 0;
		crashAllFling2 = this;
		crashAllFling2.int_0 = num;
		object enumerator = ((IEnumerable<VRRig>)VRRigCache.ActiveRigs).GetEnumerator();
		try
		{
			while (((IEnumerator)enumerator).MoveNext())
			{
				VRRig current = ((IEnumerator<VRRig>)enumerator).Current;
				if (!current.isLocal && current.Creator != null)
				{
					VRRig vRRig = current;
					if (GameUtilities.TentacleHelper.TryGetPressedHands(vRRig, out var _, out var _))
					{
						vRRig = current;
						crashAllFling2 = this;
						crashAllFling2.vrrig_0 = vRRig;
						NetPlayer netPlayer2 = current.Creator;
						crashAllFling2 = this;
						crashAllFling2.netPlayer_0 = netPlayer2;
						bool flag = GameUtilities.TentacleHelper.IsLeftHandPreferred(current);
						crashAllFling2 = this;
						crashAllFling2.bool_1 = flag;
						Component component = current;
						Vector3 vector4 = GameUtilities.TentacleHelper.GetFlingAnchorPosition(component.transform.position);
						crashAllFling2 = this;
						crashAllFling2.vector3_0 = vector4;
						crashAllFling = this;
						vector4 = crashAllFling.method_0(current);
						crashAllFling2 = this;
						crashAllFling2.vector3_1 = vector4;
						crashAllFling = this;
						NetPlayer netPlayer3 = crashAllFling.netPlayer_0;
						crashAllFling = this;
						VRRig vrrig_2 = crashAllFling.vrrig_0;
						crashAllFling = this;
						GameUtilities.TentacleHelper.ConfigureTentacleGrab(offlineVRRig, netPlayer3, vrrig_2, crashAllFling.bool_1);
						crashAllFling = this;
						GameUtilities.TentacleHelper.MoveRigAndSerialize(offlineVRRig, crashAllFling.vector3_0, bool_1: true);
						num = 12;
						crashAllFling2 = this;
						crashAllFling2.int_0 = num;
						break;
					}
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

	private void method_1()
	{
		if (bool_0)
		{
			try
			{
				VRRig offlineVRRig = GorillaTagger.Instance.offlineVRRig;
				GameUtilities.TentacleHelper.ClearTentacleGrab(offlineVRRig);
				GameUtilities.TentacleHelper.MoveRigAndSerialize(offlineVRRig, ((Component)offlineVRRig).transform.position, bool_1: true);
			}
			catch
			{
			}
			GameUtilities.TentacleHelper.EndHighFrequencySerialization();
		}
		CrashAllFling crashAllFling = this;
		crashAllFling.bool_0 = false;
		crashAllFling = this;
		crashAllFling.int_0 = 0;
		crashAllFling = this;
		crashAllFling.int_1 = 0;
		crashAllFling = this;
		crashAllFling.vrrig_0 = null;
		crashAllFling = this;
		crashAllFling.netPlayer_0 = null;
	}

	private void OnDisable()
	{
		method_1();
	}

	private void OnDestroy()
	{
		method_1();
	}
}
