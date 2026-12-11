using System.Collections.Generic;

namespace SweetPotato;

public class EntrustCombatData
{
	public long m_WaitEntrustKillNpcSwapointId;

	public long m_EntrustBeAttackSectNpcId;

	public long m_NeedQieCuoNpcId;

	public List<long> m_EntrustKillDiDuiNpc = new List<long>();

	public List<long> m_EntrustChangedDiDuiNpc = new List<long>();

	public int m_WaitEntrustKillNpcOriginSwapointId;

	public int m_WaitEntrustKillNpcSwapointIdCount;

	public bool m_QieCuoFinished;

	public bool m_QieCuoSuccess;

	public bool m_QingJiaoSuccess;

	public bool m_BiDouSuccess;

	public bool m_ZhiDianSuccess;
}
