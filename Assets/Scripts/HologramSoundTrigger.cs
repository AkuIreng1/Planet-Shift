using UnityEngine;

public class HologramSoundTrigger : MonoBehaviour
{
    void OnEnable()
    {
        GravityShiftAudio.Instance?.PlayHologramOpen();
    }
}
