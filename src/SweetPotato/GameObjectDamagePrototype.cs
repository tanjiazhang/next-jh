using System.Collections.Generic;

namespace SweetPotato;

public class GameObjectDamagePrototype
{
	public int id;

	public string objname;

	public int damage;

	public int damagetype;

	public static Dictionary<int, GameObjectDamagePrototype> mTemplateList = new Dictionary<int, GameObjectDamagePrototype>();

	public static Dictionary<string, GameObjectDamagePrototype> mTemplateListByName = new Dictionary<string, GameObjectDamagePrototype>();

	public static string GetTableName()
	{
		return "gameobjectdamage";
	}

	public static void CreateFromCsvRow(string[] array)
	{
		if (array != null)
		{
			GameObjectDamagePrototype gameObjectDamagePrototype = new GameObjectDamagePrototype();
			int num = 0;
			int.TryParse(array[num++], out gameObjectDamagePrototype.id);
			gameObjectDamagePrototype.objname = array[num++];
			int.TryParse(array[num++], out gameObjectDamagePrototype.damage);
			int.TryParse(array[num++], out gameObjectDamagePrototype.damagetype);
			mTemplateList[gameObjectDamagePrototype.id] = gameObjectDamagePrototype;
			mTemplateListByName[gameObjectDamagePrototype.objname] = gameObjectDamagePrototype;
		}
	}
}
