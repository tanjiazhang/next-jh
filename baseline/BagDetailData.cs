using SweetPotato;

public class BagDetailData : UIItemData
{
	public string DesName { get; set; }

	public string EffectDes { get; set; }

	public string Descrip { get; set; }

	public bool SpecialEffect { get; set; }

	public BagDetailData()
	{
	}

	public BagDetailData(string description)
	{
		SpecialEffect = false;
		Descrip = description;
	}

	public BagDetailData(string desName, string effectDes)
	{
		SpecialEffect = true;
		DesName = desName;
		EffectDes = effectDes;
	}
}
