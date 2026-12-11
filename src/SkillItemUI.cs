using System;
using System.Collections;
using System.Collections.Generic;
using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SkillItemUI : MonoBehaviour
{
	[Header("UI")]
	[SerializeField]
	private Button btn_Self;

	[SerializeField]
	private Image img_Icon;

	[SerializeField]
	private Image img_mask;

	[SerializeField]
	private Image img_upMask;

	[SerializeField]
	private Image fll_Mask;

	[SerializeField]
	private TextMeshProUGUI txt_Counter;

	[SerializeField]
	private TextMeshProUGUI txt_Key;

	[SerializeField]
	private GameObject keycode_go;

	[SerializeField]
	private Image keycode;

	public Image m_LockImg;

	public Image m_4LockImg;

	[SerializeField]
	private SpellType skillType;

	public SpellPrototype spellProto;

	public Dictionary<SpellPrototype, float> spellCDs = new Dictionary<SpellPrototype, float>();

	public Dictionary<SpellPrototype, float> spellCDLefts = new Dictionary<SpellPrototype, float>();

	private Coroutine spellCdCorutine;

	private Color txt_KeyOriginColor;

	private int cd = -1;

	private long m_OriginalSkillId;

	[HideInInspector]
	public int index;

	[SerializeField]
	private Image img_bg;

	[SerializeField]
	private Image img_bgCopy;

	[SerializeField]
	private Sprite[] sp_bg;

	[SerializeField]
	private Image m_CDCircle;

	[SerializeField]
	private Image m_Hightlight;

	[SerializeField]
	private TextMeshProUGUI m_SKillName;

	[SerializeField]
	private bool islistenerskill;

	private SpellPrototype lianZhaoStartProto;

	private List<List<long>> m_PlayerLianZhao;

	private List<long> m_CurLianZhao;

	private bool m_CanLianZhao;

	private Spell m_CastedSpell;

	private bool bCastNextSpell;

	private static bool waitFrame;

	private SpellManager m_PlayerSpell => WorldManager.Instance.m_PlayerEntity.m_SpellManager;

	private void Awake()
	{
		txt_KeyOriginColor = txt_Key.color;
		m_LockImg.SetActivate(active: false);
		if (m_4LockImg != null)
		{
			m_4LockImg.SetActivate(active: false);
		}
	}

	private void OnEnable()
	{
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Combine(instance.onMPEvent, new MPEventManager.OnEventHandler(OnMpEvent));
	}

	private void OnDisable()
	{
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnMpEvent));
	}

	private bool OnMpEvent(MPEventArgs args)
	{
		if (args.Type == MPETypes.ReduceSkillCd)
		{
			int num = (int)args.Params[0];
			float num2 = (float)args.Params[1];
			if (spellProto != null && spellProto.id == num && spellCDLefts.ContainsKey(spellProto))
			{
				spellCDLefts[spellProto] = Mathf.Max(0f, spellCDLefts[spellProto] - num2);
			}
		}
		else if (args.Type == MPETypes.SWITCH_TAOLU_SUCCESS)
		{
			m_CurLianZhao = null;
		}
		return true;
	}

	private void Start()
	{
		btn_Self.onClick.RemoveAllListeners();
		btn_Self.onClick.AddListener(delegate
		{
			if (islistenerskill)
			{
				if (spellProto != null)
				{
					OnCastSkill();
				}
			}
			else
			{
				MonoSingleton<PlayerStatusUI>.Instance.OnCastSkill(index);
			}
		});
		if (!AppGame.Instance.m_MobileTest)
		{
			PointerInOutClickComponnet orAddComponent = btn_Self.GetOrAddComponent<PointerInOutClickComponnet>();
			orAddComponent.On_MouseIn = OnMouseIn;
			orAddComponent.On_MouseOut = OnMouseOut;
			orAddComponent.On_MouseDown = OnMouseDown;
			orAddComponent.On_MouseUp = OnMouseUp;
		}
	}

	private void OnMouseUp(PointerEventData obj)
	{
		img_Icon.color = Color.white;
		txt_Counter.color = Color.white;
	}

	private void OnMouseDown(PointerEventData obj)
	{
		if (!fll_Mask.gameObject.activeSelf && spellProto != null)
		{
			if (txt_Counter.gameObject.activeSelf)
			{
				txt_Counter.color = Color.black;
			}
			else
			{
				txt_Counter.color = Color.white;
			}
		}
	}

	private void OnMouseOut(PointerEventData obj)
	{
		if (CommonTipView.Instance != null && WorldManager.Instance != null && WorldManager.Instance.m_PlayerEntity != null)
		{
			CommonTipView.Instance.ShowSpellHoverTipMainBySelf(-1L, WorldManager.Instance.m_PlayerEntity.guid);
		}
	}

	private void OnMouseLongClick()
	{
		if (spellProto != null)
		{
			CommonTipView.Instance.ShowSpellHoverTipMainBySelf(spellProto.id, WorldManager.Instance.m_PlayerEntity.guid, 1);
		}
		else
		{
			CommonTipView.Instance.ShowSpellHoverTipMainBySelf(-1L, WorldManager.Instance.m_PlayerEntity.guid);
		}
	}

	private void OnMouseIn(PointerEventData obj)
	{
		if (spellProto != null && !AppGame.Instance.m_MobileTest)
		{
			CommonTipView.Instance.ShowSpellHoverTipMainBySelf(spellProto.id, WorldManager.Instance.m_PlayerEntity.guid, (!AppGame.Instance.useOldMainView) ? 1 : 0);
		}
		else
		{
			CommonTipView.Instance.ShowSpellHoverTipMainBySelf(-1L, WorldManager.Instance.m_PlayerEntity.guid);
		}
	}

	public void SetKeyText(KeyValue value)
	{
		if (!(txt_Key == null))
		{
			switch (skillType)
			{
			case SpellType.ST_ZHAOSHI:
				txt_Key.SetLocalText(Singleton<InputKit>.Instance.GetKeyDes(value));
				break;
			case SpellType.ST_AOYI:
				txt_Key.SetLocalText(LocalString.mijue);
				break;
			case SpellType.ST_GONGTI:
				txt_Key.SetLocalText(Singleton<InputKit>.Instance.GetKeyDes(value));
				break;
			}
		}
	}

	public void SwitchKeyCodeBg(bool isKeyCode = true)
	{
		keycode_go.SetActivate(isKeyCode);
		keycode.SetActivate(!isKeyCode);
	}

	public void HideAll()
	{
		keycode_go.SetActivate(active: false);
		keycode.SetActivate(active: false);
	}

	public void OnCastSkill()
	{
		CastSpell();
	}

	private void SetMaskAlpha(float alpha)
	{
		if (AppGame.Instance.m_MobileTest && !(img_mask == null))
		{
			Color color = img_mask.color;
			color.a = alpha;
			img_mask.color = color;
		}
	}

	public void RefreshUI(long spellid, bool isLianZhao = false)
	{
		if (m_CanLianZhao && !isLianZhao)
		{
			return;
		}
		spellProto = SpellPrototype.GetSpellProtype(spellid);
		m_LockImg.SetActivate(active: false);
		if (m_4LockImg != null)
		{
			m_4LockImg.SetActivate(!(PlayerController.Instance != null) || PlayerController.Instance.GetSpellAuraById(10530) == null);
		}
		txt_Key.color = txt_KeyOriginColor;
		if (spellProto == null || spellid == 0L)
		{
			cd = -1;
			m_OriginalSkillId = 0L;
			img_Icon.gameObject.SetActive(value: false);
			img_upMask.SetActivate(active: false);
			SetMaskAlpha(0.5f);
			return;
		}
		m_OriginalSkillId = spellid;
		cd = spellProto.GetCoolDown(PlayerController.Instance);
		img_Icon.gameObject.SetActive(value: true);
		img_upMask.SetActivate(active: true);
		SetMaskAlpha(1f);
		Sprite iconSprite = Tools.GetIconSprite(IconType.IT_SPELL, spellProto.icon);
		if (AppGame.Instance.m_MobileTest && img_Icon.material.HasTexture("_BaseTex"))
		{
			img_Icon.material.SetTexture("_BaseTex", iconSprite.texture);
		}
		else
		{
			img_Icon.sprite = iconSprite;
		}
		if (PlayerController.Instance == null)
		{
			fll_Mask.gameObject.SetActive(value: true);
			m_LockImg.SetActivate(active: false);
			txt_Key.color = txt_KeyOriginColor;
		}
		else
		{
			fll_Mask.gameObject.SetActive(!PlayerController.Instance.IsSpellActive(spellProto));
			if (PlayerController.Instance.m_SilencedSpellList.Contains(spellid))
			{
				m_LockImg.SetActivate(active: true);
				ColorUtility.TryParseHtmlString("#e0472e", out var color);
				txt_Key.color = color;
			}
			else
			{
				m_LockImg.SetActivate(active: false);
				txt_Key.color = txt_KeyOriginColor;
			}
		}
		if (!WorldManager.Instance.m_bLoadingScene && WorldManager.Instance.m_PlayerEntity.m_SpellManager.GetSpellCDLeft(spellProto.id) > 0f && !spellCDs.ContainsKey(spellProto) && !spellCDLefts.ContainsKey(spellProto))
		{
			spellCDs[spellProto] = (float)spellProto.GetCoolDown(PlayerController.Instance) / 1000f;
			spellCDLefts[spellProto] = WorldManager.Instance.m_PlayerEntity.m_SpellManager.GetSpellCDLeft(spellProto.id);
			waitFrame = true;
			if (spellCdCorutine != null)
			{
				AppGame.Instance.StopCoroutine(spellCdCorutine);
				spellCdCorutine = null;
			}
			spellCdCorutine = AppGame.Instance.StartCoroutine(EWaitCoolDown(spellProto));
		}
	}

	private void Update()
	{
		UpdateLianZhaoList();
		UpdateLianZhaoSpell();
		if (spellProto != null && spellCDs.ContainsKey(spellProto))
		{
			fll_Mask.SetActivate(active: true);
			txt_Counter.SetActivate(active: true);
			fll_Mask.fillAmount = spellCDLefts[spellProto] / spellCDs[spellProto];
			txt_Counter.SetLocalText((spellCDLefts[spellProto] <= 0f) ? string.Empty : spellCDLefts[spellProto].ToString("#0.0"));
			if (m_CDCircle != null)
			{
				m_CDCircle.gameObject.SetActive(value: true);
				m_CDCircle.fillAmount = fll_Mask.fillAmount;
			}
		}
		else
		{
			fll_Mask.SetActivate(active: false);
			txt_Counter.SetActivate(active: false);
			if (m_CDCircle != null)
			{
				m_CDCircle.gameObject.SetActive(value: false);
			}
		}
		if (waitFrame)
		{
			waitFrame = false;
		}
	}

	public IEnumerator EWaitCoolDown(SpellPrototype spellPrototype)
	{
		if (spellCDs.ContainsKey(spellPrototype))
		{
			while (spellPrototype != null && spellCDLefts.ContainsKey(spellPrototype) && spellCDLefts[spellPrototype] > 0f && fll_Mask != null)
			{
				fll_Mask.fillAmount = spellCDLefts[spellPrototype] / spellCDs[spellPrototype];
				spellCDLefts[spellPrototype] -= Time.deltaTime;
				WorldManager.Instance.m_PlayerEntity.m_SpellManager.SetSpellCDLeft(spellPrototype.id, spellCDLefts[spellPrototype]);
				yield return new WaitForEndOfFrame();
			}
			if (spellPrototype != null && spellCDLefts.ContainsKey(spellPrototype) && spellCDLefts[spellPrototype] <= 0f)
			{
				WorldManager.Instance.m_PlayerEntity.m_SpellManager.SetSpellCDLeft(spellPrototype.id, spellCDLefts[spellPrototype]);
				spellCDLefts.Remove(spellPrototype);
				spellCDs.Remove(spellPrototype);
			}
		}
	}

	private void CastSpellReal(SpellPrototype spellProto, bool byLianzhao = false, SpellPrototype firstLianzhaoProto = null)
	{
		if (waitFrame || Tools.HasOtherViewOpen())
		{
			return;
		}
		if (spellProto == null)
		{
			Tools.PopMsgCenter(LocalString.noskill);
		}
		else if (PlayerController.Instance.m_bHurtRecover && !spellProto.hasAttribute(2u, PlayerController.Instance))
		{
			Tools.PopMsgCenter(LocalString.cantcast);
		}
		else if (WorldManager.Instance.m_PlayerEntity.m_SpellManager.GetSpellCDLeft(spellProto.id) > 0f)
		{
			Tools.PopMsgCenter(string.Format(LocalString.incd3, SpellPrototype.GetNameStr(spellProto.id, mbUseQualityColor: true, mbShowSpellJingJie: true)));
		}
		else if (PlayerController.Instance.m_SilencedSpellList.Contains(spellProto.id))
		{
			Tools.PopMsgCenter(LocalString.skillinsilence);
		}
		else if (!PlayerController.Instance.m_Entity.m_SpellManager.IsSpellEnoughMp(spellProto.id))
		{
			Tools.PopMsgCenter(string.Format(LocalString.nozhenqi2, SpellPrototype.GetNameStr(spellProto.id, mbUseQualityColor: true, mbShowSpellJingJie: true)));
		}
		else if (!byLianzhao && !PlayerController.Instance.m_PlayerEntity.m_SpellManager.IsSpellActive(spellProto))
		{
			Tools.PopMsgCenter(LocalString.cantcastskill);
		}
		else
		{
			if (WorldManager.Instance.m_bLoadingScene || !PlayerController.Instance.m_AllowPlayerAction)
			{
				return;
			}
			if (spellProto.hasAttribute(8u, PlayerController.Instance))
			{
				Tools.PopMsgCenter(LocalString.cantcastskill);
				return;
			}
			if (spellProto.hasAttribute(2u, PlayerController.Instance))
			{
				PlayerController.Instance.RemoveSpellAuraByFlag(1);
			}
			else if (PlayerController.Instance.HasFlag(1))
			{
				Tools.PopMsgCenter(LocalString.cantcastinstun);
				return;
			}
			if (!PlayerController.Instance.m_PlayerStateComponent.IsInCanAttackState())
			{
				return;
			}
			if (byLianzhao && PlayerController.Instance.m_CurSpellList.Count > 0)
			{
				for (int i = 0; i < PlayerController.Instance.m_CurSpellList.Count; i++)
				{
					if (spellProto.id == PlayerController.Instance.m_CurSpellList[i].m_SpellPrototype.id)
					{
						return;
					}
				}
			}
			if (PlayerController.Instance.IsCastingSpellAnim())
			{
				if (!PlayerController.Instance.PostCastDelay())
				{
					if (!spellProto.hasAttribute(2u, PlayerController.Instance))
					{
						Tools.PopMsgCenter(LocalString.otherskillcast);
						return;
					}
					PlayerController.Instance.StopCharacterControllerMove();
					PlayerController.Instance.StopHurtRecover();
					PlayerController.Instance.CancelCurSpell();
				}
				else
				{
					PlayerController.Instance.PostCastDelay2NextSpell(byLianzhao);
				}
			}
			if (PlayerController.Instance.IsCastingSpell())
			{
				if (!PlayerController.Instance.PostCastDelay())
				{
					Tools.PopMsgCenter(LocalString.otherskillcast);
					return;
				}
				PlayerController.Instance.PostCastDelay2NextSpell(byLianzhao);
			}
			if (PlayerController.Instance != null && spellProto != null)
			{
				UnitController attackTargetController = PlayerController.Instance.GetAttackTargetController();
				if (PlayerController.Instance.m_NextSpellRotation != Quaternion.identity)
				{
					PlayerController.Instance.Rotation = PlayerController.Instance.m_NextSpellRotation;
				}
				else if (attackTargetController != null)
				{
					PlayerController.Instance.LookAtTarget(attackTargetController);
				}
				Spell spell = PlayerController.Instance.CastSpell(spellProto.id, 0L, doEffect: false, checkIsActive: true, changePianXiang: true, byLianzhao);
				spellCDs[spellProto] = (float)GetAverageCD(spellProto) / 1000f;
				spellCDLefts[spellProto] = spellCDs[spellProto];
				waitFrame = true;
				spellCdCorutine = AppGame.Instance.StartCoroutine(EWaitCoolDown(spellProto));
				m_Hightlight.SetActivate(active: false);
				if (spell != null)
				{
					m_CastedSpell = spell;
					bCastNextSpell = false;
				}
			}
		}
	}

	private SpellPrototype GetLianZhaoSpellPrototype()
	{
		List<List<long>> lianZhaoInfo = WorldManager.Instance.m_PlayerEntity.m_SpellManager.GetLianZhaoInfo((int)WorldManager.Instance.m_PlayerEntity.m_SpellManager.curTaoluType);
		SpellPrototype spellPrototype = null;
		if (lianZhaoStartProto != null && lianZhaoInfo != null)
		{
			for (int i = 0; i < lianZhaoInfo.Count; i++)
			{
				if (lianZhaoInfo[i].Count <= 0 || lianZhaoInfo[i][0] != lianZhaoStartProto.id || m_CastedSpell == null || !m_CastedSpell.postCastDelay)
				{
					continue;
				}
				int num = -1;
				long id = m_CastedSpell.m_SpellPrototype.id;
				for (int j = 0; j < lianZhaoInfo[i].Count; j++)
				{
					if (lianZhaoInfo[i][j] == id)
					{
						num = j + 1;
						break;
					}
				}
				if (num != -1 && lianZhaoInfo[i].Count > num)
				{
					spellPrototype = SpellPrototype.GetSpellProtype(lianZhaoInfo[i][num]);
					break;
				}
			}
		}
		if (spellPrototype != null)
		{
			return spellPrototype;
		}
		return lianZhaoStartProto;
	}

	private void CastSpell()
	{
		if (lianZhaoStartProto == null && spellProto != null)
		{
			lianZhaoStartProto = spellProto;
		}
		SpellPrototype lianZhaoSpellPrototype = GetLianZhaoSpellPrototype();
		if (lianZhaoSpellPrototype != null)
		{
			if (bCastNextSpell)
			{
				CastSpellReal(lianZhaoSpellPrototype, lianZhaoSpellPrototype.id != lianZhaoStartProto.id, lianZhaoStartProto);
			}
			CheckCanLianZhao();
			if (!m_CanLianZhao)
			{
				ExitLianZhaoState();
			}
		}
	}

	private void CheckCanLianZhao()
	{
		if (m_CanLianZhao || lianZhaoStartProto == null || m_PlayerSpell == null)
		{
			return;
		}
		m_PlayerLianZhao = m_PlayerSpell.GetLianZhaoInfo((int)m_PlayerSpell.curTaoluType);
		if (m_PlayerLianZhao != null && m_PlayerLianZhao.Count > index)
		{
			m_CurLianZhao = m_PlayerLianZhao[index];
			if (m_CurLianZhao.Count > 1)
			{
				m_CanLianZhao = true;
			}
		}
	}

	private void UpdateLianZhaoList()
	{
		if (!m_CanLianZhao)
		{
			return;
		}
		m_PlayerLianZhao = m_PlayerSpell.GetLianZhaoInfo((int)m_PlayerSpell.curTaoluType);
		if (m_PlayerLianZhao == null)
		{
			m_CanLianZhao = false;
			return;
		}
		m_CurLianZhao = m_PlayerLianZhao[index];
		if (m_CurLianZhao == null || m_CurLianZhao.Count < 2)
		{
			ExitLianZhaoState();
		}
	}

	private void UpdateLianZhaoSpell()
	{
		UpdateCastedSpell();
		if (!m_CanLianZhao)
		{
			return;
		}
		if (m_CastedSpell == null)
		{
			ExitLianZhaoState();
		}
		else if (!m_CurLianZhao.Contains(m_CastedSpell.m_SpellPrototype.id))
		{
			ExitLianZhaoState();
		}
		else
		{
			if (!m_CastedSpell.postCastDelay)
			{
				return;
			}
			long num = 0L;
			for (int i = 0; i < m_CurLianZhao.Count; i++)
			{
				if (m_CastedSpell.m_SpellPrototype.id != m_CurLianZhao[i])
				{
					continue;
				}
				if (i == m_CurLianZhao.Count - 1)
				{
					num = m_CurLianZhao[0];
					if (lianZhaoStartProto.id != num)
					{
						lianZhaoStartProto = SpellPrototype.GetSpellProtype(num);
					}
				}
				else
				{
					num = m_CurLianZhao[i + 1];
				}
			}
			RefreshUI(num, isLianZhao: true);
			bCastNextSpell = true;
		}
	}

	private void ExitLianZhaoState()
	{
		if (m_CurLianZhao != null && m_CurLianZhao.Count > 0)
		{
			RefreshUI(m_CurLianZhao[0], isLianZhao: true);
		}
		else if (lianZhaoStartProto != null)
		{
			RefreshUI(lianZhaoStartProto.id, isLianZhao: true);
		}
		m_CanLianZhao = false;
		lianZhaoStartProto = null;
		bCastNextSpell = true;
	}

	public void OnClearData()
	{
		spellCDLefts.Clear();
		spellCDs.Clear();
		m_CanLianZhao = false;
		lianZhaoStartProto = null;
	}

	public void CheckSkillChainCoolDownState()
	{
		m_PlayerLianZhao = m_PlayerSpell.GetLianZhaoInfo((int)m_PlayerSpell.curTaoluType);
		SpellPrototype spellPrototype = null;
		if (m_PlayerLianZhao == null || m_PlayerLianZhao.Count <= index)
		{
			return;
		}
		m_CurLianZhao = m_PlayerLianZhao[index];
		if (m_CurLianZhao.Count <= 0)
		{
			return;
		}
		for (int i = 0; i < m_CurLianZhao.Count; i++)
		{
			if (m_PlayerSpell.GetSpellCDLeft(m_CurLianZhao[i]) > 0f)
			{
				spellPrototype = SpellPrototype.GetSpellProtype(m_CurLianZhao[i]);
				spellCDs[spellPrototype] = (float)GetAverageCD(spellPrototype) / 1000f;
				spellCDLefts[spellPrototype] = WorldManager.Instance.m_PlayerEntity.m_SpellManager.GetSpellCDLeft(spellPrototype.id);
				if (i == 0)
				{
					spellCdCorutine = AppGame.Instance.StartCoroutine(EWaitCoolDown(spellPrototype));
				}
				else
				{
					AppGame.Instance.StartCoroutine(EWaitCoolDown(spellPrototype));
				}
			}
		}
	}

	public void RefreshSlayListenerSkillUI(long skillId)
	{
		if (skillId == 0L)
		{
			base.gameObject.SetActive(value: false);
			RefreshUI(skillId);
			m_Hightlight.SetActivate(active: false);
			return;
		}
		base.gameObject.SetActive(value: true);
		if (spellProto == null || skillId != spellProto.id)
		{
			RefreshUI(skillId);
			if (m_SKillName != null)
			{
				m_SKillName.SetLocalText(SpellPrototype.GetNameStr(spellProto));
			}
		}
		if (spellProto == null || WorldManager.Instance.m_PlayerEntity.m_SpellManager.GetSpellCDLeft(spellProto.id) <= 0f)
		{
			m_Hightlight.SetActivate(active: true);
		}
	}

	public void RefreshReplaceListenerSkillUI(long replaceToSkillId)
	{
		if (replaceToSkillId == 0L)
		{
			if (spellProto == null || m_OriginalSkillId != spellProto.id)
			{
				RefreshUI(m_OriginalSkillId);
			}
			m_Hightlight.SetActivate(active: false);
			return;
		}
		if (spellProto == null || replaceToSkillId != spellProto.id)
		{
			RefreshUI(replaceToSkillId);
		}
		if (spellProto == null || WorldManager.Instance.m_PlayerEntity.m_SpellManager.GetSpellCDLeft(spellProto.id) <= 0f)
		{
			m_Hightlight.SetActivate(active: true);
		}
	}

	public long GetOriginalSkillId()
	{
		return m_OriginalSkillId;
	}

	private int GetAverageCD(SpellPrototype spell)
	{
		List<List<long>> lianZhaoInfo = m_PlayerSpell.GetLianZhaoInfo((int)m_PlayerSpell.curTaoluType);
		if (lianZhaoInfo == null || index >= lianZhaoInfo.Count)
		{
			return spell.GetCoolDown(PlayerController.Instance);
		}
		List<long> list = lianZhaoInfo[index];
		SpellPrototype spellPrototype = null;
		int num = 0;
		int num2 = 0;
		foreach (long item in list)
		{
			spellPrototype = SpellPrototype.GetSpellProtype(item);
			if (spellPrototype != null)
			{
				num += spellPrototype.GetCoolDown(PlayerController.Instance);
				num2++;
			}
		}
		if (num2 > 0)
		{
			return num / num2;
		}
		return 0;
	}

	private void UpdateCastedSpell()
	{
		if (m_CastedSpell != null && (PlayerController.Instance.m_CurSpellList == null || PlayerController.Instance.m_CurSpellList.Count == 0 || !PlayerController.Instance.m_CurSpellList.Contains(m_CastedSpell)))
		{
			m_CastedSpell = null;
		}
	}
}
