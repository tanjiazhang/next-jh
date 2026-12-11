using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class ChuanWenItemSlot : UIItemSlot
{
	public ChuanWenView chuanWenView;

	public ChuanWen itemData;

	public Text text1;

	public Text text2;

	public Image chuanWenHeadIcon;

	public Transform detailJia;

	public Transform detailPart;

	public Transform btnTrans;

	public Transform tagimg;

	private bool bShow;

	protected override void OnReset()
	{
		base.OnReset();
		bShow = false;
		itemData = GetItemData<ChuanWen>();
		if (itemData == null)
		{
			return;
		}
		if (itemData.istag)
		{
			base.transform.SetAsLastSibling();
			detailPart.Find("tagbtn/Text").GetComponent<Text>().text = LocalString.cancelcomplete;
			base.transform.Find("bg/tagimg").gameObject.SetActive(value: true);
		}
		else
		{
			base.transform.SetAsFirstSibling();
			detailPart.Find("tagbtn/Text").GetComponent<Text>().text = LocalString.chuanwencomplete;
			base.transform.Find("bg/tagimg").gameObject.SetActive(value: false);
		}
		UIItemGrid component = base.gameObject.transform.parent.GetComponent<UIItemGrid>();
		if (component == null || component.m_template == null)
		{
			return;
		}
		Vector2 sizeDelta = component.m_template.GetComponent<RectTransform>().sizeDelta;
		GetComponent<RectTransform>().sizeDelta = new Vector2(sizeDelta.x, sizeDelta.y);
		if (detailJia != null)
		{
			detailJia.gameObject.SetActive(value: true);
		}
		if (btnTrans != null)
		{
			btnTrans.localRotation = Quaternion.Euler(new Vector3(0f, 0f, 0f));
		}
		if (text1 != null)
		{
			text1.text = itemData.title;
		}
		if (detailPart != null)
		{
			text2.text = DataManager.ParseString(null, itemData.content);
			detailPart.transform.gameObject.SetActive(value: false);
		}
		if (!(chuanWenHeadIcon != null))
		{
			return;
		}
		if (WorldManager.Instance.IsPlayer(itemData.roleId))
		{
			PlayerPrototype playerPrototype = WorldManager.Instance.m_PlayerEntity.m_PlayerPrototype;
			if (playerPrototype != null)
			{
				chuanWenHeadIcon.sprite = Tools.GetIconSprite(IconType.IT_HEAD, playerPrototype.headicon);
				chuanWenHeadIcon.SetNativeSize();
			}
			return;
		}
		NpcPrototype infoById = NpcPrototype.GetInfoById(itemData.roleId);
		if (infoById != null)
		{
			NpcPrototypeBase npcBaseByGuid = NpcPrototypeBase.GetNpcBaseByGuid(itemData.roleId);
			if (npcBaseByGuid != null)
			{
				chuanWenHeadIcon.sprite = Tools.GetIconSprite(IconType.IT_HEAD, npcBaseByGuid.headicon.ToString());
			}
			else
			{
				chuanWenHeadIcon.sprite = Tools.GetIconSprite(IconType.IT_HEAD, NpcPrototypeBase.mTemplateList[infoById.baseId].headicon.ToString());
			}
			chuanWenHeadIcon.SetNativeSize();
		}
		else
		{
			DebugManager.ExDebugLogErrorFormat("npcPrototype==null,guid:{0}", itemData.roleId);
		}
	}

	public void SetTag(Text btntext)
	{
		itemData.istag = !tagimg.gameObject.activeSelf;
		tagimg.gameObject.SetActive(!tagimg.gameObject.activeSelf);
		if (itemData.istag)
		{
			base.transform.SetAsLastSibling();
		}
		if (!itemData.istag)
		{
			string text = (btntext.text = LocalString.chuanwencomplete);
		}
		else
		{
			string text = (btntext.text = LocalString.cancelcomplete);
		}
	}

	protected override void OnSelected()
	{
		if (itemData != null)
		{
			bShow = !bShow;
			if (detailJia != null)
			{
				detailJia.transform.gameObject.SetActive(!bShow);
			}
			if (btnTrans != null)
			{
				btnTrans.localRotation = (bShow ? Quaternion.Euler(new Vector3(0f, 0f, 180f)) : Quaternion.Euler(new Vector3(0f, 0f, 0f)));
			}
			if (detailPart != null)
			{
				detailPart.transform.gameObject.SetActive(bShow);
			}
			_ = chuanWenView != null;
		}
	}
}
