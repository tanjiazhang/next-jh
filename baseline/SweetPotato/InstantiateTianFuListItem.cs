using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato;

public class InstantiateTianFuListItem : MonoBehaviour
{
	private Image bg;

	private new TextMeshProUGUI name;

	private PointerInOutClickComponnet m_PointerInOutClickComponnet;

	private Sequence _sequence;

	private RectTransform _rectTransform;

	private Image select;

	private Image selectbg;

	public Talentprotype data;

	private void Awake()
	{
		GetCompnent();
	}

	private void GetCompnent()
	{
		if (!(bg == null))
		{
			return;
		}
		_rectTransform = base.transform.GetComponent<RectTransform>();
		bg = base.transform.FindChildCustom<Image>("bg");
		name = base.transform.FindChildCustom<TextMeshProUGUI>("name");
		select = base.transform.FindChildCustom<Image>("select");
		selectbg = base.transform.FindChildCustom<Image>("selectbg");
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
			InstantiateViewNew.Instance.ShowTianFuDetail(data);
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
			InstantiateViewNew.Instance.ShowTianFuDetail(null);
			if (data != null)
			{
				select.SetActivate(active: false);
			}
			Refresh();
		};
		m_PointerInOutClickComponnet.On_MouseClick = delegate
		{
			InstantiateViewNew.Instance.OnTianFuItemClick(this);
			Refresh();
		};
	}

	public void Show()
	{
		GetCompnent();
		bg.color = new Color(1f, 1f, 1f, 1f);
		name.SetActivate(active: true);
		select.SetActivate(active: false);
		selectbg.SetActivate(active: false);
	}

	public void Hide()
	{
		GetCompnent();
		bg.color = new Color(1f, 1f, 1f, 0f);
		name.SetActivate(active: false);
		select.SetActivate(active: false);
		selectbg.SetActivate(active: false);
	}

	public void SetData(Talentprotype talentprotype)
	{
		GetCompnent();
		data = talentprotype;
		Refresh();
	}

	public void Refresh()
	{
		if (data == null)
		{
			return;
		}
		name.SetLocalText(Stringlang.GetStr(data.name));
		if (data.quality < InstantiateViewNew.Instance.m_TalentQualitySp.Count)
		{
			bg.sprite = InstantiateViewNew.Instance.m_TalentQualitySp[data.quality];
		}
		else
		{
			bg.sprite = InstantiateViewNew.Instance.m_TalentNoneSp;
		}
		select.SetActivate(active: false);
		selectbg.SetActivate(active: false);
		foreach (RectTransform item in InstantiateViewNew.Instance.m_TianFuSlot)
		{
			InstantiateTianFuSlot component = item.GetComponent<InstantiateTianFuSlot>();
			if (component.data != null && component.data == data)
			{
				select.SetActivate(active: true);
				selectbg.SetActivate(active: true);
			}
		}
	}
}
