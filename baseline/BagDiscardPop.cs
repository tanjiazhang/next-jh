using Excalibur;
using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class BagDiscardPop : MonoBehaviour
{
	[SerializeField]
	private InputField inputField;

	[SerializeField]
	private Button btnMask;

	[SerializeField]
	private Button btnSub;

	[SerializeField]
	private Button btnAdd;

	[SerializeField]
	private Button btnConfirm;

	[SerializeField]
	private Button btnCancel;

	[SerializeField]
	private ItemDetailView detailView;

	private Item curItem;

	private string lastInput;

	private int disCtn;

	private int itemMaxCtn;

	[SerializeField]
	private BagPartViewNew bagView;

	private void Start()
	{
		btnMask.onClick.AddListener(OnCancelClick);
		btnSub.onClick.AddListener(OnSubClick);
		btnAdd.onClick.AddListener(OnAddClick);
		btnConfirm.onClick.AddListener(OnConfirmClick);
		btnCancel.onClick.AddListener(OnCancelClick);
		inputField.onEndEdit.AddListener(OnEndEdit);
		inputField.onValueChanged.AddListener(delegate(string value)
		{
			lastInput = value;
		});
		inputField.onEndEdit.AddListener(delegate(string value)
		{
			int num = int.Parse(value);
			if (num < 1 || num > itemMaxCtn)
			{
				inputField.text = lastInput;
			}
			else
			{
				inputField.text = value;
				disCtn = num;
			}
		});
	}

	public void OnShow(Item item)
	{
		base.gameObject.SetActive(value: true);
		curItem = item;
		disCtn = 1;
		lastInput = disCtn.ToString();
		inputField.text = lastInput;
		itemMaxCtn = item.Amount_NOS;
		CommonTipView.Instance.ItemDiscardTip.ShowDiuqi(delegate(int num)
		{
			disCtn = num;
			OnConfirmClick();
		}, null, itemMaxCtn);
	}

	private void OnEndEdit(string param)
	{
		if (int.TryParse(param, out var result))
		{
			disCtn = Mathf.Clamp(result, 0, curItem.GetOverlap());
			inputField.text = disCtn.ToString();
		}
	}

	private void OnConfirmClick()
	{
		WorldManager.Instance.m_PlayerEntity.m_itemStorage.RemoveItem(curItem, disCtn);
		if (bagView != null)
		{
			bagView.ResetShow();
		}
		if (detailView.showingitem.GetOverlap() <= 0)
		{
			detailView.showingitem = null;
			detailView.ShowItem(null);
		}
		MonoSingleton<ShotcutExecuter>.Instance.RefresSlotUI();
		OnCancelClick();
	}

	private void OnCancelClick()
	{
		curItem = null;
		base.gameObject.SetActive(value: false);
	}

	private void OnSubClick()
	{
		disCtn = ((disCtn - 1 < 1) ? disCtn : (disCtn - 1));
		inputField.text = disCtn.ToString();
	}

	private void OnAddClick()
	{
		disCtn = ((disCtn + 1 > itemMaxCtn) ? disCtn : (disCtn + 1));
		inputField.text = disCtn.ToString();
	}
}
