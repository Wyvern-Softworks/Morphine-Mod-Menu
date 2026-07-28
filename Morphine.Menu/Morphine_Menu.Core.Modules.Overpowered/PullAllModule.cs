using System;
using System.Collections;
using System.Collections.Generic;
using GorillaLocomotion;
using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Utilities;
using Photon.Pun;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.Overpowered;

[Mod("Pull All", "Overpowered", "Pulls all gripping players towards you. [TARGET MUST GRIP]", false, 31, ModType.Toggle, false)]
internal class PullAllModule : MonoBehaviour
{
	private bool bool_0;

	private float float_0;

	private bool bool_1;

	private int int_0;

	private VRRig vrrig_0;

	private NetPlayer netPlayer_0;

	private bool bool_2;

	private Vector3 vector3_0;

	private float float_1;

	private int int_1;

	private List<VRRig> list_0 = new List<VRRig>();

	private void Update()
	{
		GameUtilities.TentacleHelper.AdvanceFlingFrame();
		PullAllModule pullAllModule;
		if (!PhotonNetwork.InRoom)
		{
			pullAllModule = this;
			pullAllModule.method_0();
			return;
		}
		pullAllModule = this;
		float num;
		bool flag;
		PullAllModule pullAllModule2;
		if (!pullAllModule.bool_0)
		{
			GameUtilities.TentacleHelper.BeginHighFrequencySerialization();
			flag = true;
			pullAllModule2 = this;
			pullAllModule2.bool_0 = flag;
			num = 0f;
			pullAllModule2 = this;
			pullAllModule2.float_0 = num;
		}
		VRRig offlineVRRig = GorillaTagger.Instance.offlineVRRig;
		Component component = GTPlayer.Instance;
		Vector3 position = component.transform.position;
		pullAllModule = this;
		bool flag2 = default(bool);
		bool flag3 = default(bool);
		if (pullAllModule.bool_1)
		{
			pullAllModule = this;
			if (pullAllModule.vrrig_0 != null)
			{
				pullAllModule = this;
				if (pullAllModule.netPlayer_0 != null)
				{
					pullAllModule = this;
					if (pullAllModule.netPlayer_0.InRoom)
					{
						if (!GameUtilities.TentacleHelper.ShouldSendThisFrame())
						{
							return;
						}
						pullAllModule = this;
						NetPlayer netPlayer = pullAllModule.netPlayer_0;
						pullAllModule = this;
						VRRig vrrig_ = pullAllModule.vrrig_0;
						pullAllModule = this;
						GameUtilities.TentacleHelper.ConfigureTentacleGrab(offlineVRRig, netPlayer, vrrig_, pullAllModule.bool_2);
						pullAllModule = this;
						component = pullAllModule.vrrig_0;
						Vector3 position2 = component.transform.position;
						Vector3 vector = position;
						Vector3 vector2 = vector - position2;
						float magnitude = vector2.magnitude;
						pullAllModule = this;
						num = pullAllModule.float_1 + 8f * Time.deltaTime;
						pullAllModule2 = this;
						pullAllModule2.float_1 = num;
						pullAllModule = this;
						num = Mathf.Min(pullAllModule.float_1, Mathf.Max(magnitude - 0.5f, 0f));
						pullAllModule2 = this;
						pullAllModule2.float_1 = num;
						Vector3 vector3 = ((magnitude > 0.1f) ? (vector2 / magnitude) : Vector3.forward);
						pullAllModule = this;
						Vector3 vector4 = pullAllModule.vector3_0;
						pullAllModule = this;
						float num2 = pullAllModule.float_1;
						vector = vector3;
						GameUtilities.TentacleHelper.MoveRigAndSerialize(offlineVRRig, vector4 + vector * num2);
						pullAllModule = this;
						int num3 = pullAllModule.int_0 - 1;
						pullAllModule2 = this;
						pullAllModule2.int_0 = num3;
						pullAllModule = this;
						VRRig vRRig2;
						if (pullAllModule.int_0 > 0)
						{
							pullAllModule = this;
							VRRig vRRig = pullAllModule.vrrig_0;
							ref bool reference = ref flag2;
							ref bool reference2 = ref flag3;
							vRRig2 = vRRig;
							if (GameUtilities.TentacleHelper.TryGetPressedHands(vRRig2, out reference2, out reference))
							{
								return;
							}
						}
						GameUtilities.TentacleHelper.ClearTentacleGrab(offlineVRRig);
						pullAllModule = this;
						GameUtilities.TentacleHelper.MoveRigAndSerialize(offlineVRRig, pullAllModule.vector3_0);
						flag = false;
						pullAllModule2 = this;
						pullAllModule2.bool_1 = flag;
						vRRig2 = null;
						pullAllModule2 = this;
						pullAllModule2.vrrig_0 = vRRig2;
						NetPlayer netPlayer2 = null;
						pullAllModule2 = this;
						pullAllModule2.netPlayer_0 = netPlayer2;
						return;
					}
				}
			}
		}
		flag = false;
		pullAllModule2 = this;
		pullAllModule2.bool_1 = flag;
		GameUtilities.TentacleHelper.ClearTentacleGrab(offlineVRRig);
		pullAllModule = this;
		num = pullAllModule.float_0 - Time.deltaTime;
		pullAllModule2 = this;
		pullAllModule2.float_0 = num;
		pullAllModule = this;
		if (!(pullAllModule.float_0 <= 0f))
		{
			return;
		}
		num = 0.5f;
		pullAllModule2 = this;
		pullAllModule2.float_0 = num;
		pullAllModule = this;
		pullAllModule.list_0.Clear();
		object enumerator = ((IEnumerable<VRRig>)VRRigCache.ActiveRigs).GetEnumerator();
		try
		{
			while (((IEnumerator)enumerator).MoveNext())
			{
				VRRig current = ((IEnumerator<VRRig>)enumerator).Current;
				if (!current.isLocal && current.Creator != null)
				{
					ref bool reference = ref flag3;
					ref bool reference2 = ref flag2;
					VRRig vRRig2 = current;
					if (GameUtilities.TentacleHelper.TryGetPressedHands(vRRig2, out reference2, out reference))
					{
						pullAllModule = this;
						pullAllModule.list_0.Add(current);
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
		pullAllModule = this;
		if (pullAllModule.list_0.Count != 0)
		{
			pullAllModule = this;
			int num4 = pullAllModule.int_1 + 1;
			pullAllModule = this;
			int num3 = num4 % pullAllModule.list_0.Count;
			pullAllModule2 = this;
			pullAllModule2.int_1 = num3;
			pullAllModule = this;
			List<VRRig> list = pullAllModule.list_0;
			pullAllModule = this;
			VRRig vRRig3 = list[pullAllModule.int_1];
			if (vRRig3.Creator != null)
			{
				VRRig vRRig2 = vRRig3;
				pullAllModule2 = this;
				pullAllModule2.vrrig_0 = vRRig2;
				NetPlayer netPlayer2 = vRRig3.Creator;
				pullAllModule2 = this;
				pullAllModule2.netPlayer_0 = netPlayer2;
				flag = GameUtilities.TentacleHelper.IsLeftHandPreferred(vRRig3);
				pullAllModule2 = this;
				pullAllModule2.bool_2 = flag;
				component = vRRig3;
				Vector3 vector = GameUtilities.TentacleHelper.GetPullAnchorPosition(component.transform.position);
				pullAllModule2 = this;
				pullAllModule2.vector3_0 = vector;
				num = 0f;
				pullAllModule2 = this;
				pullAllModule2.float_1 = num;
				pullAllModule = this;
				NetPlayer netPlayer3 = pullAllModule.netPlayer_0;
				pullAllModule = this;
				VRRig vrrig_2 = pullAllModule.vrrig_0;
				pullAllModule = this;
				GameUtilities.TentacleHelper.ConfigureTentacleGrab(offlineVRRig, netPlayer3, vrrig_2, pullAllModule.bool_2);
				pullAllModule = this;
				GameUtilities.TentacleHelper.MoveRigAndSerialize(offlineVRRig, pullAllModule.vector3_0, bool_1: true);
				flag = true;
				pullAllModule2 = this;
				pullAllModule2.bool_1 = flag;
				num3 = 30;
				pullAllModule2 = this;
				pullAllModule2.int_0 = num3;
			}
		}
	}

	private void method_0()
	{
		PullAllModule pullAllModule = this;
		if (pullAllModule.bool_0)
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
		PullAllModule pullAllModule2 = this;
		pullAllModule2.bool_0 = false;
		pullAllModule2 = this;
		pullAllModule2.bool_1 = false;
		pullAllModule2 = this;
		pullAllModule2.vrrig_0 = null;
		pullAllModule2 = this;
		pullAllModule2.netPlayer_0 = null;
		pullAllModule = this;
		pullAllModule.list_0.Clear();
	}

	private void OnDisable()
	{
		method_0();
	}

	private void OnDestroy()
	{
		method_0();
	}
}
