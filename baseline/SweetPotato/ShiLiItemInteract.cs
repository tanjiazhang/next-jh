namespace SweetPotato;

public class ShiLiItemInteract : UIItemData
{
	public enum ShiLiInteract
	{
		SLI_JinRu,
		SLI_FenPei,
		SLI_ChuZheng,
		SLI_QinZheng,
		SLI_YiDong,
		SLI_GongJi,
		SLI_ZhuShou
	}

	public ShiLiInteract type;

	public int menPaiId = -1;

	public bool isMultipleArmy;
}
