using System.Collections.Generic;
using System.Linq;
using SweetPotato;

public class LivingAssemblyskillGrouthDefine
{
	public int id;

	public int skillAttriType;

	public int skillUseNum;

	public int skillPoint;

	public string addSkillGrouth;

	public static Dictionary<int, LivingAssemblyskillGrouthDefine> mTemplateList = new Dictionary<int, LivingAssemblyskillGrouthDefine>();

	public static void CreateFromCsvRow(string[] array)
	{
		if (array != null)
		{
			LivingAssemblyskillGrouthDefine livingAssemblyskillGrouthDefine = new LivingAssemblyskillGrouthDefine();
			int num = 0;
			int.TryParse(array[num++], out livingAssemblyskillGrouthDefine.id);
			int.TryParse(array[num++], out livingAssemblyskillGrouthDefine.skillAttriType);
			int.TryParse(array[num++], out livingAssemblyskillGrouthDefine.skillUseNum);
			int.TryParse(array[num++], out livingAssemblyskillGrouthDefine.skillPoint);
			livingAssemblyskillGrouthDefine.addSkillGrouth = array[num++];
			mTemplateList[livingAssemblyskillGrouthDefine.id] = livingAssemblyskillGrouthDefine;
		}
	}

	public static string GetTableName()
	{
		return "living_assemblyskill_grouth";
	}

	public static LivingAssemblyskillGrouthDefine GetByAttriType(AttriType attriType)
	{
		return (from e in mTemplateList
			where e.Value.skillAttriType == (int)attriType
			select e.Value).FirstOrDefault();
	}
}
