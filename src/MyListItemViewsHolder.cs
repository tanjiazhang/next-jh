using Com.TheFallenGames.OSA.Core;
using TMPro;
using UnityEngine.UI;
using frame8.Logic.Misc.Other.Extensions;

public class MyListItemViewsHolder : BaseItemViewsHolder
{
	public Image m_ItemBg;

	public Image m_ItemIcon;

	public TextMeshProUGUI m_ItemName;

	public TextMeshProUGUI m_ItemCount;

	public PointerInOutClickComponnet m_PointerInOutClickComponnet;

	public override void CollectViews()
	{
		base.CollectViews();
		root.GetComponentAtPath<Image>("ItemBg", out m_ItemBg);
		root.GetComponentAtPath<Image>("ItemIcon", out m_ItemIcon);
		root.GetComponentAtPath<TextMeshProUGUI>("ItemName", out m_ItemName);
		root.GetComponentAtPath<TextMeshProUGUI>("ItemCount", out m_ItemCount);
	}
}
