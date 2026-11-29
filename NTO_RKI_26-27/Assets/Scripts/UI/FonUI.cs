using UnityEngine;

public class FonUI : MonoBehaviour
{
    private void OnEnable()
    {
        var bus = GameBootstrap.Instance?.Bus;
        if (bus == null) { Debug.LogError("GameBootstrap = 0"); return; }
        bus.Subscribe<WaveEndedEvent>(Hide);
        bus.Unsubscribe<WaveStartedEvent>(Show);
    }
    private void OnDisable()
    {
        var bus = GameBootstrap.Instance?.Bus;
        if (bus == null) { Debug.LogError("GameBootstrap = 0"); return; }
        bus.Unsubscribe<WaveEndedEvent>(Hide);
        bus.Unsubscribe<WaveStartedEvent>(Show);
    }
    private void Show(WaveStartedEvent waveStartedEvent)
    {
        gameObject.SetActive(true);
    }
    private void Hide(WaveEndedEvent waveEndedEvent)
    {
        gameObject.SetActive(false);
    }
}
