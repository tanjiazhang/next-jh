using UnityEngine;

namespace SweetPotato;

public class EffectProxy : MonoBehaviour
{
	private enum PageNameType
	{
		Page_SFX_UI_DianJi,
		Page_SFX_UI_YinDao_JuGuang,
		Page_SFX_Main_Hero_ShanZi_1,
		Page_SFX_Main_Hero_HeJiu_1,
		Page_None
	}

	[HideInInspector]
	public long sfxId;

	[HideInInspector]
	public float playSpeed = 1f;

	[HideInInspector]
	public string effectName;

	[HideInInspector]
	public float ftime = -1f;

	[HideInInspector]
	public bool follow;

	private bool mbPlaying;

	protected bool m_isLoadEffect;

	private ParticleSystem[] particles;

	public bool m_Fixed;

	private PageNameType pageNameType = PageNameType.Page_None;

	[HideInInspector]
	public AssetObjectRef assetObjectRef;

	private UnitController m_Parent;

	public bool IsHasLoadEffect
	{
		get
		{
			return m_isLoadEffect;
		}
		set
		{
			if (value)
			{
				DealSfxconsort();
			}
			m_isLoadEffect = value;
		}
	}

	private void OnDestroy()
	{
		IsHasLoadEffect = false;
		StopPlayer();
		if (assetObjectRef != null)
		{
			assetObjectRef.Del();
			assetObjectRef = null;
		}
	}

	private void Start()
	{
	}

	public bool IsPlaying()
	{
		return mbPlaying;
	}

	public void Play()
	{
		mbPlaying = true;
		m_Parent = base.transform.parent.GetComponent<UnitController>();
		pageNameType = GetPageNameType();
		if (!IsHasLoadEffect)
		{
			DebugManager.ExDebugLogErrorFormat("Not Find EffectInstanceï¼ŒeffectName:{0}", base.gameObject.name);
		}
		CancelInvoke("StopPlayer");
		EffectInstance componentInChildren = base.gameObject.GetComponentInChildren<EffectInstance>();
		particles = base.gameObject.GetComponentsInChildren<ParticleSystem>();
		for (int i = 0; i < particles.Length; i++)
		{
			particles[i].Stop();
			particles[i].Play();
			particles[i].enableEmission = true;
			particles[i].playbackSpeed = playSpeed;
		}
		Animation[] componentsInChildren = base.gameObject.GetComponentsInChildren<Animation>();
		for (int j = 0; j < componentsInChildren.Length; j++)
		{
			foreach (AnimationState item in componentsInChildren[j])
			{
				item.speed = playSpeed;
			}
			componentsInChildren[j].Stop();
			componentsInChildren[j].Play();
		}
		if (componentInChildren != null)
		{
			if (!componentInChildren.m_bLoop)
			{
				Invoke("StopPlayer", componentInChildren.m_fDuration);
			}
		}
		else
		{
			StopPlayer();
			if (Debuger.EnableLog)
			{
				Debuger.LogError("no script in sfx! pls check!" + effectName);
			}
		}
		if (ftime > 0f)
		{
			Invoke("StopPlayer", ftime);
		}
	}

	private void DealSfxconsort()
	{
		Renderer[] componentsInChildren = base.gameObject.GetComponentsInChildren<Renderer>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			Material[] sharedMaterials = componentsInChildren[i].sharedMaterials;
			for (int j = 0; j < sharedMaterials.Length; j++)
			{
				if (sharedMaterials[j] != null && sharedMaterials[j].shader.name.Contains("AdditiveContort"))
				{
					sharedMaterials[j].shader = Shader.Find("Particles/AdditiveContortOld");
					componentsInChildren[i].gameObject.layer = LayerMask.NameToLayer("PostLayer");
					break;
				}
			}
		}
	}

	private void StopPlayer()
	{
		ftime = 0f;
		mbPlaying = false;
		m_Parent = null;
		if (EffectManager.Instance != null)
		{
			EffectManager.Instance.RemoveEffect(sfxId);
		}
	}

	public void SetSpeed(float speed)
	{
		ParticleSystem[] componentsInChildren = base.gameObject.GetComponentsInChildren<ParticleSystem>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			ParticleSystem.MainModule main = componentsInChildren[i].main;
			main.simulationSpeed = speed;
		}
		Animation[] componentsInChildren2 = base.gameObject.GetComponentsInChildren<Animation>();
		for (int j = 0; j < componentsInChildren2.Length; j++)
		{
			foreach (AnimationState item in componentsInChildren2[j])
			{
				item.speed = speed;
			}
		}
	}

	private PageNameType GetPageNameType()
	{
		if (base.name.Contains("sfx_ui_dianji"))
		{
			return PageNameType.Page_SFX_UI_DianJi;
		}
		if (base.name.Contains("sfx_ui_yindao_juguang"))
		{
			return PageNameType.Page_SFX_UI_YinDao_JuGuang;
		}
		if (base.name.Contains("sfx_main_hero_shanzi_1"))
		{
			return PageNameType.Page_SFX_Main_Hero_ShanZi_1;
		}
		if (base.name.Contains("sfx_main_hero_hejiu_1"))
		{
			return PageNameType.Page_SFX_Main_Hero_HeJiu_1;
		}
		return PageNameType.Page_None;
	}

	private void Update()
	{
		switch (pageNameType)
		{
		case PageNameType.Page_SFX_UI_DianJi:
			if (particles != null && Time.timeScale <= 0.01f)
			{
				ftime -= Time.unscaledDeltaTime;
				for (int j = 0; j < particles.Length; j++)
				{
					particles[j].Simulate(Time.unscaledDeltaTime, withChildren: true, restart: false);
				}
				if (ftime <= 0f)
				{
					StopPlayer();
				}
			}
			break;
		case PageNameType.Page_SFX_UI_YinDao_JuGuang:
			if (particles != null)
			{
				for (int i = 0; i < particles.Length; i++)
				{
					particles[i].Simulate(Time.unscaledDeltaTime, withChildren: true, restart: false);
				}
			}
			break;
		case PageNameType.Page_SFX_Main_Hero_ShanZi_1:
			if (m_Parent.m_AnimationComponent.GetCurAnim() != "idle" || !IsShanZiShiZhuang())
			{
				Object.Destroy(this);
			}
			break;
		case PageNameType.Page_SFX_Main_Hero_HeJiu_1:
			if (m_Parent.m_AnimationComponent.GetCurAnim() != "idle_1")
			{
				Object.Destroy(this);
			}
			break;
		}
	}

	private bool IsShanZiShiZhuang()
	{
		if (m_Parent == null)
		{
			return false;
		}
		if (m_Parent.m_Entity == null)
		{
			return false;
		}
		if (m_Parent is PlayerController playerController)
		{
			if (playerController.m_PlayerEntity.modelClothesId == 28100)
			{
				return true;
			}
		}
		else if (m_Parent is NpcController npcController && npcController.m_NpcEntity.modelClothesId == 28100)
		{
			return true;
		}
		return false;
	}

	private void LateUpdate()
	{
		if (m_Fixed)
		{
			base.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
		}
	}
}
