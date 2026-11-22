using System;
using System.Collections.Generic;
using System.Data;
using Unity.PlasticSCM.Editor.WebApi;
using UnityEditor;
using UnityEngine;

// Defines all the time periods supported
// Evening and late night is added here for testing that the system works and for future if needed
public enum TimeOfDay
{
    Evening,
    Night,
    LateNight
}

//This stores the settings for one specific time period
[Serializable]
public class TimePeriodSettings
{
    [Tooltip("Select which time period these lightign settings belong to")]
    public TimeOfDay timeOfDay;

    [Header("Lighting Settings")]

    [Tooltip("Sets the ambient (overall environment) light color for this time period")]
    public Color ambientColor;

    [Tooltip("Sets the color of the main directional light")]
    public Color dirLightColor;

    [Tooltip("Controls the brightness of the main directional light. 0 = off, 1 = normal, 2 = bright")]
    [Range(0f, 2f)]
    public float dirLightIntensity;
}

public class TimeManager : MonoBehaviour
{
    [Header("Time Settings")]

    [Tooltip("Choose which time period the game starts with")]
    [SerializeField]
    TimeOfDay startingTime = TimeOfDay.Night;

    [Tooltip("Add and configure the lighting settings for each time period used in game")]
    [SerializeField]
    List<TimePeriodSettings> availablePeriods = new List<TimePeriodSettings>();

    [Header("Lighting References")]

    [Tooltip("Drag the main directional light into this field. The light will receive the selected time periods color and intensity")]
    [SerializeField]
    Light mainDirLight;

    // Current active time period
    // Other scripts can read this, but only this class can change it
    public TimeOfDay CurrentTime {get; private set;}

    // Runs automatically when the game starts
    void Start()
    {
        SetTime(startingTime);
    }

    // Changes the current time period and applies lighting settings
    public void SetTime(TimeOfDay newTime)
    {
        // Find the lighting settings that match the requested time
        TimePeriodSettings settings = availablePeriods.Find(period => period.timeOfDay == newTime);

        // Stop if no settings have been configured for this time period.
        if (settings == null)
        {
            Debug.LogWarning("No lightings settings found for time: " + newTime);
            return;
        }

        // Update the currently active time
        CurrentTime = newTime;

        // Apply the ambient lighting color
        RenderSettings.ambientLight = settings.ambientColor;

        // Apply the directional light settings if a light has been assigned
        if (mainDirLight != null)
        {
            mainDirLight.color = settings.dirLightColor;
            mainDirLight.intensity = settings.dirLightIntensity;
        }

        Debug.Log("Time changed to: " + CurrentTime);
    }
}
