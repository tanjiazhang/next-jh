using UnityEngine;
using UnityEngine.UI;

public class XinfaDetailView : MonoBehaviour
{
	public Image pianxiangIcon;

	public Text textName;

	public Text valueLiliang;

	public Text valueShenfa;

	public Text valueGengu;

	public Text valueNeili;

	public Text valueZhijue;

	public Text valueJingjue;

	public Text[] valueEffect;

	public Text[] valueCombineEffect;

	public void OnOpenXinfaDetail(int guid, int xinfaId)
	{
	}

	public void OnOpenEyeDetail(long guid)
	{
	}

	public void OnClose()
	{
		base.gameObject.SetActive(value: false);
	}
}
