using System.Collections.Generic;

namespace SweetPotato;

public class MedicineParttypeItemData : UIItemData
{
	public string name;

	public int equipParttypeId;

	public List<int> subTypeIdList = new List<int>();

	public bool mbexpand;
}
