using System;
using System.Collections.Generic;
using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class BuffContainer : MonoBehaviour
{
	[SerializeField]
	private BuffSlotUI _prefab;

	[SerializeField]
	private Button foldBtn;

	public UnitController m_Controller;

	private List<BuffSlotUI> appliedBuffSlot = new List<BuffSlotUI>();

	[SerializeField]
	private Transform trans_pool;

	[SerializeField]
	public ItemMsgTip msgTip;

	public bool UpdateMeshRenderer;

	public bool isFold = true;

	private int maxShowNum = 6;

	private int buffNum;

	private MPEventManager.OnEventHandler _cachedHandler;

	private void Awake()
	{
		_cachedHandler = OnMPEventHandler;
		_prefab.SetActivate(active: false);
		if (!(foldBtn != null))
		{
			return;
		}
		foldBtn.SetActivate(active: false);
		foldBtn.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
		foldBtn.onClick.AddListener(delegate
		{
			isFold = !isFold;
			if (isFold)
			{
				foldBtn.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
				for (int i = 0; i < buffNum; i++)
				{
					if (i > maxShowNum - 1)
					{
						appliedBuffSlot[i].SetActivate(active: false);
					}
				}
			}
			else
			{
				foldBtn.transform.localRotation = Quaternion.Euler(0f, 0f, -90f);
				for (int j = 0; j < buffNum; j++)
				{
					appliedBuffSlot[j].SetActivate(active: true);
				}
			}
		});
	}

	public bool OnMPEventHandler(MPEventArgs mPEventArgs)
	{
		if (base.gameObject == null)
		{
			MPEventManager instance = MPEventManager.Instance;
			instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnMPEventHandler));
			return true;
		}
		if (!base.gameObject.activeSelf)
		{
			return true;
		}
		if (m_Controller != null && mPEventArgs.Type == MPETypes.UPDATE_HEADBUFF)
		{
			UpdateBuff();
		}
		return true;
	}

	private bool CanShowBuff()
	{
		if (m_Controller.IsInSightCombat())
		{
			return true;
		}
		if (!WorldManager.Instance.IsPlayer(m_Controller.guid))
		{
			if (m_Controller.m_Entity.m_CompareWithPlayer)
			{
				return true;
			}
			if (m_Controller.m_Entity.m_RobbedByPlayer)
			{
				return true;
			}
			return false;
		}
		return true;
	}

	public void UpdateBuff()
	{
		if (m_Controller == null)
		{
			return;
		}
		List<SpellAura> list = new List<SpellAura>();
		for (int i = 0; i < m_Controller.m_ApplyedAuras.Count; i++)
		{
			if (Tools.IsStrAvailable(m_Controller.m_ApplyedAuras[i].m_SpellEffect.bufficon) && m_Controller.m_ApplyedAuras[i].m_SpellEffect.buffType == 1)
			{
				list.Add(m_Controller.m_ApplyedAuras[i]);
			}
		}
		for (int j = 0; j < m_Controller.m_ApplyedAuras.Count; j++)
		{
			if (Tools.IsStrAvailable(m_Controller.m_ApplyedAuras[j].m_SpellEffect.bufficon) && m_Controller.m_ApplyedAuras[j].m_SpellEffect.buffType == 0)
			{
				list.Add(m_Controller.m_ApplyedAuras[j]);
			}
		}
		for (int k = 0; k < m_Controller.m_ApplyedAuras.Count; k++)
		{
			if (Tools.IsStrAvailable(m_Controller.m_ApplyedAuras[k].m_SpellEffect.bufficon) && m_Controller.m_ApplyedAuras[k].m_SpellEffect.buffType == 2)
			{
				list.Add(m_Controller.m_ApplyedAuras[k]);
			}
		}
		int num = list.Count - appliedBuffSlot.Count;
		if (num > 0)
		{
			for (int l = 0; l < num; l++)
			{
				BuffSlotUI buffSlotUI = UnityEngine.Object.Instantiate(_prefab, trans_pool);
				buffSlotUI.SetActivate(active: true);
				appliedBuffSlot.Add(buffSlotUI);
			}
		}
		int num2 = 0;
		buffNum = 0;
		for (int m = 0; m < appliedBuffSlot.Count; m++)
		{
			if (m < list.Count && CanShowBuff())
			{
				appliedBuffSlot[m].UpdateBuff(list[m]);
				buffNum++;
				if (UpdateMeshRenderer)
				{
					appliedBuffSlot[m].SetPosition(m);
				}
			}
			else
			{
				appliedBuffSlot[m].UpdateBuff(null);
				num2++;
			}
		}
		if (m_Controller != null && m_Controller == PlayerController.Instance && PlayerController.Instance.m_Entity != null && PlayerController.Instance.m_Entity.m_QingGongGraphMgr != null)
		{
			QingGongGraphMgr qingGongGraphMgr = PlayerController.Instance.m_Entity.m_QingGongGraphMgr;
			if (qingGongGraphMgr.m_QingGongCd.Count > 0)
			{
				int num3 = qingGongGraphMgr.m_QingGongCd.Count - num2;
				if (num3 > 0)
				{
					for (int n = 0; n < num3; n++)
					{
						BuffSlotUI buffSlotUI2 = UnityEngine.Object.Instantiate(_prefab, trans_pool);
						buffSlotUI2.SetActivate(active: false);
						appliedBuffSlot.Add(buffSlotUI2);
					}
				}
				Dictionary<int, float>.Enumerator enumerator = qingGongGraphMgr.m_QingGongCd.GetEnumerator();
				for (int num4 = 0; num4 < appliedBuffSlot.Count; num4++)
				{
					BuffSlotUI buffSlotUI3 = appliedBuffSlot[num4];
					if (!buffSlotUI3.gameObject.activeSelf)
					{
						if (!enumerator.MoveNext())
						{
							break;
						}
						buffSlotUI3.UpdateQingGongBuff(enumerator.Current, qingGongGraphMgr);
						buffNum++;
					}
				}
			}
		}
		if (buffNum < maxShowNum + 1)
		{
			foldBtn.SetActivate(active: false);
		}
		else
		{
			foldBtn.SetActivate(active: true);
		}
		if (isFold && foldBtn != null)
		{
			for (int num5 = 0; num5 < buffNum; num5++)
			{
				appliedBuffSlot[num5].SetActivate(num5 <= maxShowNum - 1);
			}
		}
	}

	public void SetBuffOwner(UnitController controller)
	{
		m_Controller = controller;
		if (!base.gameObject.activeSelf)
		{
			base.gameObject.SetActive(value: true);
		}
	}

	private void OnEnable()
	{
		if (!(MPEventManager.Instance == null))
		{
			MPEventManager instance = MPEventManager.Instance;
			instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, _cachedHandler);
			MPEventManager instance2 = MPEventManager.Instance;
			instance2.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Combine(instance2.onMPEvent, _cachedHandler);
		}
	}

	private void OnDisable()
	{
		if (!(MPEventManager.Instance == null))
		{
			MPEventManager instance = MPEventManager.Instance;
			instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, _cachedHandler);
		}
	}
}
