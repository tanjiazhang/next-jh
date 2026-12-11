using System;
using SweetPotato;
using UnityEngine;

public class LootItem : LocatableController
{
	public long m_LootItemid;

	public int m_Quality;

	public int m_Count;

	public long m_EffectHandle = -1L;

	public new UnitHead m_UnitHead;

	public long m_WillAddItemId;

	public long m_DeadGuid;

	public long m_AttackGuid;

	public string m_UniqueId;

	private bool m_PickUp;

	private Transform effectTrans;

	private Action onAnimFinished;

	private ParticleSystem _particleSystem;

	private ParticleSystem _particleSystem1;

	public AssetObjectRef assetObjectRef;

	public void Init(long lootItemid, int count)
	{
		m_UniqueId = Guid.NewGuid().ToString("N");
		m_Count = count;
		m_LootItemid = lootItemid;
		m_Quality = -1;
		Loot_items value = null;
		ItemPrototype value2 = null;
		if (Loot_items.mTemplateList.TryGetValue(m_LootItemid, out value))
		{
			long key = (m_WillAddItemId = value.lootItemid);
			if (ItemPrototype.mTemplateList.TryGetValue(key, out value2))
			{
				string text = "";
				if (value2.quality > 0 && value2.wordentrygroup > 0 && (ItemEquip.mTemplateList.ContainsKey(value2.itemId) || (value2.type == 3 && (value2.subType == 12 || value2.subType == 13))))
				{
					text = LocalString.weibo;
				}
				m_Quality = BaseProbability.GetProbabilityById(value2.quality);
				m_UnitHead = new UnitHead();
				m_UnitHead.Init(this, text + Stringlang.GetStr(value2.nameId), new Vector3(0f, 0.2f, 0f), Tools.GetQualityColor(m_Quality));
				m_UnitHead.ShowName(mbShow: false);
			}
		}
		WorldManager.Instance.m_LootItemDir.Add(this);
		string text2 = "";
		if (m_Quality == 0)
		{
			text2 = "Sfx_DiaoLuo_Bai";
		}
		else if (m_Quality == 1)
		{
			text2 = "Sfx_DiaoLuo_Lv";
		}
		else if (m_Quality == 2)
		{
			text2 = "Sfx_DiaoLuo_Lan";
		}
		else if (m_Quality == 3)
		{
			text2 = "Sfx_DiaoLuo_Zi";
		}
		else if (m_Quality == 4)
		{
			text2 = "Sfx_DiaoLuo_Jin";
		}
		if (value2.type == 2)
		{
			text2 += "_new";
		}
		m_EffectHandle = EffectManager.Instance.PlayEffect(this, text2, base.gameObject, follow: false);
		if (value2.type == 2)
		{
			PickUp();
			WorldManager.Instance.m_LootItemDir.Remove(this);
		}
	}

	public void PickUp(Action onAnimFinished = null)
	{
		effectTrans = EffectManager.Instance.GetEffectTransform(m_EffectHandle);
		this.onAnimFinished = onAnimFinished;
		m_PickUp = true;
		m_UnitHead?.ShowName(mbShow: false);
		GameObject prefabMix = ResourceManager.Instance.GetPrefabMix<GameObject>("Prefab/LootItem/sfx_main_hero_DaoJu_Trail_1.prefab");
		if (prefabMix != null)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(prefabMix);
			_particleSystem = gameObject.GetComponentInChildren<ParticleSystem>();
			if (_particleSystem != null)
			{
				ParticleSystem.ShapeModule shape = _particleSystem.shape;
				_particleSystem.transform.position = PlayerController.Instance.Position + Vector3.up * 0.5f;
				shape.position = base.transform.position - _particleSystem.transform.position;
				ParticalColliderListener particalColliderListener = _particleSystem.transform.GetOrAddComponent<ParticalColliderListener>();
				particalColliderListener.On_ParticleCollision = delegate(Vector3 pos)
				{
					_particleSystem.Stop();
					GameObject gameObject2 = UnityEngine.Object.Instantiate(ResourceManager.Instance.GetPrefabMix<GameObject>("Prefab/LootItem/sfx_main_hero_DaoJu_HuoQu.prefab"));
					_particleSystem1 = gameObject2.GetComponentInChildren<ParticleSystem>();
					_particleSystem1.transform.position = pos;
					_particleSystem1.Play();
					UnityEngine.Object.Destroy(_particleSystem.transform.parent.gameObject);
					particalColliderListener.On_ParticleCollision = null;
				};
				_particleSystem.Play();
			}
		}
		EffectManager.Instance.RemoveEffect(m_EffectHandle);
		if (Loot_items.mTemplateList.ContainsKey(m_LootItemid))
		{
			sbyte loottype = Loot_items.mTemplateList[m_LootItemid].loottype;
			if (loottype == 0)
			{
				WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(Loot_items.mTemplateList[m_LootItemid].lootItemid, m_Count, mbPopMsgBox: true, 0, m_Quality)?.CreateData(m_Quality);
				return;
			}
			int change = UnityEngine.Random.Range(Loot_items.mTemplateList[m_LootItemid].countMin, Loot_items.mTemplateList[m_LootItemid].countMax + 1);
			WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField((AttriType)loottype, change);
		}
	}

	public void Update()
	{
		if (m_PickUp)
		{
			if (_particleSystem != null)
			{
				_particleSystem.transform.position = PlayerController.Instance.Position + Vector3.up * 0.5f;
			}
			if ((_particleSystem != null && _particleSystem.isStopped) || (_particleSystem1 != null && _particleSystem1.isStopped))
			{
				m_PickUp = false;
			}
			if (!m_PickUp)
			{
				UnityEngine.Object.Destroy(base.gameObject);
			}
		}
	}

	protected override void OnDestroy()
	{
		m_PickUp = false;
		EffectManager.Instance.RemoveEffect(m_EffectHandle);
		if (_particleSystem != null)
		{
			UnityEngine.Object.Destroy(_particleSystem.transform.parent.gameObject);
		}
		if (_particleSystem1 != null)
		{
			UnityEngine.Object.Destroy(_particleSystem1.transform.parent.gameObject);
		}
		if (assetObjectRef != null)
		{
			assetObjectRef.Del();
			assetObjectRef = null;
		}
	}
}
