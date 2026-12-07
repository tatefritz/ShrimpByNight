using UnityEngine;

public class WinArea : MonoBehaviour
{
	[SerializeField] private GameObject winScreen;
	private WinScript winScript;

	void Start()
	{
		winScript = winScreen.GetComponent<WinScript>();
	}

	public void OnTriggerStay2D(Collider2D other)
	{
		if (winScript == null) return;

		if (other.CompareTag("Player"))
		{
			winScript.TriggerSurvival();
		}
	}
}
