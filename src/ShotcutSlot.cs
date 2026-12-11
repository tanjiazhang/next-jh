using System.Collections;
using Excalibur;
using SweetPotato;
using TMPro;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ShotcutSlot : MonoBehaviour
{
	public ShotcutExecuter shotcutExecuter;

	public GameObject obj_Select;

	public Image img_Item;

	public Image img_CooldownMask;

	public TextMeshProUGUI txt_Count;

	public TextMeshProUGUI txt_Counter;

	public TextMeshProUGUI txt_Key;

	public Button btn_This;

	public RectTransform rtf_Flash;

	public RectTransform rtf_FlashStart;

	public RectTransform rtf_FlashEnd;

	public GameObject shoubingtip;

	public GameObject keybg;

	private int slotIndex;

	private long[] itemid = new long[2];

	private bool[] canuse = new bool[2];

	private bool[] cooldown = new bool[2];

	private bool[] needRefresh = new bool[2];

	private float coolTime = 15f;

	private float[] coolTimer = new float[2];

	private static readonly ProfilerMarker m_NpcMarker2 = new ProfilerMarker("Npc");

	private static readonly ProfilerMarker m_NpcMarker1 = new ProfilerMarker("Npc2");

	private static readonly ProfilerMarker m_NpcMarker3 = new ProfilerMarker("Npc3");

	public int SlotIndex
	{
		get
		{
			return slotIndex;
		}
		set
		{
			slotIndex = value;
		}
	}

	private void Start()
	{
		PointerInOutClickComponnet orAddComponent = this.GetOrAddComponent<PointerInOutClickComponnet>();
		if (AppGame.Instance.m_MobileTest)
		{
			orAddComponent.On_MouseClick = OnMouseIn;
		}
		else
		{
			orAddComponent.On_MouseIn = OnMouseIn;
			orAddComponent.On_MouseOut = OnMouseOut;
		}
		btn_This.onClick.AddListener(OnCurrentShotcutMouseClick);
		rtf_Flash.parent.SetActivate(active: false);
	}

	private void OnMouseOut(PointerEventData obj)
	{
		if (!AppGame.Instance.m_MobileTest)
		{
			(FormManager.Instance.GetForm(FormType.FORM_TYPE_COMMON_TIP_VIEW) as CommonTipView)?.HideQuestRewardItem();
		}
	}

	private void Update()
	{
		if (WorldManager.Instance != null && WorldManager.Instance.m_PlayerEntity != null && PlayerController.Instance != null && PlayerController.Instance.m_PlayerEntity != null)
		{
			CoolDown();
		}
	}

	private void OnMouseIn(PointerEventData obj)
	{
		if (!AppGame.Instance.m_MobileTest)
		{
			Item firstItem = MonoSingleton<ShotcutExecuter>.Instance.PlayerStorage.GetFirstItem(itemid[MonoSingleton<ShotcutExecuter>.Instance.Currentpage]);
			if (firstItem != null)
			{
				(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView)?.ShowQuestRewardItem(firstItem, mbFromDaTing: true);
			}
		}
	}

	public void SetKeyText(KeyValue value)
	{
		if (AppGame.Instance.m_MobileTest)
		{
			shoubingtip.SetActivate(active: false);
			txt_Key.SetActivate(active: false);
			keybg.SetActivate(active: false);
			return;
		}
		if (!WorldManager.Instance.IsShouBing())
		{
			shoubingtip.SetActivate(active: false);
			txt_Key.SetActivate(active: true);
			keybg.SetActivate(active: true);
		}
		else
		{
			shoubingtip.SetActivate(active: true);
			txt_Key.SetActivate(active: false);
			keybg.SetActivate(active: false);
		}
		txt_Key.SetLocalText(Singleton<InputKit>.Instance.GetKeyDes(value));
	}

	public void OnUseItem()
	{
		if (!canuse[MonoSingleton<ShotcutExecuter>.Instance.Currentpage] || !cooldown[MonoSingleton<ShotcutExecuter>.Instance.Currentpage] || !MonoSingleton<ShotcutExecuter>.Instance.PlayerStorage.UseItem(MonoSingleton<ShotcutExecuter>.Instance.PlayerStorage.GetFirstItem(itemid[MonoSingleton<ShotcutExecuter>.Instance.Currentpage])))
		{
			return;
		}
		UseItem();
		if (MonoSingleton<ShotcutExecuter>.Instance.PlayerStorage.GetItemCount(itemid[MonoSingleton<ShotcutExecuter>.Instance.Currentpage]) > 0)
		{
			float itemUseCD = MonoSingleton<ShotcutExecuter>.Instance.PlayerStorage.GetFirstItem(itemid[MonoSingleton<ShotcutExecuter>.Instance.Currentpage]).GetItemUseCD();
			if (itemUseCD != -1f)
			{
				coolTime = itemUseCD;
			}
			coolTimer[MonoSingleton<ShotcutExecuter>.Instance.Currentpage] = ((itemUseCD == -1f) ? coolTime : itemUseCD);
		}
		UpdateCoolFillAmount();
	}

	public void UseItem()
	{
		Item firstItem = MonoSingleton<ShotcutExecuter>.Instance.PlayerStorage.GetFirstItem(itemid[MonoSingleton<ShotcutExecuter>.Instance.Currentpage]);
		MonoSingleton<ShotcutExecuter>.Instance.PlayerStorage.RemoveItem(firstItem, 1);
		MonoSingleton<ShotcutExecuter>.Instance.RefresSlotUI();
		needRefresh[MonoSingleton<ShotcutExecuter>.Instance.Currentpage] = true;
	}

	private void CoolDown()
	{
		using (m_NpcMarker2.Auto())
		{
			for (int i = 0; i < coolTimer.Length; i++)
			{
				if (MonoSingleton<ShotcutExecuter>.Instance.Currentpage < itemid.Length)
				{
					Item firstItem = MonoSingleton<ShotcutExecuter>.Instance.PlayerStorage.GetFirstItem(itemid[MonoSingleton<ShotcutExecuter>.Instance.Currentpage]);
					if (firstItem != null)
					{
						coolTimer[i] = firstItem.GetCurItemUseCD();
						cooldown[i] = coolTimer[i] <= 0f;
					}
					else
					{
						coolTimer[i] = 0f;
						cooldown[i] = true;
					}
				}
			}
		}
		using (m_NpcMarker1.Auto())
		{
			UpdateCoolFillAmount();
		}
		using (m_NpcMarker3.Auto())
		{
			if (needRefresh[MonoSingleton<ShotcutExecuter>.Instance.Currentpage] && cooldown[MonoSingleton<ShotcutExecuter>.Instance.Currentpage])
			{
				StartCoroutine(FlashAnim());
			}
		}
	}

	public void UpdateCoolFillAmount()
	{
		txt_Counter.SetLocalText((coolTimer[MonoSingleton<ShotcutExecuter>.Instance.Currentpage] > 0f) ? coolTimer[MonoSingleton<ShotcutExecuter>.Instance.Currentpage].ToString("#0.0") : "");
		img_CooldownMask.fillAmount = Mathf.Clamp01(coolTimer[MonoSingleton<ShotcutExecuter>.Instance.Currentpage] / coolTime);
	}

	public void RefreshUI(long itemid, int itemCount)
	{
		ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(itemid);
		bool flag = itemPrototype != null;
		img_Item.gameObject.SetActive(flag);
		canuse[MonoSingleton<ShotcutExecuter>.Instance.Currentpage] = false;
		this.itemid[MonoSingleton<ShotcutExecuter>.Instance.Currentpage] = itemid;
		if (flag)
		{
			canuse[MonoSingleton<ShotcutExecuter>.Instance.Currentpage] = true;
			img_Item.sprite = Tools.GetIconSprite(IconType.IT_ITEM, itemPrototype.icon);
			txt_Count.SetLocalText((itemCount > 99) ? "99+" : itemCount.ToString());
		}
	}

	private void OnCurrentShotcutMouseClick()
	{
		MonoSingleton<ShotcutExecuter>.Instance.OnUseItem(slotIndex);
	}

	public void SetSelected(int currentSlot)
	{
		obj_Select.SetActive(slotIndex == currentSlot);
	}

	private IEnumerator FlashAnim()
	{
		needRefresh[MonoSingleton<ShotcutExecuter>.Instance.Currentpage] = false;
		rtf_Flash.parent.gameObject.SetActivate(active: true);
		rtf_Flash.gameObject.SetActive(value: true);
		Vector2 anchoredPosition = rtf_FlashStart.anchoredPosition;
		Vector2 end = rtf_FlashEnd.anchoredPosition;
		float speed = 10f;
		rtf_Flash.anchoredPosition = anchoredPosition;
		while (rtf_Flash.anchoredPosition.x >= end.x)
		{
			rtf_Flash.anchoredPosition += -Vector2.one * speed;
			yield return null;
		}
		rtf_Flash.anchoredPosition = end;
		rtf_Flash.gameObject.SetActive(value: false);
		rtf_Flash.parent.gameObject.SetActivate(active: false);
	}
}
