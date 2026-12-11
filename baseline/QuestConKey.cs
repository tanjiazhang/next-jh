using System;
using System.Runtime.CompilerServices;

public struct QuestConKey : IEquatable<QuestConKey>
{
	public conditiontype condtyp;

	public long condValue;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public bool Equals(QuestConKey other)
	{
		if (condValue == other.condValue)
		{
			return condtyp == other.condtyp;
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public override bool Equals(object other)
	{
		if (!(other is QuestConKey))
		{
			return false;
		}
		return Equals((QuestConKey)other);
	}
}
