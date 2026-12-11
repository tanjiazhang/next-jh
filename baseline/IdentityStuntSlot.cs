using System.Collections.Generic;
using System.Linq;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class IdentityStuntSlot : MonoBehaviour
{
	[SerializeField]
	private IdentityPanel identityPanel;

	[SerializeField]
	private Button button;

	[SerializeField]
	private GameObject selectEffect;

	[SerializeField]
	private GameObject up;

	[SerializeField]
	private GameObject down;

	[SerializeField]
	private Transform upPoint;

	[SerializeField]
	private Transform downPoint;

	[SerializeField]
	private Image iconImg;

	[SerializeField]
	private TextMeshProUGUI nameText;

	[SerializeField]
	private TextMeshProUGUI shenfennameText;

	private RectTransform rect;

	private StuntPrototype stunt;

	public RectTransform Rect
	{
		get
		{
			if (rect == null)
			{
				rect = (RectTransform)base.transform;
			}
			return rect;
		}
	}

	public StuntPrototype Stunt => stunt;

	public Vector3 UpPoint => upPoint.position;

	public Vector3 DownPoint => downPoint.position;

	public bool Active => base.gameObject.activeInHierarchy;

	private void Awake()
	{
		button.onClick.AddListener(OnClickEvent);
	}

	public void Refresh(StuntPrototype stunt)
	{
		this.stunt = stunt;
		bool flag = WorldManager.Instance.m_PlayerEntity.m_StuntManager.HaveStunt(stunt.id);
		iconImg.sprite = (flag ? Tools.GetIconSprite(IconType.IT_TEJI, stunt.icon) : Tools.GetIconSprite(IconType.IT_TEJI, stunt.inactiveIcon));
		nameText.SetLocalText(Stringlang.GetStr(stunt.name));
		up.SetActivate(active: false);
		down.SetActivate(active: false);
		if (AppGame.Instance.m_MobileTest && ColorUtility.TryParseHtmlString(flag ? "#FFB556" : "#8e8f8e", out var color))
		{
			nameText.color = color;
		}
		IdentityPrototype identityPrototype = (from e in IdentityPrototype.mTemplateList
			select e.Value into e
			where e.type == stunt.stunt_type && e.level == stunt.level
			select e).FirstOrDefault();
		if (identityPrototype != null)
		{
			shenfennameText.SetLocalText(IdentityPrototype.GetLevelName(identityPrototype.id));
		}
		else
		{
			shenfennameText.SetLocalText("");
		}
	}

	public void SetName(string name)
	{
		nameText.SetLocalText(name);
	}

	public void SetLine(bool isUpPosition)
	{
		up.SetActivate(!isUpPosition);
		down.SetActivate(isUpPosition);
	}

	public void SetEffect(bool active)
	{
		selectEffect.SetActivate(active);
	}

	public void SetPosition(Vector2 local)
	{
		base.transform.localPosition = local;
	}

	public void OnClickEvent()
	{
		AudioController.PlayBtn("system_shengfendian");
		identityPanel.ShowStunt(stunt);
		identityPanel.InactivateSlotEffect();
		SetEffect(active: true);
	}
}
