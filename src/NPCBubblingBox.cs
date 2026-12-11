using SweetPotato;

public class NPCBubblingBox : Form
{
	public static NPCBubblingBox mInstance;

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_NPCBUBBLINGBOX;
	}

	protected override void Awake()
	{
		base.Awake();
		mInstance = this;
	}

	protected override void Update()
	{
	}
}
