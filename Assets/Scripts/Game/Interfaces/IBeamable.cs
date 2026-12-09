using UnityEngine;

public interface IBeamable
{
    public void StartBeam(Transform point);
    public void StopBeam();
    // public void Collect();
}