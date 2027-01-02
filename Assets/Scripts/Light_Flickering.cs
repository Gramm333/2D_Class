using UnityEngine;
using UnityEngine.Rendering.Universal;

public class Light_Flickering : MonoBehaviour
{
    public GameObject lightFlicker;
    public Light2D lightSource;

    public float minIntensity = 1f;
    public float maxIntensity = 10f;
    public float flickerSpeed = 0.05f;

    private float flickerTimer;

    void Start()
    {
        lightFlicker = gameObject;
        lightSource = lightFlicker.GetComponent<Light2D>();
    }

    void Update()
    {
        if (lightSource != null)
        {
            FlickLights();
        }
    }
    public void FlickLights()
    {
        flickerTimer += Time.deltaTime;

        if (flickerTimer >= flickerSpeed)
        {
            lightSource.intensity = Random.Range(minIntensity, maxIntensity);

            flickerTimer = 0;
        }
    }

}