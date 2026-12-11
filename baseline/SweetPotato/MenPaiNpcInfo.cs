namespace SweetPotato;

public struct MenPaiNpcInfo
{
	public int menpaiId;

	public MenPaiMenType shenfenId;

	public int shiliId;

	public int workType;

	public MenPaiNpcInfo(int _menpaiId, int _shenfenId, int _shiliId, int _workType)
	{
		menpaiId = _menpaiId;
		shenfenId = (MenPaiMenType)_shenfenId;
		shiliId = _shiliId;
		workType = _workType;
	}
}
