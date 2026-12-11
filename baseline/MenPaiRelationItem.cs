using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MenPaiRelationItem : MonoBehaviour
{
	[SerializeField]
	private MenPaiRelation menPaiRelation;

	[SerializeField]
	private Image img_value;

	[SerializeField]
	private TextMeshProUGUI txt_Haogan;

	[SerializeField]
	private TextMeshProUGUI txt_value;

	[SerializeField]
	private TextMeshProUGUI txt_name;

	[SerializeField]
	private Sprite[] sp_value;

	[SerializeField]
	private Button btn_Info;

	[SerializeField]
	private Color[] textColor;

	[SerializeField]
	private Sprite[] bgSprites;

	public MenPai m_MenPai;

	public MenPaiEntity m_MenPaiEntity;

	private void Awake()
	{
		PointerInOutClickComponnet orAddComponent = base.transform.GetOrAddComponent<PointerInOutClickComponnet>();
		if (!AppGame.Instance.m_MobileTest)
		{
			orAddComponent.On_MouseIn = OnShowTip;
			orAddComponent.On_MouseOut = OnHideTip;
		}
		orAddComponent.On_MouseClick = delegate
		{
			if (WorldManager.Instance.IsShouBingKeyboard)
			{
				btn_Info.onClick.Invoke();
			}
		};
		btn_Info.onClick.AddListener(delegate
		{
			CommonTipView.Instance.ShowMenPaiInformation(m_MenPai);
		});
	}

	private void OnHideTip(PointerEventData obj)
	{
		txt_Haogan.color = textColor[1];
		txt_value.color = textColor[1];
	}

	private void OnShowTip(PointerEventData obj)
	{
		txt_Haogan.color = textColor[0];
		txt_value.color = textColor[0];
	}

	public void Init(MenPai menPai)
	{
		if (menPai == null)
		{
			menPaiRelation.EnterPool(this);
			return;
		}
		m_MenPai = menPai;
		m_MenPaiEntity = menPaiRelation.m_MenPaiEntity;
		Refresh();
	}

	private void Refresh()
	{
		int npcMenPaiHaoGan = Singleton<MenPaiManager>.Instance.GetNpcMenPaiHaoGan(PlayerController.Instance.guid, m_MenPai.sectid);
		img_value.sprite = sp_value[(npcMenPaiHaoGan < 0) ? 1u : 0u];
		img_value.fillAmount = (float)Mathf.Abs(npcMenPaiHaoGan) / 100f;
		txt_value.SetLocalText(npcMenPaiHaoGan.ToString());
		txt_name.SetLocalText(m_MenPai.name);
		if (AppGame.Instance.m_MobileTest)
		{
			if (ColorUtility.TryParseHtmlString((npcMenPaiHaoGan < 0) ? "#575e63" : "#955c5c", out var color))
			{
				txt_value.color = color;
			}
			btn_Info.image.sprite = bgSprites[(npcMenPaiHaoGan < 0) ? 1u : 0u];
		}
	}
}
