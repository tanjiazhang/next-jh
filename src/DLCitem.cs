using System.Collections.Generic;
using SweetPotato;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DLCitem : UIItemSlot, IPointerClickHandler, IEventSystemHandler
{
	public DLCView view;

	public Text des;

	public Text nameonpanel;

	public Text myname;

	public Text price;

	public RawImage pic;

	public Button buy;

	public Button restore;

	public Button entergame;

	public DLCPrototype data;

	public List<GameObject> PurchasedShowImgs;

	public List<GameObject> unPurchasShowImgs;

	public void OnPointerClick(PointerEventData eventData)
	{
		OnClickItem();
	}

	protected override void OnReset()
	{
		base.OnReset();
		data = GetItemData<DLCPrototype>();
		if (data == null)
		{
			return;
		}
		myname.text = Stringlang.GetStr(data.name);
		price.text = data.price.ToString();
		pic.texture = ResourceManager.Instance.GetTexture("Texture/DLCIMG/" + data.pic.ToString());
		if ((data.id & (UploadFile.buyflag >> 16)) != 0)
		{
			foreach (GameObject purchasedShowImg in PurchasedShowImgs)
			{
				purchasedShowImg.SetActive(value: true);
			}
			{
				foreach (GameObject unPurchasShowImg in unPurchasShowImgs)
				{
					unPurchasShowImg.SetActive(value: false);
				}
				return;
			}
		}
		foreach (GameObject purchasedShowImg2 in PurchasedShowImgs)
		{
			purchasedShowImg2.SetActive(value: false);
		}
		foreach (GameObject unPurchasShowImg2 in unPurchasShowImgs)
		{
			unPurchasShowImg2.SetActive(value: true);
		}
	}

	protected override void OnSelected()
	{
		if (data != null)
		{
			des.text = Stringlang.GetStr(data.des);
			myname.text = Stringlang.GetStr(data.name);
			nameonpanel.text = Stringlang.GetStr(data.name);
			price.text = data.price.ToString();
			view.selectitem = this;
		}
		if ((data.id & (UploadFile.buyflag >> 16)) != 0 || AppGame.Instance.IsPC)
		{
			buy.gameObject.SetActive(value: false);
			entergame.gameObject.SetActive(value: true);
			restore.gameObject.SetActive(value: false);
		}
		else
		{
			buy.gameObject.SetActive(value: true);
			entergame.gameObject.SetActive(value: false);
		}
		base.OnSelected();
	}

	public override void OnClickItem()
	{
		base.OnClickItem();
	}
}
