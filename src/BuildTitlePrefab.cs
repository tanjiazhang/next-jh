using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BuildTitlePrefab : MonoBehaviour
{
	public TextMeshProUGUI txt_Title;

	public Button btn_Click;

	public BuildEntity _Build;

	private void Awake()
	{
		btn_Click.onClick.AddListener(OnClick);
	}

	public void Init(BuildEntity buildEntity)
	{
		_Build = buildEntity;
		Refresh();
	}

	public void Refresh()
	{
		txt_Title.SetLocalText(Stringlang.GetStr(_Build.GetBuildPrototype().name));
	}

	public void OnClick()
	{
		MenPaiView.Instance.ShowBuildInfoPanel(_Build);
	}

	public void SetPosition()
	{
		if (_Build != null && !(_Build.m_UnitController == null))
		{
			UnitController unitController = _Build.m_UnitController;
			Vector3 posOffsetTop = unitController.m_PosOffsetTop;
			Vector3 position = unitController.transform.position + posOffsetTop;
			Vector3 vector = Camera.main.WorldToScreenPoint(position);
			if (vector.z > 0f)
			{
				AppGame.ScreenPointToLocalPointInRectangle(MenPaiView.Instance.transform as RectTransform, vector, out var localPoint);
				base.transform.localPosition = localPoint;
			}
		}
	}
}
