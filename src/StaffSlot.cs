using System.Collections.Generic;
using SweetPotato;
using TMPro;
using UnityEngine.UI;

public class StaffSlot : UIItemSlot
{
	public TextMeshProUGUI nameText;

	public Image icon;

	public QingLouView qingLouView;

	public TextMeshProUGUI incomeText;

	public TextMeshProUGUI title;

	public TextMeshProUGUI incomeTitle;

	private StaffData staff;

	private List<string> colorStr = new List<string> { "ffc36b", "eb6868", "83d5e4" };

	private List<string> titleColor = new List<string> { "f1c36b", "eb6868", "83d5e4" };

	private List<string> strs;

	private List<float> rate = new List<float> { 2f, 1.7f, 1.3f };

	private float baseRate = 0.2f;

	protected override void OnReset()
	{
		base.OnReset();
		strs = new List<string>
		{
			LocalString.toupai,
			LocalString.hongpai,
			LocalString.kuilian
		};
		staff = GetItemData<StaffData>();
		nameText.SetLocalText(staff.entity.GetNpcName());
		icon.sprite = Tools.GetIconSprite(IconType.IT_HEAD, staff.entity.GetHeadIcon().ToString());
		icon.SetNativeSize();
		int num = staff.entity.m_AttriManager.GetAttriResult(AttriType.QinYi) + staff.entity.m_AttriManager.GetAttriResult(AttriType.QiYi) + staff.entity.m_AttriManager.GetAttriResult(AttriType.ShuFa) + staff.entity.m_AttriManager.GetAttriResult(AttriType.HuaDao);
		if (staff.HasWork())
		{
			int job = staff.GetJob();
			nameText.SetLocalText("<color=#" + colorStr[job / 4] + ">" + LocalStringArray.qingloutitles[job] + "</color>" + staff.entity.GetNpcName());
			incomeText.SetLocalText(string.Format(LocalString.shike5, (int)((float)num * baseRate * rate[job / 4])));
			incomeTitle.SetLocalText(LocalString.jobincome);
		}
		else
		{
			nameText.SetLocalText(staff.entity.GetNpcName());
			incomeTitle.SetLocalText(LocalString.jobincome2);
			incomeText.SetLocalText(string.Format(LocalString.shike6, (int)((float)num * baseRate)));
		}
		PointerInOutClickComponnet orAddComponent = base.transform.GetOrAddComponent<PointerInOutClickComponnet>();
		orAddComponent.On_MouseClick = delegate
		{
			OnClickItem();
			qingLouView.OnClickSelectStaff(staff.entity.guid);
		};
		orAddComponent.On_MouseIn = delegate
		{
			OnClickItem();
		};
	}

	protected override void OnSelected()
	{
		base.OnSelected();
		bool flag = staff.HasWork();
		title.SetActivate(flag);
		if (flag)
		{
			int index = staff.GetTitle();
			title.SetLocalText(string.Format(LocalString.alljobinfo, titleColor[index], strs[index], rate[index]));
		}
	}
}
