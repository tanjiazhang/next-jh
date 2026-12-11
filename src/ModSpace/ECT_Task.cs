namespace ModSpace;

public class ECT_Task
{
	[MyCustom(LocalStringType.modreflect_ectt_id_name, LocalStringType.None, InputGroupType.QuestionGroup, "", false)]
	public long questID;

	[MyCustom(LocalStringType.modreflect_ectt_finish_name, LocalStringType.None, InputGroupType.None, "", false)]
	public bool finish;
}
