using System;

namespace SweetPotato;

[Serializable]
public class ZrData : UIItemData
{
	public int zr_id { get; set; }

	public string zhenrong_json { get; set; }

	public int jifen { get; set; }

	public int win { get; set; }

	public int lose { get; set; }

	public string name_json { get; set; }

	public int like { get; set; }

	public int dislike { get; set; }

	public int dianzan_acc { get; set; }

	public int cai_acc { get; set; }

	public int is_dianzan { get; set; }

	public int is_cai { get; set; }
}
