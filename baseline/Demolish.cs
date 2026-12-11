using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using RayFire;
using SweetPotato;
using UnityEngine;

public class Demolish : MonoBehaviour
{
	public int m_nDemolishId;

	public bool m_bDemolished;

	public int m_AttackCount;

	public Transform m_MeshRenderParent;

	private DemolishObject m_DemolishObject;

	private NpcController m_NpcController;

	private Sequence shakeSequence;

	private Tweener colorTweener;

	private List<GameObject> createSfx = new List<GameObject>();

	private bool haveEffect;

	private Dictionary<MeshRenderer, Color> originColorDic = new Dictionary<MeshRenderer, Color>();

	private RayfireRigid rayfireRigid;

	private void Awake()
	{
		m_MeshRenderParent = base.transform.parent;
		Transform[] componentsInChildren = m_MeshRenderParent.GetComponentsInChildren<Transform>(includeInactive: true);
		foreach (Transform transform in componentsInChildren)
		{
			if (transform.name.ToLower().Contains("sfx_wj_effect") || transform.name.ToLower().Contains("sfx_wj"))
			{
				haveEffect = true;
				break;
			}
		}
		rayfireRigid = base.gameObject.GetOrAddComponent<RayfireRigid>();
		rayfireRigid.demolitionType = DemolitionType.AwakePrecache;
		rayfireRigid.meshDemolition.amount = 30;
		rayfireRigid.fading.fadeType = FadeType.FallDown;
		rayfireRigid.fading.fadeTime = 3f;
		rayfireRigid.fading.lifeTime = 0f;
	}

	public void SetDemolishId(int id)
	{
		m_nDemolishId = id;
		DemolishObject.mTemplateList.TryGetValue(m_nDemolishId, out m_DemolishObject);
	}

