using UnityEngine;

public class animScaleComing : MonoBehaviour
{
	private Transform thisTransform;

	private Transform thisShadowTransform;

	private float animValue;

	private float animVel;

	private float animTarget;

	public bool scaleDown;

	private void Start()
	{
		thisTransform = base.transform;
		thisShadowTransform = base.transform.parent.Find("piecesShadow");
		if (!scaleDown)
		{
			animValue = 0f;
			animTarget = 1f;
			thisTransform.localScale = new Vector3(animValue, animValue, animValue);
			thisShadowTransform.localScale = new Vector3(animValue, animValue, animValue);
		}
		else
		{
			animValue = 2f;
			animTarget = 0f;
			thisTransform.localScale = new Vector3(1f, 1f, 1f);
			thisShadowTransform.localScale = new Vector3(1f, 1f, 1f);
		}
		Object.Destroy(this, 2f);
	}

	private void Update()
	{
		if (!scaleDown)
		{
			animValue = Mathf.SmoothDamp(animValue, animTarget, ref animVel, 0.2f);
		}
		else
		{
			animValue = Mathf.SmoothDamp(animValue, animTarget, ref animVel, 0.4f);
		}
		if (!float.IsNaN(animValue))
		{
			if (!scaleDown)
			{
				thisTransform.localScale = new Vector3(animValue, animValue, animValue);
				thisShadowTransform.localScale = new Vector3(animValue, animValue, animValue);
			}
			else if (animValue <= 1f)
			{
				thisTransform.localScale = new Vector3(animValue, 1f, animValue);
				thisShadowTransform.localScale = new Vector3(animValue, animValue, animValue);
			}
		}
	}
}
