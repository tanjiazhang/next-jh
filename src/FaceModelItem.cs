using System.Collections;
using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class FaceModelItem : MonoBehaviour
{
	public FaceModelView modelView;

	public Image icon;

	public RectTransform lockMask;

	public Image select;

	public Item m_Item;

	public Button btn;

	public bool locked;

	private void Awake()
	{
		btn.onClick.AddListener(OnBtnSelect);
	}

	public void OnInit(Item _item)
	{
		this.SetActivate(active: true);
		m_Item = _item;
		Refresh();
	}

	public void Refresh()
	{
		if (m_Item == null || WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItemCount(m_Item.m_pProtoId) > 0)
		{
			locked = false;
		}
		else
		{
			locked = true;
		}
		lockMask.SetActivate(locked);
		Sprite iconSprite;
		if (m_Item == null)
		{
			iconSprite = Tools.GetIconSprite(IconType.IT_FaceModel, $"{WorldManager.Instance.m_PlayerEntity.m_PlayerPrototype.clothesId}");
		}
		else
		{
			int.TryParse(m_Item.GetItemPro().miscvalue1, out var result);
			iconSprite = Tools.GetIconSprite(IconType.IT_FaceModel, $"{result}");
		}
		icon.sprite = iconSprite;
	}

	public void UnSelect()
	{
		select.SetActivate(active: false);
	}

	private IEnumerator WaitMask()
	{
		yield return new WaitForSeconds(0.5f);
		modelView.clickMask.SetActivate(active: false);
	}

	public void OnBtnSelect()
	{
		if (modelView.m_Item == null || modelView.m_Item != m_Item)
		{
			MessageBox.Instance.Show(LocalString.remaincurface, delegate
			{
				modelView.SetFace = true;
				OnSelect();
			}, confirmBtnOnly: false, LocalString.remain, LocalString.noneed, delegate
			{
				modelView.SetFace = false;
				OnSelect();
			});
		}
	}

	public void OnSelect()
	{
		if (modelView.m_Item == null || modelView.m_Item != m_Item)
		{
			modelView.clickMask.SetActivate(active: true);
			modelView.OnSelect(this);
			select.SetActivate(active: true);
			(HintUILayer.Instance.FindOrElsePushForm("CommonTipView") as CommonTipView).ShowYun();
			StartCoroutine(WaitMask());
		}
	}
}
