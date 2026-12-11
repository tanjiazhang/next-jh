using System.Collections.Generic;
using UnityEngine.VFX;

namespace ProceduralWorlds.HDRPTOD;

public interface IHDRPWeatherVFX
{
	void StartWeatherFX(HDRPTimeOfDayWeatherProfile profile);

	void StopWeatherFX(float duration);

	void SetDuration(float value);

	void DestroyVFX();

	void SetVFXPlayState(bool state);

	void DestroyInstantly();

	float GetCurrentDuration();

	List<VisualEffect> CanBeControlledByUnderwater();
}
