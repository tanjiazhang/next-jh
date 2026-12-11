using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class AnqiResSlot : UIItemSlot
{
	[SerializeField]
	private Image iconBGImg;

	[SerializeField]
	private Image iconImg;

	[SerializeField]
	private RectTransform lockImg;

	[SerializeField]
	private Image learntImg;

	[SerializeField]
	private TextMeshProUGUI nameText;

	[SerializeField]
	private AnqiResearchView view;

	public Anqi_Learn data;

	private ItemPrototype proto;

	protected override void Awake()
	{
		base.Awake();
		PointerInOutClickComponnet orAddComponent = base.transform.GetOrAddComponent<PointerInOutClickComponnet>();
		orAddComponent.On_MouseIn = OnMouseIn;
		orAddComponent.On_MouseOut = OnMouseOut;
	}

	private void OnMouseIn(PointerEventData data)
	{
		Color color = mSelectSprite.color;
		color.a = 0.55f;
		mSelectSprite.color = color;
	}

	private void OnMouseOut(PointerEventData data)
	{
		Color color = mSelectSprite.color;
		color.a = 1f;
		mSelectSprite.color = color;
	}

	protected override void OnReset()
	{
		base.OnReset();
		data = GetItemData<Anqi_Learn>();
		if (data != null)
		{
			proto = ItemPrototype.GetItemPrototype(data.peifangId);
			iconImg.sprite = ItemPrototype.GetIcon(data.itemId);
			bool flag = WorldManager.Instance.m_PlayerEntity.m_PlayerUsedItemCount.ContainsKey(data.peifangId);
			lockImg.SetActivate(!flag);
			nameText.SetLocalText(ItemPrototype.GetNameStr(data.itemId, mbUseQuaColor: false));
		}
	}

	protected override void OnSelected()
	{
		AudioController.PlayBtn("system_tongyongdj");
		base.OnSelected();
		view.ShowInfo(this);
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
	}

	public void OnPointerExit(PointerEventData eventData)
	{
	}

	public void UnLock()
	{
		lockImg.SetActivate(active: false);
	}
}
