using UnityEngine;

public class WaveController : MonoBehaviour
{
	[HideInInspector]
	public Shader m_shader;

	private float m_time = 1f;

	private Vector4 m_screenResolution;

	private Material m_material;

	public float m_posX = 0.5f;

	public float m_posY = 0.5f;

	public float m_value = 0.5f;

	public float m_size = 1f;

	public float m_duration = 3f;

	private float m_timer = 1f;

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
		m_value = 0f;
		m_timer = 0f;
		m_shader = Shader.Find("CameraPlay/ShockWave");
		if (!SystemInfo.supportsImageEffects)
		{
			base.enabled = false;
			if (Debuger.EnableLog)
			{
				Debuger.Log("手机不支持后处理...");
			}
		}
		else
		{
			m_posX = 0.5f;
			m_posY = 0.5f;
			m_size = 1f;
		}
	}

	private void OnRenderImage(RenderTexture sourceTexture, RenderTexture destTexture)
	{
		if (m_shader != null)
		{
			m_time += Time.deltaTime;
			if (m_time > 100f)
			{
				m_time = 0f;
			}
			material.SetFloat("_TimeX", m_time);
			material.SetFloat("_Value", m_posX);
			material.SetFloat("_Value2", m_posY);
			material.SetFloat("_Value3", m_value);
			material.SetFloat("_Value4", m_size);
			material.SetVector("_ScreenResolution", new Vector4(sourceTexture.width, sourceTexture.height, 0f, 0f));
			Graphics.Blit(sourceTexture, destTexture, material);
		}
		else
		{
			Graphics.Blit(sourceTexture, destTexture);
		}
	}

	private void OnEnable()
	{
		m_value = 0f;
		m_timer = 0f;
	}

	private void Update()
	{
		m_timer += Time.deltaTime * (1f / m_duration);
		if (m_timer > 1.1f)
		{
			base.enabled = false;
		}
		m_value = m_timer;
	}

	private void OnDisable()
	{
		if ((bool)m_material)
		{
			Object.DestroyImmediate(m_material);
		}
	}
}
