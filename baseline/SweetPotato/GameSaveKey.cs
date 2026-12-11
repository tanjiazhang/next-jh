using System;

namespace SweetPotato;

public class GameSaveKey : Attribute
{
	public string keyName;

	public GameSaveKey(string name)
	{
		keyName = name;
	}
}
