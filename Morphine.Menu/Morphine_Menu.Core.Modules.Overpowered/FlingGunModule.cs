using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Networking;
using Morphine_Menu.Core.Utilities;
using Photon.Pun;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.Overpowered;

[Mod("Fling Gun", "Overpowered", "Launches target at max velocity. [TARGET MUST GRIP]", false, 32, ModType.Toggle, false)]
internal class FlingGunModule : MonoBehaviour
{
	private enum State
	{
		const_0,
		const_1,
		const_2,
		const_3,
		const_4
	}

	private static string string_0;

	private static readonly Vector3 vector3_0;

	private State state_0;

	private int int_0;

	private NetPlayer netPlayer_0;

	private VRRig vrrig_0;

	private bool bool_0;

	private Vector3 vector3_1;

	private void Update()
	{
		GameUtilities.TentacleHelper.AdvanceFlingFrame();
		if (!PhotonNetwork.InRoom)
		{
			method_1();
			return;
		}
		GunUtilities.GunResult gunResult = GunUtilities.ProcessGunInput("FlingGun", bool_7: true, 0f, bool_8: true);
		GunUtilities.GunResult gunResult2 = gunResult;
		if (gunResult2.LockedTarget == null)
		{
			if (netPlayer_0 != null)
			{
				method_0();
			}
			return;
		}
		if (state_0 == State.const_4)
		{
			method_0();
			GunUtilities.ClearLockedTarget("FlingGun");
			return;
		}
		gunResult2 = gunResult;
		NetPlayer netPlayer = NetPlayer.Get(gunResult2.LockedTarget);
		if (netPlayer == null)
		{
			method_0();
			return;
		}
		if (netPlayer_0 == null)
		{
			netPlayer_0 = netPlayer;
			vrrig_0 = NetworkExtensions.GetVRRig(netPlayer_0);
			Object obj = vrrig_0;
			FlingGunModule flingGunModule;
			if (obj == null)
			{
				flingGunModule = this;
				flingGunModule.netPlayer_0 = null;
				return;
			}
			GameUtilities.RaiseNetworkLimitsAndFlush();
			GameUtilities.TentacleHelper.BeginHighFrequencySerialization();
			Component component = vrrig_0;
			vector3_1 = GameUtilities.TentacleHelper.GetFlingAnchorPosition(component.transform.position);
			component = GorillaTagger.Instance.offlineVRRig;
			Vector3 position = component.transform.position;
			component = vrrig_0;
			int num = GameUtilities.TentacleHelper.CalculateFlingIterations(Vector3.Distance(position, component.transform.position));
			State state = ((num > 0) ? State.const_1 : State.const_2);
			flingGunModule = this;
			flingGunModule.state_0 = state;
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
						GameUtilities.TentacleHelper.MoveRigAndSerialize(offlineVRRig, vector3_1);
					}
					if (--int_0 <= 0)
					{
						State state = State.const_2;
						FlingGunModule flingGunModule = this;
						flingGunModule.state_0 = state;
					}
					break;
				case State.const_2:
				{
					if (GameUtilities.TentacleHelper.TryGetPressedHands(vrrig_0, out var _, out var _))
					{
						bool_0 = GameUtilities.TentacleHelper.IsLeftHandPreferred(vrrig_0);
						Component component = vrrig_0;
						vector3_1 = GameUtilities.TentacleHelper.GetFlingAnchorPosition(component.transform.position);
						GameUtilities.TentacleHelper.ConfigureTentacleGrab(offlineVRRig, netPlayer_0, vrrig_0, bool_0);
						GameUtilities.TentacleHelper.MoveRigAndSerialize(offlineVRRig, vector3_1, bool_1: true);
						State state = State.const_3;
						FlingGunModule flingGunModule = this;
						flingGunModule.state_0 = state;
						int_0 = 15;
					}
					else if (GameUtilities.TentacleHelper.ShouldSendThisFrame())
					{
						GameUtilities.TentacleHelper.ClearTentacleGrab(offlineVRRig);
						Component component = vrrig_0;
						vector3_1 = GameUtilities.TentacleHelper.GetFlingAnchorPosition(component.transform.position);
						GameUtilities.TentacleHelper.MoveRigAndSerialize(offlineVRRig, vector3_1);
					}
					break;
				}
				case State.const_3:
					GameUtilities.TentacleHelper.ConfigureTentacleGrab(offlineVRRig, netPlayer_0, vrrig_0, bool_0);
					GameUtilities.TentacleHelper.MoveRigAndSerialize(offlineVRRig, vector3_1 + vector3_0 * 1774f, int_0 <= 1);
					if (--int_0 <= 0)
					{
						GameUtilities.TentacleHelper.ClearTentacleGrab(offlineVRRig);
						GameUtilities.TentacleHelper.MoveRigAndSerialize(offlineVRRig, vector3_1 + vector3_0 * 1774f, bool_1: true);
						State state = State.const_4;
						FlingGunModule flingGunModule = this;
						flingGunModule.state_0 = state;
					}
					break;
				}
				return;
			}
		}
		method_0();
		GunUtilities.ClearLockedTarget("FlingGun");
	}

	private void method_0()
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
		FlingGunModule flingGunModule = this;
		flingGunModule.netPlayer_0 = null;
		flingGunModule = this;
		flingGunModule.vrrig_0 = null;
		flingGunModule = this;
		flingGunModule.state_0 = State.const_0;
	}

	private void method_1()
	{
		method_0();
		GunUtilities.ReleaseGun("FlingGun");
	}

	private void OnDisable()
	{
		method_1();
	}

	private void OnDestroy()
	{
		method_1();
	}

	static FlingGunModule()
	{
		char[] array;
		char[] value = (array = new char[8]);
		array[0] = 'F';
		array[1] = 'l';
		array[2] = 'i';
		array[3] = 'n';
		array[4] = 'g';
		array[5] = 'G';
		array[6] = 'u';
		array[7] = 'n';
		string_0 = new string(value);
		vector3_0 = new Vector3(1f, 1f, 1f).normalized;
	}
}