	private void OnTriggerEnter(Collider other)
	{
		if (m_bDemolished)
		{
			return;
		}
		PlayerController componentInParent = other.transform.GetComponentInParent<PlayerController>();
		if (!(componentInParent != null) || !componentInParent.IsCastingSpellAnim() || (shakeSequence != null && shakeSequence.IsPlaying()))
		{
			return;
		}
		Vector3 originPos = m_MeshRenderParent.transform.position;
		shakeSequence = DOTween.Sequence();
		shakeSequence.Append(m_MeshRenderParent.DOShakePosition(0.2f, 0.05f)).AppendInterval(0.1f).Append(m_MeshRenderParent.DOShakePosition(0.2f, 0.05f))
			.OnComplete(delegate
			{
				m_MeshRenderParent.transform.position = originPos;
			});
		Transform[] componentsInChildren = m_MeshRenderParent.GetComponentsInChildren<Transform>(includeInactive: true);
		if (componentsInChildren != null && componentsInChildren.Length != 0)
		{
			foreach (Transform transform in componentsInChildren)
			{
				Collider component = base.transform.GetComponent<Collider>();
				if (component != null)
				{
					Vector3 position = component.ClosestPointOnBounds(other.transform.position);
					if (transform.name.Contains("Sfx_wj_Effect_hit"))
					{
						GameObject gameObject = Object.Instantiate(transform.gameObject);
						gameObject.transform.position = position;
						gameObject.SetActive(value: true);
						ParticleSystem componentInChildren = gameObject.GetComponentInChildren<ParticleSystem>(includeInactive: true);
						if (componentInChildren != null)
						{
							componentInChildren.Play();
						}
						createSfx.Add(gameObject);
					}
				}
				if (colorTweener != null && (colorTweener == null || colorTweener.IsPlaying()))
				{
					continue;
				}
				MeshRenderer component2 = transform.GetComponent<MeshRenderer>();
				if (!(component2 != null))
				{
					continue;
				}
				Material material = component2.material;
				if (material.HasColor("_MainColor"))
				{
					Color originColor = material.GetColor("_MainColor");
					if (originColorDic.ContainsKey(component2))
					{
						originColor = originColorDic[component2];
					}
					else
					{
						originColorDic[component2] = originColor;
					}
					Color color = material.GetColor("_MainColor");
					color.r *= 2f;
					color.g *= 2f;
					color.b *= 2f;
					colorTweener = material.DOBlendableColor(color, "_MainColor", 0.15f).OnComplete(delegate
					{
						material.DOBlendableColor(originColor, "_MainColor", 0.05f);
					});
				}
			}
		}
		if (PlayerController.Instance != null && PlayerController.Instance.m_CinemachineCollisionImpulseSource != null)
		{
			PlayerController.Instance.m_CinemachineCollisionImpulseSource.GenerateImpulseWithForce(0.5f);
		}
		else
		{
			Camera.main.DOShakePosition(0.15f, 0.05f);
		}
		int[] array = null;
		bool flag = false;
		if (m_DemolishObject != null)
		{
			if (m_DemolishObject.param.Contains("&"))
			{
				flag = true;
			}
			else
			{
				array = Tools.SplitToIntArray(m_DemolishObject.param, '|');
			}
		}
		else
		{
			m_NpcController = base.transform.GetComponentInParent<NpcController>();
			if (m_NpcController != null)
			{
				array = m_NpcController.m_NpcEntity.m_NpcPrototype.equipValue;
			}
			else if (Debuger.EnableLog)
			{
				Debuger.Log("Demolish Not Find ");
			}
		}
		if (flag && m_DemolishObject != null)
		{
			List<AnswerViewNew.MatchResult> list = new List<AnswerViewNew.MatchResult>();
			if (!AnswerViewNew.IsMatchMultCondition(m_DemolishObject.param, list))
			{
				if (list != null && list.Count > 0)
				{
					AnswerViewNew.MatchResult matchResult = list.FirstOrDefault();
					if (matchResult.conditionParams != null && matchResult.conditionParams.Count > 0)
					{
						if (matchResult.conditionParams[0].Equals("18"))
						{
							CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.nogangattri);
						}
						else if (matchResult.conditionParams[0].Equals("93"))
						{
							CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.spellnotmatch);
						}
					}
				}
				else
				{
					CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.nogangattri);
				}
				return;
			}
			m_AttackCount = 0;
		}
		else if (array != null && array.Length == 2)
		{
			int num2 = array[0];
			int num3 = array[1];
			if (WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult((AttriType)num2) < num3)
			{
				if (num2 < LocalStringArray.m_AttrName.Length)
				{
					CommonTipView.Instance.ItemUseResultPop.ShowPop(string.Format(LocalString.noattri, LocalStringArray.m_AttrName[num2]));
				}
				return;
			}
			m_AttackCount = 0;
		}
		m_AttackCount--;
		if (m_AttackCount <= 0)
		{
			m_bDemolished = true;
			StartCoroutine(WaitDemolish(other));
		}
	}

	public void DirectDemolish()
	{
		AppGame.Instance.StartCoroutine(WaitDemolish(null));
	}

	public IEnumerator WaitDemolish(Collider other)
	{
		yield return new WaitForSeconds(0.5f);
		Tools.SetLayer(base.gameObject, LayerManager.layerDemolishDestroyed);
		yield return null;
		rayfireRigid.Demolish();
		GameObject gameObject = base.transform.parent.gameObject;
		float waitTime = rayfireRigid.fading.fadeTime + rayfireRigid.fading.lifeTime;
		WorldManager.Instance.StartCoroutine(WorldManager.Instance.WaitHideObject(waitTime, gameObject));
		if (m_DemolishObject != null)
		{
			WorldManager.Instance.m_PlayerEntity.m_DesdroyedObject.Add(m_nDemolishId);
			LootMgr.Instance.LootItemsByModel(m_DemolishObject.lootGroup, gameObject.transform.position, 0L, 0L, 0L);
		}
		else if (m_NpcController != null)
		{
			m_NpcController.m_Entity.isActive = false;
			WorldManager.Instance.StartCoroutine(WorldManager.Instance.WaitRemoveObject(waitTime, m_NpcController.m_Entity.guid));
			int miscValue = m_NpcController.m_Entity.m_NpcPrototype.miscValue2;
			LootMgr.Instance.LootItemsByModel(miscValue, gameObject.transform.position, 0L, 0L, 0L);
			WorldManager.Instance.m_PlayerEntity.m_DesdroyedObjectNpcId.Add(m_NpcController.guid);
		}
		WorldManager.Instance.m_PlayerEntity.m_Quest.DispatchQiYuConditionCheck(NewConditionType.DemolishObject);
		WorldManager.Instance.m_PlayerEntity.m_Quest.DispatchJieMiConditionCheck(NewConditionType.DemolishObject);
		Transform[] componentsInChildren = m_MeshRenderParent.GetComponentsInChildren<Transform>(includeInactive: true);
		if (componentsInChildren != null && componentsInChildren.Length != 0)
		{
			foreach (Transform transform in componentsInChildren)
			{
				if (transform.name.Contains("sfx_wj_effect"))
				{
					GameObject gameObject2 = Object.Instantiate(transform.gameObject);
					gameObject2.transform.position = base.transform.position;
					gameObject2.SetActivate(active: true);
					ParticleSystem componentInChildren = gameObject2.GetComponentInChildren<ParticleSystem>(includeInactive: true);
					if (componentInChildren != null)
					{
						componentInChildren.Play();
					}
					createSfx.Add(gameObject2);
				}
			}
		}
		base.gameObject.SetActive(value: false);
	}
}
