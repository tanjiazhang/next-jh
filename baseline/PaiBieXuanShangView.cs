using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PaiBieXuanShangView : Form
{
	public ToggleGroup mTagToggleGroup;

	private Toggle _firstToggle;

	public PaiBieXuanShangQuestView mXuanShangPanel;

	public PaiBieXuanShangRewardView mRewardPanel;

	private long _npcId;

	private int _menPaiId;

	public Button mCloseBtn;

	public Image mCurrencyIcon;

	public TextMeshProUGUI mOwnedCurrency;

	public TextMeshProUGUI mXuanShangTag;

	public TextMeshProUGUI mRewardTag;

	public RectTransform mTipsPanel;

	public Button mTipsBtn;

	public Button mTipsOkBtn;

	private Color _unselectedTagColor = new Color(0.64f, 0.627f, 0.6f);

	private Color _selectedTagColor = new Color(0.078f, 0.078f, 0.078f);

	protected override void Awake()
	{
		InitTagToggleGroup();
		if (mCloseBtn != null)
		{
			mCloseBtn.onClick.AddListener(ClosePanel);
		}
		if (mTipsBtn != null)
		{
			mTipsBtn.onClick.AddListener(OpenTips);
		}
		if (mTipsOkBtn != null)
		{
			mTipsOkBtn.onClick.AddListener(CloseTips);
		}
	}

	private new void OnEnable()
	{
		if (_firstToggle != null)
		{
			_firstToggle.isOn = true;
			mXuanShangTag.color = _selectedTagColor;
			mRewardTag.color = _unselectedTagColor;
		}
		InitPanel();
	}

	protected override bool OnMPEventHandler(MPEventArgs args)
	{
		if (args.Type == MPETypes.RefreshMenPaiCurrency)
		{
			RefreshCurrency();
		}
		return true;
	}

	private void InitPanel()
	{
		if (mXuanShangPanel != null)
		{
			mXuanShangPanel.gameObject.SetActive(value: true);
		}
		if (mRewardPanel != null)
		{
			mRewardPanel.gameObject.SetActive(value: false);
		}
		if (mTipsPanel != null)
		{
			mTipsPanel.gameObject.SetActive(value: false);
		}
	}

	private void InitTagToggleGroup()
	{
		if (!(mTagToggleGroup != null))
		{
			return;
		}
		Toggle[] componentsInChildren = mTagToggleGroup.GetComponentsInChildren<Toggle>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			int index = i;
			Toggle toggle = componentsInChildren[i];
			toggle.onValueChanged.AddListener(delegate
			{
				TagToggleValueChanged(toggle, index);
			});
			if (i == 0)
			{
				_firstToggle = toggle;
			}
		}
	}

	private void TagToggleValueChanged(Toggle changedToggle, int index)
	{
		if (mXuanShangPanel != null && index == 0)
		{
			mXuanShangPanel.gameObject.SetActive(changedToggle.isOn);
			if (changedToggle.isOn)
			{
				mXuanShangTag.color = _selectedTagColor;
				mRewardTag.color = _unselectedTagColor;
				mXuanShangPanel.SetData(_npcId, _menPaiId);
			}
		}
		if (mRewardPanel != null && index == 1)
		{
			mRewardPanel.gameObject.SetActive(changedToggle.isOn);
			if (changedToggle.isOn)
			{
				mXuanShangTag.color = _unselectedTagColor;
				mRewardTag.color = _selectedTagColor;
				mRewardPanel.SetData(_menPaiId);
			}
		}
	}

	public void SetData(long npcId, int menPaiId)
	{
		_npcId = npcId;
		_menPaiId = menPaiId;
		mXuanShangPanel.SetData(_npcId, _menPaiId);
		RefreshCurrency();
		if (_firstToggle != null)
		{
			_firstToggle.isOn = true;
		}
	}

	private void ClosePanel()
	{
		if (!SafeClose())
		{
			Close();
		}
	}

	public void RefreshCurrency()
	{
		if (mCurrencyIcon == null || mOwnedCurrency == null)
		{
			return;
		}
		MenPai infoById = MenPai.GetInfoById(_menPaiId);
		if (infoById == null)
		{
			mOwnedCurrency.SetLocalText("");
			return;
		}
		ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(infoById.menpaidaibiItemId);
		if (itemPrototype == null)
		{
			mOwnedCurrency.SetLocalText("");
			return;
		}
		mCurrencyIcon.sprite = Tools.GetIconSprite(IconType.IT_ITEM, itemPrototype.icon);
		mOwnedCurrency.SetLocalText(WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItemCount(itemPrototype.itemId).ToString());
	}

	private void OpenTips()
	{
		if (mTipsPanel != null)
		{
			mTipsPanel.gameObject.SetActive(value: true);
		}
	}

	private void CloseTips()
	{
		if (mTipsPanel != null)
		{
			mTipsPanel.gameObject.SetActive(value: false);
		}
	}
}
