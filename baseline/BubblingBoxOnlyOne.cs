using System.Collections;
using SweetPotato;
using UnityEngine;

public class BubblingBoxOnlyOne : Form
{
	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_BUBBLINGBOXONLYONE;
	}

	public void ShowBox(string tips, Color color, bool isShowTips1 = true)
	{
	}

	public IEnumerator WaitExc(bool isShowTips1)
	{
		yield return new WaitForSeconds(1.8f);
	}

	public void SetTips(string tips)
	{
	}
}
