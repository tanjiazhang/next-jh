using System;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato.QuestViewNew;

public class QuestRewardItemTipByXSY : MonoBehaviour
{
	public TextMeshProUGUI m_ItemName;

	public TextMeshProUGUI m_ItemTextDes;

	public TextMeshProUGUI m_ItemTextQuality;

	public TextMeshProUGUI m_ItemTextLevel;

	public TextMeshProUGUI m_ItemTextUseDes;

	public Image m_ItemIcon;

	public Image m_ItemBg;

	private RectTransform m_Rect;

	public CanvasScaler m_CanvasScaler;

	public TextMeshProUGUI m_ItemTextFromDes;

	public TextMeshProUGUI m_ItemTextSourceDes;

	public GameObject fromGO;

	public GameObject sourceGO;

	public NpcEntity entity;

	public RectTransform img_key;

	public RectTransform img_rein;

	private void Awake()
	{
		base.gameObject.SetActive(value: false);
		ShowKeyOrRein(!WorldManager.Instance.IsShouBing());
		if (AppGame.Instance.m_MobileTest)
		{
			fromGO.transform.GetChild(0).GetOrAddComponent<Button>().onClick.AddListener(ShowItemSourceOnMap);
		}
	}

	private void OnEnable()
	{
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Combine(instance.onMPEvent, new MPEventManager.OnEventHandler(OnMPEventHandler));
	}

	private void OnDisable()
	{
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnMPEventHandler));
	}

	private bool OnMPEventHandler(MPEventArgs args)
	{
		if (args.Type == MPETypes.Switch_Rein)
		{
			ShowKeyOrRein(!WorldManager.Instance.IsShouBing());
		}
		return true;
	}

	private void Update()
	{
		if ((Input.GetKeyDown(KeyCode.Q) || (WorldManager.Instance.IsShouBing() && WorldManager.Instance.m_PlayerInputAction != null && WorldManager.Instance.m_PlayerInputAction.UI.ZhuiZongWuPin.WasPerformedThisFrame())) && entity != null)
		{
			ShowItemSourceOnMap();
		}
		ShowKeyOrRein(!WorldManager.Instance.IsShouBing());
	}

	private void ShowItemSourceOnMap()
	{
		HideItemTip();
		WorldManager.Instance.m_PlayerEntity.m_CustomMapMuBiaoPos = entity.savePos;
		MapManager.Instance?.OpenMapViewAndSetMapShowPos(entity.savePos);
	}

	public void ShowItemTip(Item item, bool mbFromDaTing = false, bool equipRefresh = false)
	{
		base.gameObject.SetActive(value: true);
		m_Rect = GetComponent<RectTransform>();
		if (item.Proto_NOS().type == 1 && !equipRefresh)
		{
			m_ItemTextQuality.SetLocalText(LocalString.quality3);
			m_ItemTextLevel.SetLocalText(LocalString.level7);
			m_ItemName.SetLocalText(Stringlang.GetStr(item.Proto_NOS().nameId));
			m_ItemBg.sprite = Tools.GetItemBgByQua(0);
			if (mbFromDaTing)
			{
				BaseProbability info = BaseProbability.GetInfo(item.Proto_NOS().levelPro);
				if (info != null && info.probability != null)
				{
					int key = info.probability.First().Key;
					int key2 = info.probability.Last().Key;
					if (key == key2)
					{
						m_ItemTextLevel.SetLocalText(LocalString.level8, Tools.NumberToChinese(key2 + 1));
					}
					else
					{
						m_ItemTextLevel.SetLocalText(LocalString.level9, Tools.NumberToChinese(key + 1), Tools.NumberToChinese(key2 + 1));
					}
				}
			}
		}
		else
		{
			m_ItemTextQuality.SetLocalText(LocalString.quality2, item.QualityDes_NOS);
			m_ItemTextLevel.SetLocalText(LocalString.level6, Tools.GetLevelDes(item.m_Level, item.Proto_NOS().type == 1));
			m_ItemName.SetLocalText(item.NameDes_NOS);
			m_ItemBg.sprite = Tools.GetItemBgByQua(item.m_Quality);
		}
		m_ItemIcon.sprite = item.Icon_NOS();
		m_ItemTextUseDes.SetLocalText(item.GetItemMiscvaluePurpose());
		RefreshSourceDes(item, item.Proto_NOS().type != 1);
		m_ItemTextDes.SetLocalText(item.Description_NOS);
		SetMouseFollow();
	}

	public void ShowItemTip(Item item, Vector2 pos, bool mbFromDaTing = false, bool equipRefresh = false)
	{
		ShowItemTip(item, mbFromDaTing, equipRefresh);
		m_Rect.anchoredPosition = pos;
	}

	private void RefreshSourceDes(Item item, bool active = true)
	{
		if (!active)
		{
			entity = null;
			fromGO.SetActivate(active: false);
			sourceGO.SetActivate(active: true);
			m_ItemTextSourceDes.SetLocalText(LocalString.unknownsource);
			return;
		}
		entity = item.GetItemFromDes();
		if (entity == null)
		{
			fromGO.SetActivate(active: false);
			entity = null;
		}
		else
		{
			fromGO.SetActivate(active: true);
			string text = $"{entity.GetNpcName()}({(int)entity.savePos.x},{(int)entity.savePos.z})";
			m_ItemTextFromDes.SetLocalText(text);
		}
		string sourceDes = item.Proto_NOS().GetSourceDes();
		if (Tools.IsStrAvailable(sourceDes))
		{
			sourceGO.SetActivate(active: true);
			string[] array = sourceDes.Split("|");
			m_ItemTextSourceDes.SetLocalText(array[0]);
		}
		else if (entity == null)
		{
			sourceGO.SetActivate(active: true);
			m_ItemTextSourceDes.SetLocalText(LocalString.nosource);
		}
		else
		{
			sourceGO.SetActivate(active: false);
		}
	}

	public void HideItemTip()
	{
		base.gameObject.SetActive(value: false);
	}

	private void SetMouseFollow()
	{
		Vector2 vector = Input.mousePosition;
		float num = m_CanvasScaler.referenceResolution.x / (float)Screen.width;
		float num2 = m_CanvasScaler.referenceResolution.y / (float)Screen.height;
		m_Rect.anchoredPosition = vector * ((num > num2) ? num : num2) - m_CanvasScaler.referenceResolution / 2f;
		Tools.SetUIInScreen(GetComponent<RectTransform>());
	}

	public void ShowKeyOrRein(bool isKey = true)
	{
		if (AppGame.Instance.m_MobileTest)
		{
			img_key.SetActivate(active: false);
			img_rein.SetActivate(active: false);
		}
		else
		{
			img_key.SetActivate(isKey);
			img_rein.SetActivate(!isKey);
		}
	}
}
