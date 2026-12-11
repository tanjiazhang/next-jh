using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class AchievementYouli : MonoBehaviour
{
	public AchievementTrigger data;

	public TextMeshProUGUI youlivalue;

	private void Awake()
	{
		PointerInOutClickComponnet orAddComponent = this.GetOrAddComponent<PointerInOutClickComponnet>();
		orAddComponent.On_MouseIn = OnShowTip;
		orAddComponent.On_MouseOut = OnHideTip;
		orAddComponent.On_MouseClick = OnClickTip;
	}

	private void OnClickTip(PointerEventData obj)
	{
		AchievementView.Instance.m_tip.OnClick(data);
	}

	private void OnShowTip(PointerEventData obj)
	{
		base.transform.DOScale(1.2f, 0.3f);
	}

	private void OnHideTip(PointerEventData obj)
	{
		base.transform.DOScale(1f, 0.3f);
	}

	public void OnInit(AchievementTrigger trigger)
	{
		data = trigger;
		youlivalue.SetLocalText(data.value1.ToString());
	}
}
