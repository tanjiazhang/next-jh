using SweetPotato;
using TMPro;
using UnityEngine;

public class WordItemSlot : UIItemSlot
{
	public ItemDetailView m_itemDetailView;

	public TextMeshProUGUI txt_Name;

	public TextMeshProUGUI txt_Des;

	private TextMeshProUGUI txt_OneText;

	private TextMeshProUGUI txt_name;

	private WordEntryItem data;

	protected override void Awake()
	{
		base.Awake();
		if (txt_Name == null && txt_Des == null)
		{
			txt_OneText = base.transform.GetChildComponentRecursively<TextMeshProUGUI>("WordText");
			txt_name = base.transform.GetChildComponentRecursively<TextMeshProUGUI>("name");
		}
	}

	protected override void OnReset()
	{
		base.OnReset();
		data = GetItemData<WordEntryItem>();
		if (txt_OneText == null)
		{
			txt_OneText = base.transform.GetChildComponentRecursively<TextMeshProUGUI>("WordText");
		}
		if (txt_name == null)
		{
			txt_name = base.transform.GetChildComponentRecursively<TextMeshProUGUI>("name");
		}
		if (data == null)
		{
			return;
		}
		bool flag = false;
		if (m_itemDetailView != null)
		{
			flag = m_itemDetailView.mbFromDaTing;
		}
		if (txt_OneText != null)
		{
			if (data.id == -1)
			{
				txt_name.SetLocalText("?");
				txt_OneText.SetLocalText("?(?)");
				txt_OneText.alignment = TextAlignmentOptions.Right;
				return;
			}
		}
		else if (data.id == -1)
		{
			txt_Name.SetLocalText("?");
			txt_Des.SetLocalText("?(?)");
			txt_Des.alignment = TextAlignmentOptions.Right;
			return;
		}
		_ = data.id;
		int quality = data.Quality_NOS();
		string str = data.Description_NOS();
		if (txt_OneText != null)
		{
			if (flag)
			{
				txt_name.SetLocalText("?");
				txt_OneText.SetLocalText("?(?)");
				txt_OneText.alignment = TextAlignmentOptions.Right;
				return;
			}
			string text = string.Format(Tools.GetQualityColorStr(quality), data.Name_NOS());
			txt_OneText.SetLocalText("<nobr>" + data.Description_NOSNew(data.needhidevalue_NOS) + "</nobr>");
			txt_name.SetLocalText(text);
			txt_name.color = txt_OneText.color;
			if (txt_OneText.preferredWidth >= txt_OneText.GetComponent<RectTransform>().rect.width)
			{
				txt_OneText.alignment = TextAlignmentOptions.Left;
			}
			else
			{
				txt_OneText.alignment = TextAlignmentOptions.Right;
			}
		}
		else
		{
			txt_Name.SetLocalText(data.Name_NOS());
			txt_Des.SetLocalText(Tools.GetQualityDes(quality, str));
		}
	}
}
