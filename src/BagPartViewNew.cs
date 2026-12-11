using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class BagPartViewNew : MonoBehaviour
{
	private static BagPartViewNew instance;

	public BagRegulator bagRegulator;

	public ItemDetailView detailPanel;

	public Button itemDetailMask;

	public static BagPartViewNew Instance => instance;

	private void Awake()
	{
		if (instance != null)
		{
			Object.Destroy(this);
		}
		instance = this;
		itemDetailMask.onClick.AddListener(delegate
		{
			ShowItem(null);
			itemDetailMask.gameObject.SetActive(value: false);
		});
	}

	public void Open()
	{
		bagRegulator.gameObject.SetActive(value: true);
		bagRegulator.InitStorage(WorldManager.Instance.m_PlayerEntity.m_itemStorage);
		itemDetailMask.gameObject.SetActive(value: false);
	}

	public void ShowItem(UIItemData item)
	{
		detailPanel.ShowItem(item as Item);
		detailPanel.SetPosition(detailPanel.rtf_FromItem.localPosition);
	}

	public void ResetShow()
	{
		bagRegulator.ResetData();
	}
}
