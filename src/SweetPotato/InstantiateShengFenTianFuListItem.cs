using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato;

public class InstantiateShengFenTianFuListItem : MonoBehaviour
{
	private Image bg;

	private Image icon;

	private new TextMeshProUGUI name;

	private PointerInOutClickComponnet m_PointerInOutClickComponnet;

	private Sequence _sequence;

	private RectTransform _rectTransform;

	private Image select;

	public Talentprotype data;

	public InstantiateShengFenPanel panel;

	private void Awake()
	{
		GetCompnent();
	}

	private void GetCompnent()
	{
		if (!(icon == null))
		{
			return;
		}
		_rectTransform = base.transform.GetComponent<RectTransform>();
		bg = base.transform.GetComponent<Image>();
		icon = base.transform.FindChildCustom<Image>("icon");
		name = base.transform.FindChildCustom<TextMeshProUGUI>("name");
		select = base.transform.FindChildCustom<Image>("select");
		m_PointerInOutClickComponnet = base.transform.GetOrAddComponent<PointerInOutClickComponnet>();
		m_PointerInOutClickComponnet.On_MouseIn = delegate
		{
			if (_sequence != null)
			{
				_sequence.Kill();
				_sequence = null;
			}
			AudioController.PlayBtn("system_zhuxuanxiang", mbOverlap: true);
			_sequence = DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Append(_rectTransform.DOScale(Vector3.one * 1.1f, 0.25f))
				.AppendCallback(delegate
				{
					_sequence = null;
				});
			if (data != null)
			{
				select.SetActivate(active: true);
			}
			Refresh();
		};
		m_PointerInOutClickComponnet.On_MouseOut = delegate
		{
			if (_sequence != null)
			{
				_sequence.Kill();
				_sequence = null;
			}
			_sequence = DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Append(_rectTransform.DOScale(Vector3.one, 0.25f))
				.AppendCallback(delegate
				{
					_sequence = null;
				});
			if (data != null)
			{
				select.SetActivate(active: false);
			}
			Refresh();
		};
		m_PointerInOutClickComponnet.On_MouseClick = delegate
		{
			panel.OnTianFuSelect(data);
			Refresh();
		};
	}

	public void Show()
	{
		GetCompnent();
		icon.color = new Color(1f, 1f, 1f, 1f);
		name.SetActivate(active: true);
		select.SetActivate(active: false);
	}

	public void Hide()
	{
		GetCompnent();
		icon.color = new Color(1f, 1f, 1f, 0f);
		name.SetActivate(active: false);
		select.SetActivate(active: false);
	}

	public void SetData(Talentprotype talentprotype)
	{
		GetCompnent();
		data = talentprotype;
		Refresh();
	}

	public void Refresh()
	{
		if (data != null)
		{
			name.SetLocalText(Stringlang.GetStr(data.name));
			if (data.quality < InstantiateViewNew.Instance.m_TalentQualitySp.Count)
			{
				icon.sprite = InstantiateViewNew.Instance.m_TalentQualitySp[data.quality];
			}
			else
			{
				icon.sprite = InstantiateViewNew.Instance.m_TalentNoneSp;
			}
			select.SetActivate(active: false);
			if (panel.m_SelectedTalentprotype == data)
			{
				select.SetActivate(active: true);
				bg.sprite = InstantiateViewNew.Instance.m_HouTianTianFuSlotSp[1];
			}
			else
			{
				select.SetActivate(active: false);
				bg.sprite = InstantiateViewNew.Instance.m_HouTianTianFuSlotSp[0];
			}
		}
	}
}
