using System.Collections;
using UnityEngine;
using Vehicles;

public class VehicleSound : MonoBehaviour
{
    [SerializeField] private VehicleController vehicle;
    [SerializeField] private VehicleSeats seats;

    [Header("Audio sources")]
    [SerializeField] private AudioSource startSource;
    [SerializeField] private AudioSource idleSource;
    [SerializeField] private AudioSource driveSource;
    [SerializeField] private AudioSource doorSource;

    [Header("Clips")]
    [SerializeField] private AudioClip engineStartClip;
    [SerializeField] private AudioClip engineIdleClip;
    [SerializeField] private AudioClip engineDriveClip;
    [SerializeField] private AudioClip doorOpenClip;
    [SerializeField] private AudioClip doorCloseClip;

    [Header("Levels")]
    [SerializeField, Range(0f, 1f)] private float engineVolume = 0.7f;
    [SerializeField, Range(0f, 1f)] private float doorVolume = 0.7f;

    [Header("Engine blend")]
    [SerializeField, Min(0.1f)] private float fullDriveSoundSpeed = 8f;
    [SerializeField, Min(0.1f)] private float blendSpeed = 3f;

    private bool engineActive;
    private bool loopsStarted;
    private float startTimeRemaining;
    private float driveBlend;
    private Coroutine doorRoutine;

    // Prepares the two continuous engine sources.
    private void Awake()
    {
        if (idleSource != null)
        {
            idleSource.clip = engineIdleClip;
            idleSource.loop = true;
            idleSource.volume = 0f;
        }

        if (driveSource != null)
        {
            driveSource.clip = engineDriveClip;
            driveSource.loop = true;
            driveSource.volume = 0f;
        }
    }

    // Subscribes to successful vehicle entry and exit.
    private void OnEnable()
    {
        if (seats != null)
        {
            seats.OccupantEntered += PlayDoorSequence;
            seats.OccupantExited += PlayDoorSequence;
        }
    }

    // Updates the engine state and blends sounds using vehicle speed.
    private void Update()
    {
        if (Time.timeScale == 0f)
        {
            return;
        }

        bool hasDriver =
            vehicle != null &&
            vehicle.isActiveAndEnabled &&
            seats != null &&
            seats.isActiveAndEnabled &&
            seats.HasOccupant &&
            seats.CurrentSeat != null &&
            seats.CurrentSeat.IsDriver;

        if (!hasDriver)
        {
            if (engineActive)
            {
                StopEngine();
            }

            return;
        }

        if (!engineActive)
        {
            StartEngine();
        }

        if (!loopsStarted)
        {
            startTimeRemaining -= Time.deltaTime;

            if (startTimeRemaining > 0f)
            {
                return;
            }

            StartLoops();
        }

        float targetBlend = Mathf.Clamp01(
            Mathf.Abs(vehicle.ForwardSpeed) /
            Mathf.Max(0.1f, fullDriveSoundSpeed));

        driveBlend = Mathf.MoveTowards(
            driveBlend,
            targetBlend,
            blendSpeed * Time.deltaTime);

        if (idleSource != null)
        {
            idleSource.volume = engineVolume * (1f - driveBlend);
        }

        if (driveSource != null)
        {
            driveSource.volume = engineVolume * driveBlend;
        }
    }

    // Plays ignition once before starting the continuous engine sounds.
    private void StartEngine()
    {
        engineActive = true;
        loopsStarted = false;
        driveBlend = 0f;
        startTimeRemaining = 0f;

        if (startSource != null && engineStartClip != null)
        {
            startSource.PlayOneShot(engineStartClip, engineVolume);
            startTimeRemaining = engineStartClip.length;
        }
    }

    // Starts both loops silently so their volumes can be blended.
    private void StartLoops()
    {
        loopsStarted = true;

        if (idleSource != null && idleSource.clip != null)
        {
            idleSource.Play();
        }

        if (driveSource != null && driveSource.clip != null)
        {
            driveSource.Play();
        }
    }

    // Stops ignition and both engine loops.
    private void StopEngine()
    {
        engineActive = false;
        loopsStarted = false;
        startTimeRemaining = 0f;
        driveBlend = 0f;

        if (startSource != null)
        {
            startSource.Stop();
        }

        if (idleSource != null)
        {
            idleSource.Stop();
            idleSource.volume = 0f;
        }

        if (driveSource != null)
        {
            driveSource.Stop();
            driveSource.volume = 0f;
        }
    }

    // Starts one opening and closing sequence for a completed interaction.
    private void PlayDoorSequence()
    {
        if (doorSource == null)
        {
            return;
        }

        if (doorRoutine != null)
        {
            StopCoroutine(doorRoutine);
        }

        doorSource.Stop();
        doorRoutine = StartCoroutine(PlayDoorClips());
    }

    // Plays the closing sound after the opening clip finishes.
    private IEnumerator PlayDoorClips()
    {
        if (doorOpenClip != null)
        {
            doorSource.PlayOneShot(doorOpenClip, doorVolume);
            yield return new WaitForSeconds(doorOpenClip.length);
        }

        if (doorCloseClip != null)
        {
            doorSource.PlayOneShot(doorCloseClip, doorVolume);
        }

        doorRoutine = null;
    }

    // Removes listeners and stops vehicle audio.
    private void OnDisable()
    {
        if (seats != null)
        {
            seats.OccupantEntered -= PlayDoorSequence;
            seats.OccupantExited -= PlayDoorSequence;
        }

        if (doorRoutine != null)
        {
            StopCoroutine(doorRoutine);
            doorRoutine = null;
        }

        if (doorSource != null)
        {
            doorSource.Stop();
        }

        StopEngine();
    }
}