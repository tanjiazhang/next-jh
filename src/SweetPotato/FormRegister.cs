using System.Collections.Generic;

namespace SweetPotato;

public class FormRegister
{
	public static Dictionary<FormType, string> mapFormNameType = new Dictionary<FormType, string>();

	public static Dictionary<string, FormType> mapFormNameStr = new Dictionary<string, FormType>();

	public static void Register()
	{
		if (mapFormNameType.Count <= 0)
		{
			RegisterForm(FormType.FORM_TYPE_LOGIN, "LoginView");
			RegisterForm(FormType.FORM_TYPE_MAINCOMBATTLE, "MainCombattleView");
			RegisterForm(FormType.FORM_TYPE_MAINVIEW, "MainView");
			RegisterForm(FormType.FORM_TYPE_LEARN_NEW, "LearnViewNew");
			RegisterForm(FormType.FORM_TYPE_INITIALCHARACTER, "InitialCharacterView");
			RegisterForm(FormType.FORM_TYPE_ANSWER_NEW, "AnswerViewNew");
			RegisterForm(FormType.FORM_TYPE_UP_EQUIP, "UpEquipView");
			RegisterForm(FormType.FORM_TYPE_UP_WINE, "UpWineView");
			RegisterForm(FormType.FORM_TYPE_UP_MEDICINE, "UpMedicineView");
			RegisterForm(FormType.FORM_TYPE_NPC_CHARACTER, "NpcCharacterView");
			RegisterForm(FormType.FORM_TYPE_JiangHuView, "JiangHuView");
			RegisterForm(FormType.FORM_TYPE_UNIT_LIST, "UnitListView");
			RegisterForm(FormType.FORM_TYPE_XUANSHANG_QUEST, "XuanShangQuestView");
			RegisterForm(FormType.FORM_TYPE_BLACK_SCREEN, "BlackScreenView");
			RegisterForm(FormType.FORM_TYPE_UPLOADFILE, "UploadFile");
			RegisterForm(FormType.FORM_TYPE_BUFFSEARCH, "BuffSearchView");
			RegisterForm(FormType.FORM_TYPE_PHARMACY, "PharmacyView");
			RegisterForm(FormType.FORM_TYPE_ANNOUNCE, "GameAnnouncementView");
		}
	}

	public static void RegisterForm(FormType formType, string formName)
	{
		mapFormNameType.Add(formType, formName);
		mapFormNameStr.Add(formName, formType);
	}
}
