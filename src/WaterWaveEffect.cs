using UnityEngine;

public class WaterWaveEffect : PostEffectsBase
{
	public float distanceFactor = 60f;

	public float timeFactor = -30f;

	public float totalFactor = 1f;

	public float waveWidth = 0.3f;

	public float waveSpeed = 0.3f;

	private float waveStartTime;

	private Vector4 startPos = new Vector4(0.5f, 0.5f, 0f, 0f);

	public Material m_material;

	public Shader m_shader;

	private Material material
	{
		get
		{
			if (m_material == null)
			{
				m_material = new Material(m_shader);
				m_material.hideFlags = HideFlags.HideAndDontSave;
			}
			return m_material;
		}
	}

	private void Awake()
	{
		m_shader = Shader.Find("Custom/shuibowen");
	}

	private void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		Graphics.Blit(source, destination, material);
	}

	private void Update()
	{
		if (Input.GetMouseButton(0))
		{
			Vector2 vector = Input.mousePosition;
			startPos = new Vector4(vector.x / (float)Screen.width, vector.y / (float)Screen.height, 0f, 0f);
			waveStartTime = Time.time;
		}
	}
}
