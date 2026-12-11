using System.Collections.Generic;
using SweetPotato;
using UnityEngine;

public class DLCMobileItemAdapter : UIItemGridOSA<DLCMobileModel, DLCMobileHolder>
{
	public DLCMobileView view;

	public Sprite defaultSprite;

	public List<Sprite> sprites;
}
