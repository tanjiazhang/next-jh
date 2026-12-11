namespace SweetPotato;

public struct DataStructLoadFunc
{
	public CsvCreateFunc loadCsv;

	public PreLoadCsv preLoad;

	public PostLoadCsv postLoad;

	public DataStructLoadFunc(CsvCreateFunc ldCsv, PreLoadCsv pld = null, PostLoadCsv pold = null)
	{
		loadCsv = ldCsv;
		preLoad = pld;
		postLoad = pold;
	}
}
