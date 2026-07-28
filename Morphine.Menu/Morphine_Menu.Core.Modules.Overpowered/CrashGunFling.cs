using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Networking;
using Morphine_Menu.Core.Utilities;
using Photon.Pun;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.Overpowered;

[Mod("Crash Gun", "Overpowered", "Flings target into quit box. [TARGET MUST GRIP]", false, 36, ModType.Toggle, false)]
internal class CrashGunFling : MonoBehaviour
{
	private enum State
	{
		const_0,
		const_1,
		const_2,
		const_3,
		const_4
	}

	private State state_0;

	private int int_0;

	private float float_0;

	private NetPlayer netPlayer_0;

	private VRRig vrrig_0;

	private bool bool_0;

	private Vector3 vector3_0;

	private Vector3 vector3_1;

	private Vector3 method_0()
	{
		GameObject gameObject = GameObject.Find("Environment Objects/TriggerZones_Prefab/JoinRoomTriggers_Prefab/JoinPublicRoom - Clouds");
		Object obj = gameObject;
		if (obj != null)
		{
			obj = vrrig_0;
			if (obj != null)
			{
				Vector3 normalized = (((Component)vrrig_0).transform.position - gameObject.transform.position).normalized;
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
		if (!PhotonNetwork.InRoom)
		{
			method_2();
			return;
		}
		GunUtilities.GunResult gunResult = GunUtilities.ProcessGunInput("CrashGunFling", bool_7: true, 0f, bool_8: true);
		GunUtilities.GunResult gunResult2 = gunResult;
		if (gunResult2.LockedTarget == null)
		{
			if (netPlayer_0 != null)
			{
				method_1();
			}
			return;
		}
		gunResult2 = gunResult;
		NetPlayer netPlayer = NetPlayer.Get(gunResult2.LockedTarget);
		if (netPlayer == null)
		{
			method_1();
			return;
		}
		if (netPlayer_0 == null)
		{
			netPlayer_0 = netPlayer;
			vrrig_0 = NetworkExtensions.GetVRRig(netPlayer_0);
			Object obj = vrrig_0;
			CrashGunFling crashGunFling;
			if (obj == null)
			{
				crashGunFling = this;
				crashGunFling.netPlayer_0 = null;
				return;
			}
			GameUtilities.RaiseNetworkLimitsAndFlush();
			GameUtilities.TentacleHelper.BeginHighFrequencySerialization();
			Component component = vrrig_0;
			vector3_0 = GameUtilities.TentacleHelper.GetFlingAnchorPosition(component.transform.position);
			component = GorillaTagger.Instance.offlineVRRig;
			Vector3 position = component.transform.position;
			component = vrrig_0;
			int num = GameUtilities.TentacleHelper.CalculateFlingIterations(Vector3.Distance(position, component.transform.position));
			State state = ((num > 0) ? State.const_1 : State.const_2);
			crashGunFling = this;
			crashGunFling.state_0 = state;
			int_0 = num;
		}
		if (netPlayer_0 != null && netPlayer_0.InRoom)
		{
			Object obj = vrrig_0;
			if (!(obj == null))
			{
				VRRig offlineVRRig = GorillaTagger.Instance.offlineVRRig;
				switch (state_0)
				{
				case State.const_1:
					GameUtilities.TentacleHelper.ClearTentacleGrab(offlineVRRig);
					if (GameUtilities.TentacleHelper.ShouldSendThisFrame())
					{
						GameUtilities.TentacleHelper.MoveRigAndSerialize(offlineVRRig, vector3_0);
					}
					if (--int_0 <= 0)
					{
						State state = State.const_2;
						CrashGunFling crashGunFling = this;
						crashGunFling.state_0 = state;
					}
					break;
				case State.const_2:
				{
					if (GameUtilities.TentacleHelper.TryGetPressedHands(vrrig_0, out var _, out var _))
					{
						bool_0 = GameUtilities.TentacleHelper.IsLeftHandPreferred(vrrig_0);
						Component component = vrrig_0;
						vector3_0 = GameUtilities.TentacleHelper.GetFlingAnchorPosition(component.transform.position);
						vector3_1 = method_0();
						GameUtilities.TentacleHelper.ConfigureTentacleGrab(offlineVRRig, netPlayer_0, vrrig_0, bool_0);
						GameUtilities.TentacleHelper.MoveRigAndSerialize(offlineVRRig, vector3_0, bool_1: true);
						State state = State.const_3;
						CrashGunFling crashGunFling = this;
						crashGunFling.state_0 = state;
						int_0 = 15;
					}
					else if (GameUtilities.TentacleHelper.ShouldSendThisFrame())
					{
						GameUtilities.TentacleHelper.ClearTentacleGrab(offlineVRRig);
						Component component = vrrig_0;
						vector3_0 = GameUtilities.TentacleHelper.GetFlingAnchorPosition(component.transform.position);
						GameUtilities.TentacleHelper.MoveRigAndSerialize(offlineVRRig, vector3_0);
					}
					break;
				}
				case State.const_3:
					GameUtilities.TentacleHelper.ConfigureTentacleGrab(offlineVRRig, netPlayer_0, vrrig_0, bool_0);
					GameUtilities.TentacleHelper.MoveRigAndSerialize(offlineVRRig, vector3_0 + vector3_1 * 3500f, int_0 <= 1);
					if (--int_0 <= 0)
					{
						GameUtilities.TentacleHelper.ClearTentacleGrab(offlineVRRig);
						GameUtilities.TentacleHelper.MoveRigAndSerialize(offlineVRRig, vector3_0 + vector3_1 * 3500f, bool_1: true);
						float_0 = Time.time + 0.5f;
						State state = State.const_4;
						CrashGunFling crashGunFling = this;
						crashGunFling.state_0 = state;
					}
					break;
				case State.const_4:
					if (Time.time >= float_0)
					{
						Component component = vrrig_0;
						vector3_0 = GameUtilities.TentacleHelper.GetFlingAnchorPosition(component.transform.position);
						State state = State.const_2;
						CrashGunFling crashGunFling = this;
						crashGunFling.state_0 = state;
					}
					break;
				}
				return;
			}
		}
		method_1();
		GunUtilities.ClearLockedTarget("CrashGunFling");
	}

	private void method_1()
	{
		if (netPlayer_0 != null)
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
		CrashGunFling crashGunFling = this;
		crashGunFling.netPlayer_0 = null;
		crashGunFling = this;
		crashGunFling.vrrig_0 = null;
		crashGunFling = this;
		crashGunFling.state_0 = State.const_0;
	}

	private void method_2()
	{
		method_1();
		GunUtilities.ReleaseGun("CrashGunFling");
	}

	private void OnDisable()
	{
		method_2();
	}

	private void OnDestroy()
	{
		method_2();
	}
}
