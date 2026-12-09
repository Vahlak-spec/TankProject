using UnityEngine;

public class TankEngineAudio : MonoBehaviour
{
    [SerializeField] private AudioSource engineSource;
    [SerializeField] private Rigidbody tankRigidbody;
    [Space]
    [SerializeField] private float maxTrackedSpeed = 6f;
    [Space]
    [SerializeField] private float idleVolume = 0.15f;
    [SerializeField] private float movingVolume = 0.6f;
    [Space]
    [SerializeField] private float idlePitch = 0.8f;
    [SerializeField] private float movingPitch = 1.25f;
    [Space]
    [SerializeField] private float changeSpeed = 4f;

    private float targetVolume;
    private float targetPitch;
    private float speed;

    private void Update()
    {
        if (engineSource == null)
            return;

        speed = tankRigidbody.linearVelocity.magnitude;

        float speed01 = Mathf.InverseLerp(
            0f,
            maxTrackedSpeed,
            tankRigidbody.linearVelocity.magnitude
        );


        targetVolume = Mathf.Lerp(
            idleVolume,
            movingVolume,
            speed01
        );


        targetPitch = Mathf.Lerp(
            idlePitch,
            movingPitch,
            speed01
        );


        //engineSource.volume = Mathf.MoveTowards(
        //    engineSource.volume,
        //    targetVolume,
        //    changeSpeed * Time.deltaTime
        //);


        //engineSource.pitch = Mathf.MoveTowards(
        //    engineSource.pitch,
        //    targetPitch,
        //    changeSpeed * Time.deltaTime
        //);

        engineSource.volume = targetVolume;
        engineSource.pitch = targetPitch;
    }
}
