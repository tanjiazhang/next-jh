using System.Collections.Generic;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StaffInfoSlot : UIItemSlot
{
	public Image icon;

	public TextMeshProUGUI nameText;

	public TextMeshProUGUI incomeTitle;

	public TextMeshProUGUI incomText;

	public Image title;

	public RectTransform workingRect;

	public QingLouView qingLouView;

	public List<Sprite> titleSprites;

	private StaffData staff;

	private List<string> colorStr = new List<string> { "ffc36b", "eb6868", "83d5e4" };

	private List<float> rate = new List<float> { 2f, 1.7f, 1.3f };

	private float baseRate = 0.2f;

	protected override void OnReset()
	{
		base.OnReset();
		staff = GetItemData<StaffData>();
		string iconName = staff.entity.GetHeadIcon().ToString();
		icon.sprite = Tools.GetIconSprite(IconType.IT_NPCPortrait, iconName);
		icon.SetNativeSize();
		bool flag = staff.HasWork();
		workingRect.SetActivate(flag);
		int num = staff.entity.m_AttriManager.GetAttriResult(AttriType.QinYi) + staff.entity.m_AttriManager.GetAttriResult(AttriType.QiYi) + staff.entity.m_AttriManager.GetAttriResult(AttriType.ShuFa) + staff.entity.m_AttriManager.GetAttriResult(AttriType.HuaDao);
		if (flag)
		{
			int job = staff.GetJob();
			nameText.SetLocalText("<color=#" + colorStr[job / 4] + ">" + LocalStringArray.qingloutitles[job] + "</color>" + staff.entity.GetNpcName());
			incomeTitle.SetLocalText(LocalString.jobincome);
			incomText.SetLocalText(LocalString.time2, (int)((float)num * baseRate * rate[job / 4]));
			title.sprite = titleSprites[job / 4];
		}
		else
		{
			nameText.SetLocalText(staff.entity.GetNpcName());
			incomeTitle.SetLocalText(LocalString.jobincome2);
			incomText.SetLocalText(LocalString.time3, (int)((float)num * baseRate));
		}
		PointerInOutClickComponnet orAddComponent = base.transform.GetOrAddComponent<PointerInOutClickComponnet>();
		orAddComponent.On_MouseClick = delegate
		{
			OnClickItem();
		};
		orAddComponent.On_MouseIn = delegate
		{
			if (!base.IsSelected)
			{
				ChangeSelectState(0.55f);
			}
		};
		orAddComponent.On_MouseOut = delegate
		{
			if (!base.IsSelected)
			{
				ChangeSelectState(0f);
			}
		};
	}

	protected override void OnSelected()
	{
		base.OnSelected();
		ChangeSelectState(1f);
		qingLouView.OnClickSelectStaffInfo(staff);
	}

	private void ChangeSelectState(float alpha)
	{
		mSelectSprite.SetActivate(alpha > 0f);
		Color color = mSelectSprite.color;
		color.a = alpha;
		mSelectSprite.color = color;
	}
}
