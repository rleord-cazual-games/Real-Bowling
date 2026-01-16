using UnityEngine;

public class pingPongAnim : MonoBehaviour
{
	private Transform thisTransform;

	private float scaleVal;

	private void Start()
	{
		thisTransform = base.transform;
	}

	private void Update()
	{
		scaleVal = 0.7f + (Mathf.Sin(Time.time * 7f) + 1f) * 0.08f;
		thisTransform.localScale = new Vector3(scaleVal, 0.01f, scaleVal);
	}
}
