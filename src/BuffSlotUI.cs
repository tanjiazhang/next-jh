using System.Collections.Generic;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class BuffSlotUI : MonoBehaviour
{
	[SerializeField]
	private BuffContainer container;

	private SpellAura aura;

	private CanvasGroup cg_Buff;

	[Header("UI界面上的")]
	[SerializeField]
	private Image img_Buffbg;

	[SerializeField]
	private Image img_Icon;

	[SerializeField]
	private TextMeshProUGUI txt_Counter;

	[SerializeField]
	private TextMeshProUGUI txt_BuffNum;

	[SerializeField]
	private Sprite sp_Buff;

	[SerializeField]
	private Sprite sp_BuffDe;

	[SerializeField]
	private Image mask;

	[SerializeField]
	private Sprite sp_BuffCounter;

	[SerializeField]
	private Sprite sp_BuffDeCounter;

	[SerializeField]
	private Transform trans_Icon;

	[SerializeField]
	private GameObject up;

	[SerializeField]
	private GameObject down;

	[Header("npc头顶上的")]
	[SerializeField]
	private MeshRenderer mr_iconBg;

	[SerializeField]
	private MeshRenderer mr_iconBuff;

	[SerializeField]
	private MeshRenderer mr_iconNumBg;

	[SerializeField]
	private Transform stm_buffPile;

	[SerializeField]
	private MeshRenderer mr_up;

	[SerializeField]
	private MeshRenderer mr_down;

	private Material mat;

	private Material matIcon;

	[HideInInspector]
	public bool ShowDes;

	private QingGong_node m_CurQingGongNode;

	private QingGongGraphMgr m_QingGongGraphMgr;

	public SpellAura Aura => aura;

	public Transform TransRect => trans_Icon;

	public string Des
	{
		get
		{
			string result = "";
			if (aura != null)
			{
				result = $"{Stringlang.GetStr(aura.m_SpellEffect.buffname)}：{Stringlang.GetStr(aura.m_SpellEffect.buffdescription)}";
			}
			if (m_CurQingGongNode != null && m_QingGongGraphMgr != null)
			{
				result = $"{Stringlang.GetStr(m_CurQingGongNode.nameId)}：{Stringlang.GetStr(m_CurQingGongNode.desId)}";
			}
			return result;
		}
	}

	private void Awake()
	{
		mask.SetActivate(active: false);
		if (stm_buffPile == null)
		{
			stm_buffPile = base.transform.FindChildCustom("text_buffpile");
		}
		PointerInOutClickComponnet orAddComponent = base.transform.GetOrAddComponent<PointerInOutClickComponnet>();
		if (AppGame.Instance.m_MobileTest)
		{
			orAddComponent.On_MouseClick = OnPointerClick;
			return;
		}
		orAddComponent.On_MouseIn = OnPointerEnter;
		orAddComponent.On_MouseOut = OnPointerExit;
	}

	private void Update()
	{
		if (!container.UpdateMeshRenderer)
		{
			ShowDes = RectTransformUtility.RectangleContainsScreenPoint((RectTransform)trans_Icon, Input.mousePosition, AppGame.Instance.uiCamera);
			UpdateRemain();
		}
	}

	public void UpdateBuff(SpellAura aura)
	{
		m_CurQingGongNode = null;
		if (aura == null || aura.m_SpellEffect == null)
		{
			SetActive(active: false);
			return;
		}
		this.aura = aura;
		base.gameObject.SetActivate(active: true);
		if (container.UpdateMeshRenderer)
		{
			mr_up.SetActivate(active: true);
			mr_down.SetActivate(active: false);
			Sprite sprite = sp_Buff;
			Sprite iconSprite = Tools.GetIconSprite(IconType.IT_FIGHT_NEW, aura.m_SpellEffect.bufficon);
			SetTextColor(stm_buffPile, new Color(31f / 85f, 0.8901961f, 31f / 51f));
			if (aura.m_SpellEffect.buffType == 2)
			{
				mr_up.SetActivate(active: false);
				mr_down.SetActivate(active: true);
				sprite = sp_BuffDe;
				SetTextColor(stm_buffPile, new Color(0.9843137f, 0.2509804f, 0.2509804f));
			}
			SetText(stm_buffPile, aura.m_nStackCount.ToString());
			if (AppGame.Instance.use2dHPBar)
			{
				mr_iconBg.GetComponent<Image>().sprite = sprite;
				mr_iconBuff.GetComponent<Image>().sprite = iconSprite;
				return;
			}
			if (mat == null)
			{
				mat = new Material(Shader.Find("MYUI/ImageTransparent"));
			}
			mat.SetTexture("_MainTex", sprite.texture);
			Vector4 value = new Vector4(sprite.textureRect.width / (float)sprite.texture.width, sprite.textureRect.height / (float)sprite.texture.height, sprite.textureRect.x / (float)sprite.texture.width, sprite.textureRect.y / (float)sprite.texture.height);
			mr_iconBg.material = mat;
			mr_iconBg.material.SetVector("_MainTex_ST", value);
			if (matIcon == null)
			{
				matIcon = new Material(Shader.Find("MYUI/ImageTransparent"));
			}
			mr_iconBuff.material = matIcon;
			mr_iconBuff.material.SetTexture("_MainTex", iconSprite.texture);
			value = new Vector4(iconSprite.textureRect.width / (float)iconSprite.texture.width, iconSprite.textureRect.height / (float)iconSprite.texture.height, iconSprite.textureRect.x / (float)iconSprite.texture.width, iconSprite.textureRect.y / (float)iconSprite.texture.height);
			mr_iconBuff.material.SetVector("_MainTex_ST", value);
			return;
		}
		img_Icon.sprite = Tools.GetIconSprite(IconType.IT_FIGHT_NEW, aura.m_SpellEffect.bufficon);
		img_Buffbg.sprite = sp_Buff;
		if (mask != null)
		{
			mask.sprite = sp_BuffCounter;
		}
		txt_BuffNum.color = new Color(31f / 85f, 0.8901961f, 31f / 51f);
		if (aura.m_SpellEffect.buffType == 2)
		{
			img_Buffbg.sprite = sp_BuffDe;
			if (mask != null)
			{
				mask.sprite = sp_BuffDeCounter;
			}
			txt_BuffNum.color = new Color(0.9843137f, 0.2509804f, 0.2509804f);
		}
		UpdateRemain();
	}

	private void SetText(Transform gameObject, string text = "")
	{
		if (AppGame.Instance.use2dHPBar)
		{
			gameObject.GetComponent<TextMeshProUGUI>().SetLocalText(text);
		}
		else
		{
			gameObject.GetComponent<SuperTextMesh>().text = text;
		}
	}

	private void SetTextColor(Transform gameObject, Color color)
	{
		if (AppGame.Instance.use2dHPBar)
		{
			gameObject.GetComponent<TextMeshProUGUI>().color = color;
		}
		else
		{
			gameObject.GetComponent<SuperTextMesh>().color = color;
		}
	}

	public void UpdateQingGongBuff(KeyValuePair<int, float> dicEnuCurrent, QingGongGraphMgr qingGongGraphMgr)
	{
		base.gameObject.SetActivate(active: true);
		int key = dicEnuCurrent.Key;
		_ = dicEnuCurrent.Value;
		_ = Time.realtimeSinceStartup;
		m_QingGongGraphMgr = qingGongGraphMgr;
		m_CurQingGongNode = QingGong_node.GetInfoById(key);
		img_Icon.sprite = Tools.GetIconSprite(IconType.IT_SPELL, m_CurQingGongNode.icon);
		up.SetActivate(active: false);
		down.SetActivate(active: false);
		txt_BuffNum.color = new Color(31f / 85f, 0.8901961f, 31f / 51f);
		txt_BuffNum.SetLocalText("1");
		txt_BuffNum.SetActivate(active: false);
		UpdateRemain();
	}

	private void UpdateRemain()
	{
		float value;
		if (aura != null)
		{
			float num = aura.GetDurationRemain() / 1000f;
			int num2 = (int)(num / 60f);
			int num3 = (int)(num - (float)num2 * 60f);
			if (mask != null && num > 0f)
			{
				mask.SetActivate(active: true);
				mask.fillAmount = aura.GetDurationRemain() / (float)aura.m_nDurationMax;
			}
			else
			{
				mask.SetActivate(active: false);
			}
			txt_Counter.SetLocalText((!(num > 0f)) ? string.Empty : ((num > 60f) ? $"{num2.ToString()}:{num3.ToString()}" : $"{num3.ToString()}"));
			txt_BuffNum.SetLocalText(aura.m_nStackCount.ToString());
			txt_BuffNum.transform.parent.SetActivate(aura.m_nStackCount > 1);
		}
		else if (m_CurQingGongNode != null && m_QingGongGraphMgr != null && m_QingGongGraphMgr.m_QingGongCd.TryGetValue(m_CurQingGongNode.id, out value))
		{
			float num4 = value - Time.realtimeSinceStartup;
			int num5 = (int)(num4 / 60f);
			int num6 = (int)(num4 - (float)num5 * 60f);
			if (mask != null && num4 > 0f)
			{
				mask.SetActivate(active: true);
				mask.fillAmount = num4 / (float)m_CurQingGongNode.cd;
			}
			else
			{
				mask.SetActivate(active: false);
			}
			txt_Counter.SetLocalText((!(num4 > 0f)) ? string.Empty : ((num4 > 60f) ? $"{num5.ToString()}:{num6.ToString()}" : $"{num6.ToString()}"));
		}
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
		Tools.ShowMsgTipString(trans_Icon);
	}

	public void SetActive(bool active)
	{
		base.gameObject.SetActive(active);
	}

	public void SetPosition(int i)
	{
		new Vector3(0.08f + (float)i * 0.03f, 0f, 0f);
		float num = 0.08f + (float)i * 0.03f;
		float num2 = 0.08f;
		mr_iconBg.material.SetFloat("_PosOffsetX", num);
		mr_iconBg.material.SetFloat("_PosOffsetY", num2);
		mr_iconBg.material.SetFloat("_ScaleX", 0.038f);
		mr_iconBg.material.SetFloat("_ScaleY", 0.038f);
		mr_iconBuff.material.SetFloat("_PosOffsetX", num + 0.001f);
		mr_iconBuff.material.SetFloat("_PosOffsetY", num2 + 0.0015f);
		mr_iconBuff.material.SetFloat("_ScaleX", 0.018f);
		mr_iconBuff.material.SetFloat("_ScaleY", 0.018f);
		mr_iconNumBg.material.SetFloat("_PosOffsetX", num - 0.01f);
		mr_iconNumBg.material.SetFloat("_PosOffsetY", num2 + 0.02f);
		mr_iconNumBg.material.SetFloat("_ScaleX", 0.02f);
		mr_iconNumBg.material.SetFloat("_ScaleY", 0.02f);
		if (!AppGame.Instance.use2dHPBar)
		{
			stm_buffPile.GetComponent<SuperTextMesh>().baseOffset = new Vector3(num - 0.014f, num2 - 0.02f, 0f);
			stm_buffPile.GetComponent<SuperTextMesh>().Rebuild();
		}
		mr_up.material.SetFloat("_PosOffsetX", num + 0.01f);
		mr_up.material.SetFloat("_PosOffsetY", num2 - 0.01f);
		mr_up.material.SetFloat("_ScaleX", 0.018f);
		mr_up.material.SetFloat("_ScaleY", 0.018f);
		mr_down.material.SetFloat("_PosOffsetX", num + 0.01f);
		mr_down.material.SetFloat("_PosOffsetY", num2 - 0.01f);
		mr_down.material.SetFloat("_ScaleX", 0.018f);
		mr_down.material.SetFloat("_ScaleY", 0.018f);
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		container.msgTip.ShowTipString(TransRect, new Vector2(64f, -10f), Des);
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		container?.msgTip?.ShowTipString(base.transform, new Vector2(64f, -10f));
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		if (container.msgTip.gameObject.activeSelf)
		{
			container?.msgTip?.ShowTipString(base.transform, new Vector2(0f, 25f));
		}
		else
		{
			container.msgTip.ShowTipString(TransRect, new Vector2(0f, 25f), Des);
		}
	}
}
