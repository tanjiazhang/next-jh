using System.Collections;
using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class EffectItemSlot : UIItemSlot
{
	public EffectItemData itemData;

	public Text effectName;

	public Text effectDesc;

	public Image iconShow;

	public Transform effectDetail;

	private RectTransform effectDetailBg;

	private Text effectDetailName;

	private Text effectDetailDesc;

	protected override void Awake()
	{
		base.Awake();
		if (effectDetail != null)
		{
			Transform transform = effectDetail.Find("bg");
			if (transform != null)
			{
				effectDetailBg = transform.GetComponent<RectTransform>();
			}
			Transform transform2 = effectDetail.Find("name");
			if (transform2 != null)
			{
				effectDetailName = transform2.GetComponent<Text>();
			}
			Transform transform3 = effectDetail.Find("desc");
			if (transform3 != null)
			{
				effectDetailDesc = transform3.GetComponent<Text>();
			}
			effectDetail.gameObject.SetActive(value: false);
		}
	}

	protected override void OnReset()
	{
		base.OnReset();
		itemData = GetItemData<EffectItemData>();
		_ = itemData;
	}

	private IEnumerator SetSlotSizeYRoutine()
	{
		yield return null;
		Vector2 sizeDelta = effectDesc.GetComponent<RectTransform>().sizeDelta;
		float y = effectDesc.GetComponent<RectTransform>().anchoredPosition.y;
		Vector3 vector = GetComponent<RectTransform>().sizeDelta;
		GetComponent<RectTransform>().sizeDelta = new Vector2(vector.x, sizeDelta.y - y);
	}

	protected override void OnSelected()
	{
		if (itemData != null)
		{
			base.OnSelected();
			StartCoroutine(ShowSpellDetailRoutine());
		}
	}

	private IEnumerator ShowSpellDetailRoutine()
	{
		if (!(effectDetail == null) && !(effectDetailBg == null) && !(effectDetailName == null) && !(effectDetailDesc == null))
		{
			effectDetail.gameObject.SetActive(value: true);
			effectDetailBg.gameObject.SetActive(value: false);
			yield return null;
			float y = effectDetailDesc.GetComponent<RectTransform>().rect.height + 60f;
			effectDetailBg.sizeDelta = new Vector2(effectDetailBg.sizeDelta.x, y);
			effectDetailBg.gameObject.SetActive(value: true);
		}
	}
}
