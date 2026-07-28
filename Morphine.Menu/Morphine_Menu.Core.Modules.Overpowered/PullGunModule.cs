using GorillaLocomotion;
using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Networking;
using Morphine_Menu.Core.Utilities;
using Photon.Pun;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.Overpowered;

[Mod("Pull Gun", "Overpowered", "Moves target towards you. [TARGET MUST GRIP]", false, 30, ModType.Toggle, false)]
internal class PullGunModule : MonoBehaviour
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

	private NetPlayer netPlayer_0;

	private VRRig vrrig_0;

	private bool bool_0;

	private Vector3 vector3_0;

	private float float_0;

	private void Update()
	{
		GameUtilities.TentacleHelper.AdvanceFlingFrame();
		if (!PhotonNetwork.InRoom)
		{
			method_1();
			return;
		}
		GunUtilities.GunResult gunResult = GunUtilities.ProcessGunInput("PullGun", bool_7: true, 0f, bool_8: true);
		GunUtilities.GunResult gunResult2 = gunResult;
		if (gunResult2.LockedTarget == null)
		{
			if (netPlayer_0 != null)
			{
				method_0();
			}
			return;
		}
		gunResult2 = gunResult;
		NetPlayer netPlayer = NetPlayer.Get(gunResult2.LockedTarget);
		if (netPlayer == null)
		{
			method_0();
			return;
		}
		if (netPlayer_0 == null || netPlayer_0.ActorNumber != netPlayer.ActorNumber)
		{
			method_0();
			netPlayer_0 = netPlayer;
			vrrig_0 = NetworkExtensions.GetVRRig(netPlayer_0);
			Object obj = vrrig_0;
			PullGunModule pullGunModule;
			if (obj == null)
			{
				pullGunModule = this;
				pullGunModule.netPlayer_0 = null;
				return;
			}
			GameUtilities.RaiseNetworkLimitsAndFlush();
			GameUtilities.TentacleHelper.BeginHighFrequencySerialization();
			Component component = vrrig_0;
			vector3_0 = GameUtilities.TentacleHelper.GetPullAnchorPosition(component.transform.position);
			float_0 = 0f;
			component = GorillaTagger.Instance.offlineVRRig;
			Vector3 position = component.transform.position;
			component = vrrig_0;
			int num = GameUtilities.TentacleHelper.CalculateFlingIterations(Vector3.Distance(position, component.transform.position));
			State state = ((num > 0) ? State.const_1 : State.const_0);
			pullGunModule = this;
			pullGunModule.state_0 = state;
			int_0 = num;
		}
		if (netPlayer_0 != null && netPlayer_0.InRoom)
		{
			Object obj = vrrig_0;
			if (!(obj == null))
			{
				if (!GameUtilities.TentacleHelper.ShouldSendThisFrame())
				{
					return;
				}
				VRRig offlineVRRig = GorillaTagger.Instance.offlineVRRig;
				bool flag = default(bool);
				bool flag2 = default(bool);
				switch (state_0)
				{
				case State.const_1:
					GameUtilities.TentacleHelper.ClearTentacleGrab(offlineVRRig);
					GameUtilities.TentacleHelper.MoveRigAndSerialize(offlineVRRig, vector3_0);
					if (--int_0 <= 0)
					{
						State state = State.const_0;
						PullGunModule pullGunModule = this;
						pullGunModule.state_0 = state;
					}
					break;
				case State.const_0:
				{
					VRRig vRRig = vrrig_0;
					ref bool bool_ = ref flag;
					ref bool bool_2 = ref flag2;
					VRRig vRRig2 = vRRig;
					if (GameUtilities.TentacleHelper.TryGetPressedHands(vRRig2, out bool_2, out bool_))
					{
						bool_0 = GameUtilities.TentacleHelper.IsLeftHandPreferred(vrrig_0);
						Component component = vrrig_0;
						vector3_0 = GameUtilities.TentacleHelper.GetPullAnchorPosition(component.transform.position);
						GameUtilities.TentacleHelper.ConfigureTentacleGrab(offlineVRRig, netPlayer_0, vrrig_0, bool_0);
						State state = State.const_2;
						PullGunModule pullGunModule = this;
						pullGunModule.state_0 = state;
						int_0 = 3;
						float_0 = 0f;
					}
					else
					{
						GameUtilities.TentacleHelper.ClearTentacleGrab(offlineVRRig);
						Component component = vrrig_0;
						vector3_0 = GameUtilities.TentacleHelper.GetPullAnchorPosition(component.transform.position);
						GameUtilities.TentacleHelper.MoveRigAndSerialize(offlineVRRig, vector3_0);
					}
					break;
				}
				case State.const_2:
					GameUtilities.TentacleHelper.ConfigureTentacleGrab(offlineVRRig, netPlayer_0, vrrig_0, bool_0);
					GameUtilities.TentacleHelper.MoveRigAndSerialize(offlineVRRig, vector3_0, bool_1: true);
					if (--int_0 <= 0)
					{
						float_0 = 0f;
						State state = State.const_3;
						PullGunModule pullGunModule = this;
						pullGunModule.state_0 = state;
					}
					break;
				case State.const_3:
				{
					VRRig vRRig3 = vrrig_0;
					ref bool bool_ = ref flag2;
					ref bool bool_2 = ref flag;
					VRRig vRRig2 = vRRig3;
					if (!GameUtilities.TentacleHelper.TryGetPressedHands(vRRig2, out bool_2, out bool_))
					{
						State state = State.const_4;
						PullGunModule pullGunModule = this;
						pullGunModule.state_0 = state;
						int_0 = 2;
						break;
					}
					GameUtilities.TentacleHelper.ConfigureTentacleGrab(offlineVRRig, netPlayer_0, vrrig_0, bool_0);
					Component component = vrrig_0;
					Vector3 position2 = component.transform.position;
					component = GTPlayer.Instance;
					Vector3 position3 = component.transform.position;
					Vector3 vector = position3 - position2;
					float magnitude = vector.magnitude;
					float_0 += 8f * Time.deltaTime;
					float_0 = Mathf.Min(float_0, Mathf.Max(magnitude - 0.5f, 0f));
					Vector3 vector2 = ((magnitude > 0.1f) ? (vector / magnitude) : Vector3.forward);
					Vector3 vector3 = vector3_0;
					float num2 = float_0;
					position3 = vector2;
					GameUtilities.TentacleHelper.MoveRigAndSerialize(offlineVRRig, vector3 + position3 * num2);
					break;
				}
				case State.const_4:
					GameUtilities.TentacleHelper.ClearTentacleGrab(offlineVRRig);
					GameUtilities.TentacleHelper.MoveRigAndSerialize(offlineVRRig, vector3_0);
					if (--int_0 <= 0)
					{
						Component component = vrrig_0;
						vector3_0 = GameUtilities.TentacleHelper.GetPullAnchorPosition(component.transform.position);
						float_0 = 0f;
						State state = State.const_0;
						PullGunModule pullGunModule = this;
						pullGunModule.state_0 = state;
					}
					break;
				}
				return;
			}
		}
		method_0();
		GunUtilities.ClearLockedTarget("PullGun");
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
		PullGunModule pullGunModule = this;
		pullGunModule.netPlayer_0 = null;
		pullGunModule = this;
		pullGunModule.vrrig_0 = null;
		pullGunModule = this;
		pullGunModule.state_0 = State.const_0;
		pullGunModule = this;
		pullGunModule.float_0 = 0f;
	}

	private void method_1()
	{
		method_0();
		GunUtilities.ReleaseGun("PullGun");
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
