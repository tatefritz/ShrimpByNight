using UnityEngine;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class WinScript : MonoBehaviour
{
	[Header("UI Reference")]
	[Tooltip("Drag your UI Image GameObject here.")]
	public GameObject image1;
	public GameObject image2;
	private Image img1_comp;
	private Image img2_comp;

	[Header("Settings")]
	[Tooltip("Time in seconds the player needs to survive.")]
	public float survivalTimeRequired = 60f;
	
	public GameObject player;
	private WaterCapacity player_water;

	private bool hasSurvived = false;
	private float anim_frame = 0;

	void Start()
	{
		img1_comp = image1.GetComponent<Image>();
		player_water = player.GetComponent<WaterCapacity>();

		// Make sure the image is hidden when the game starts
		if (image1 != null && image2 != null)
		{
			image1.SetActive(false);
			image2.SetActive(false);
		}
		else
		{
			Debug.LogWarning("Victory Image reference is not assigned in the Inspector!");
		}
	}

	void Update()
	{
		// Only run when on a positive frame.
		if (anim_frame <= 0) return;
		anim_frame += 1*Time.deltaTime;
		
		//Fade image1 in from second 1-2 (idk why it's like this but it works)
		if (anim_frame <= 2) img1_comp.color = new Color(1f , 1f , 1f, anim_frame-1);
		if (anim_frame >= 3) image2.SetActive(true);
		
		// Fade first image out from sec 4-7
		if (anim_frame >= 4 && anim_frame < 7) {img1_comp.color = new Color(1f, 1f , 1f, 1f - ((anim_frame-4)/3));}

		// Reset the game after second 10
		if (anim_frame > 10) SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
	}

	public void TriggerSurvival()
	{
		if (hasSurvived == true) return;
		hasSurvived = true;
		
		image1.SetActive(true);

		anim_frame += 1*Time.deltaTime;
		player_water.setLeak(0.0f);

		anim_frame++;
	}
}