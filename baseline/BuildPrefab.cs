using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BuildPrefab : MonoBehaviour
{
	public Button btn;

	public Image select;

	public BuildPrototype data;

	public Image icon;

	public Image redMask;

	public TextMeshProUGUI txt_Name;

	public TextMeshProUGUI txt_Count;

	public Item item;

	public bool isOupPut;

	public RectTransform oupputRoot;

	public TextMeshProUGUI txt_OupPut;

	public bool canUse => Singleton<BuildManager>.Instance.CheckMaterials(data);

	private void Awake()
	{
		btn.onClick.AddListener(OnClick);
		oupputRoot.SetActivate(isOupPut);
	}

	public void Refresh()
	{
		redMask.SetActivate(!canUse);
		icon.sprite = Tools.GetIconSprite(IconType.IT_BuildIcon, data.headicon);
		string text = ((data.maxcreatecount == -1) ? "∞" : data.maxcreatecount.ToString());
		string text2 = "0";
		if (WorldManager.Instance.m_PlayerEntity.GetBuildDir().TryGetValue(data.id, out var value))
		{
			text2 = value.Count.ToString();
		}
		txt_Count.SetLocalText(text2 + "/" + text);
		txt_Name.SetLocalText(Stringlang.GetStr(data.name));
		if (isOupPut)
		{
			MenPaiAttriType misvalue = (MenPaiAttriType)data.misvalue1;
			txt_OupPut.SetLocalText(LocalStringArray.menpaiAttriTypes[(int)misvalue]);
		}
	}

	public void OnInit(BuildPrototype _data)
	{
		data = _data;
		item = new Item();
		ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(data.itemid);
		item.Create(itemPrototype);
		Refresh();
	}

	public void OnClick()
	{
		BuildView.Instance.OnClickBuildPrefab(this);
		Singleton<BuildManager>.Instance.ChangeDelModeState(isDelMode: false);
	}
}
