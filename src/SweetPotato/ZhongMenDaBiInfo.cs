using System.Collections.Generic;

namespace SweetPotato;

public class ZhongMenDaBiInfo
{
	public int menPaiZhongMenDaBiPrototypeId;

	public int menpaiId;

	public int year;

	public int month;

	public int day;

	public bool success;

	public bool finished;

	public List<long> targetNpcIds = new List<long>();

	public List<long> guanZhongNpcIds = new List<long>();

	public int currentRound;

	public bool is34bi;

	public Dictionary<long, long> duiZhanZu = new Dictionary<long, long>();
}
