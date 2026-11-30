using UnityEngine;

public enum ZoneType { Dark, Cold, Warm }

public class EnvironmentZone : MonoBehaviour
{
    public ZoneType zoneType;

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        switch (zoneType)
        {
            case ZoneType.Dark:
                other.GetComponent<SanitySystem>()?.EnterDark();
                break;
            case ZoneType.Cold:
                other.GetComponent<TemperatureSystem>()?.EnterColdZone();
                break;
            case ZoneType.Warm:
                other.GetComponent<TemperatureSystem>()?.EnterWarmZone();
                break;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        switch (zoneType)
        {
            case ZoneType.Dark:
                other.GetComponent<SanitySystem>()?.ExitDark();
                break;
            case ZoneType.Cold:
                other.GetComponent<TemperatureSystem>()?.ExitColdZone();
                break;
            case ZoneType.Warm:
                other.GetComponent<TemperatureSystem>()?.ExitWarmZone();
                break;
        }
    }
}