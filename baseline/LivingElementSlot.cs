using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class LivingElementSlot : UIItemSlot, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	[SerializeField]
	private Image _imgQuality;

	[SerializeField]
	private Image _imgIcon;

	[SerializeField]
	private TextMeshProUGUI _curCount;

	private RectTransform _rect;

	private LivingElementData data;

	private Camera uiCamera;

	private ItemPrototype prototype;

	protected override void Awake()
	{
		base.Awake();
		_rect = (RectTransform)base.transform;
		_rect.pivot = Vector2.one * 0.5f;
		if (AppGame.Instance != null && AppGame.Instance._UiCamera != null)
		{
			uiCamera = AppGame.Instance.uiCamera;
		}
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		Singleton<LivingSystem>.Instance.ItemDesTip(prototype);
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		Singleton<LivingSystem>.Instance.ItemDesTip();
	}

	protected override void OnReset()
	{
		base.OnReset();
		data = GetItemData<LivingElementData>();
		if (data != null)
		{
			long iD = data.ID;
			int count = data.Count;
			int itemCount = WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItemCount(iD);
			int makeCount = Singleton<LivingSystem>.Instance.MakeCount;
			int num = ((makeCount == 0) ? count : (count * makeCount));
			prototype = ItemPrototype.GetItemPrototype(iD);
			int minimumValue = BaseProbability.GetMinimumValue(prototype.quality);
			_imgQuality.sprite = Tools.GetIconByQua(minimumValue);
			_imgIcon.sprite = Tools.GetIconSprite(IconType.IT_ITEM, prototype.icon);
			_curCount.SetLocalText((itemCount < num) ? $"<color={NormalColor.CaiLiaoBuZu}>{itemCount}</color>/{num}" : $"{itemCount}/{num}");
		}
	}
}
