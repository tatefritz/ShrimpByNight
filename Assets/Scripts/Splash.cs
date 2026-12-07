using TMPro;
using UnityEngine;

public class Splash : MonoBehaviour
{
	public TextAsset splashText;
	private Transform trans;
	private float scaleCycle = 0;
	private float delta;

	void Start()
	{
		trans = GetComponent<Transform>();
		TextMeshProUGUI tmp = GetComponent<TextMeshProUGUI>();

		string[] fullText = splashText.text.Split(
			new[] { "\r\n", "\n", "\r" },
			System.StringSplitOptions.RemoveEmptyEntries
		);

		tmp.text = fullText[Random.Range(0, fullText.Length)];
	}

	void Update()
	{
		scaleCycle = (scaleCycle + Time.deltaTime*1) % 5;
		if (scaleCycle < 2.5) delta = (scaleCycle/5)+1;
		if (scaleCycle > 2.5) delta = (1 - scaleCycle/5)+1;
		trans.localScale = new Vector3(delta, delta, delta);
	}
}