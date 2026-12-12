using UnityEngine;

public sealed class GameFeedback : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip pelletSound;
    [SerializeField] private AudioClip caughtSound;
    [SerializeField] private AudioClip alarmSound;
    [SerializeField] private ParticleSystem pelletEffect;
    [SerializeField] private ParticleSystem caughtEffect;
    [SerializeField] private ParticleSystem alarmEffect;

    private Transform player;

    public bool Initialize(Transform playerTransform)
    {
        if (audioSource == null || playerTransform == null)
        {
            Debug.LogError("Assign an AudioSource and the player to GameFeedback.", this);
            return false;
        }

        player = playerTransform;
        GameEvents.PelletCollected += OnPellet;
        GameEvents.PlayerCaught += OnCaught;
        GameEvents.AlarmRaised += OnAlarm;
        return true;
    }

    private void OnDestroy()
    {
        GameEvents.PelletCollected -= OnPellet;
        GameEvents.PlayerCaught -= OnCaught;
        GameEvents.AlarmRaised -= OnAlarm;
    }

    private void OnPellet()
    {
        Play(pelletSound, pelletEffect);
    }

    private void OnCaught()
    {
        Play(caughtSound, caughtEffect);
    }

    private void OnAlarm()
    {
        Play(alarmSound, alarmEffect);
    }

    private void Play(AudioClip clip, ParticleSystem effectPrefab)
    {
        if (clip != null)
            audioSource.PlayOneShot(clip);
        if (effectPrefab == null || player == null)
            return;

        ParticleSystem effect = Instantiate(effectPrefab, player.position, Quaternion.identity);
        Destroy(effect.gameObject, 2f);
    }
}
