using System.Collections;
using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class RankDetailItemSlotNew : UIItemSlot
{
	public UIItemGrid mainGrid;

	public GameObject bgNormal;

	public GameObject expandPart;

	public GameObject bgExpand;

	public Text textSlNo;

	public Text col2;

	public Text col3;

	public Text m_desText;

	public Text m_desTitleText;

	public Text m_subTypeText;

	public GameObject roleBtnPk;

	private bool mbExpand;

	private float diff;

	protected override void Awake()
	{
		base.Awake();
		mbExpand = false;
	}

	protected override void OnReset()
	{
	}

	protected override void OnSelected()
	{
	}

	public void RefreshExpand()
	{
		StartCoroutine(RefreshExpandRoutine());
	}

	private IEnumerator RefreshExpandRoutine()
	{
		if (mainGrid.LastSelectItem != null && mainGrid.LastSelectItem != this)
		{
			RankDetailItemSlotNew rankDetailItemSlotNew = mainGrid.LastSelectItem as RankDetailItemSlotNew;
			if (rankDetailItemSlotNew != null && rankDetailItemSlotNew.mbExpand)
			{
				rankDetailItemSlotNew.RefreshExpand();
			}
		}
		mbExpand = !mbExpand;
		if (bgNormal != null)
		{
			bgNormal.gameObject.SetActive(!mbExpand);
		}
		if (expandPart != null)
		{
			expandPart.gameObject.SetActive(mbExpand);
		}
		RectTransform partSlotTrans = GetComponent<RectTransform>();
		RectTransform contentTrans = mainGrid.GetComponent<RectTransform>();
		if (mbExpand)
		{
			yield return null;
			diff = bgExpand.GetComponent<RectTransform>().sizeDelta.y - bgNormal.GetComponent<RectTransform>().sizeDelta.y;
			partSlotTrans.sizeDelta = new Vector2(partSlotTrans.sizeDelta.x, partSlotTrans.sizeDelta.y + diff);
			contentTrans.sizeDelta = new Vector2(contentTrans.sizeDelta.x, contentTrans.sizeDelta.y + diff);
		}
		else
		{
			partSlotTrans.sizeDelta = new Vector2(partSlotTrans.sizeDelta.x, partSlotTrans.sizeDelta.y - diff);
			contentTrans.sizeDelta = new Vector2(contentTrans.sizeDelta.x, contentTrans.sizeDelta.y - diff);
		}
	}

	public void OnClickRolePk()
	{
	}
}
