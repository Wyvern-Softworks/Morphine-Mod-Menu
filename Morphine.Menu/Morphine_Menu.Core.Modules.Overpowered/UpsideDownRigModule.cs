using Morphine_Menu.Core.Attributes;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.Overpowered;

[Mod("Upside Down Rig", "Overpowered", "Flips rig upside down. (Subscription required)", false, 14, ModType.Toggle, false)]
internal class UpsideDownRigModule : MonoBehaviour
{
	public static bool bool_0;

	public static GorillaIK gorillaIK_0;

	public static VRRig vrrig_0;

	public static Quaternion quaternion_0;

	private void OnEnable()
	{
		GorillaTagger instance = GorillaTagger.Instance;
		VRRig vRRig;
		Object obj;
		if ((object)instance != null)
		{
			vRRig = instance.offlineVRRig;
			obj = vRRig;
			if (obj == null)
			{
				goto IL_0049;
			}
		}
		else
		{
			vRRig = null;
			obj = vRRig;
			if (obj == null)
			{
				goto IL_0049;
			}
		}
		vrrig_0 = vRRig;
		gorillaIK_0 = ((Component)vRRig).GetComponent<GorillaIK>();
		obj = gorillaIK_0;
		Behaviour behaviour;
		if (obj == null)
		{
			behaviour = this;
			behaviour.enabled = false;
			return;
		}
		gorillaIK_0.canUseUpdatedIK = true;
		if (gorillaIK_0.boneXforms == null)
		{
			gorillaIK_0.boneXforms = new Transform[84];
		}
		quaternion_0 = gorillaIK_0.bodyInitialRot * Quaternion.AngleAxis(180f, Vector3.right);
		bool_0 = true;
		return;
		IL_0049:
		behaviour = this;
		behaviour.enabled = false;
	}

	private void Update()
	{
		if (bool_0 && !(gorillaIK_0 == null))
		{
			gorillaIK_0.canUseUpdatedIK = true;
			gorillaIK_0.usingUpdatedIK = true;
			gorillaIK_0.targetBodyRot = quaternion_0;
			gorillaIK_0.lerpBodyRot = quaternion_0;
		}
	}

	private void LateUpdate()
	{
		if (!bool_0)
		{
			return;
		}
		Object obj = gorillaIK_0;
		if (obj == null)
		{
			return;
		}
		obj = vrrig_0;
		if (!(obj == null))
		{
			gorillaIK_0.canUseUpdatedIK = true;
			gorillaIK_0.usingUpdatedIK = true;
			gorillaIK_0.targetBodyRot = quaternion_0;
			gorillaIK_0.lerpBodyRot = quaternion_0;
			obj = gorillaIK_0.projectedBodyRotation;
			if (obj != null)
			{
				gorillaIK_0.projectedBodyRotation.localRotation = quaternion_0;
			}
			Component component = vrrig_0;
			Vector3 localScale = component.transform.localScale;
			component = vrrig_0;
			Transform obj2 = component.transform;
			Vector3 vector = localScale;
			float x = vector.x;
			vector = localScale;
			float y = 0f - Mathf.Abs(vector.y);
			vector = localScale;
			obj2.localScale = new Vector3(x, y, vector.z);
		}
	}

	private void OnDisable()
	{
		Object obj = vrrig_0;
		if (obj != null)
		{
			Component component = vrrig_0;
			Vector3 localScale = component.transform.localScale;
			component = vrrig_0;
			Transform obj2 = component.transform;
			Vector3 vector = localScale;
			float x = vector.x;
			vector = localScale;
			float y = Mathf.Abs(vector.y);
			vector = localScale;
			obj2.localScale = new Vector3(x, y, vector.z);
		}
		obj = gorillaIK_0;
		if (obj != null)
		{
			gorillaIK_0.usingUpdatedIK = false;
			gorillaIK_0.ResetIKData();
		}
		bool_0 = false;
		gorillaIK_0 = null;
		vrrig_0 = null;
	}
}
