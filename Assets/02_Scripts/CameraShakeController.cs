using UnityEngine;
using Unity.Cinemachine; 

public class CameraShakeController : MonoBehaviour
{
    [Header("Configuración del Temblor")]
    public float maxShakeDistance = 15f;
    public float maxAmplitude = 3.0f;
    public float maxFrequency = 2.5f;

    [Header("Referencias de Cinemachine")]
    public CinemachineCamera virtualCamera; 

    private Transform monsterTransform;
    private CinemachineBasicMultiChannelPerlin virtualCameraNoise;

    void Start()
    {
        if (virtualCamera != null)
        {
            
            virtualCameraNoise = virtualCamera.GetComponent<CinemachineBasicMultiChannelPerlin>();
        }

        AdvancedEnemyAI monsterScript = Object.FindFirstObjectByType<AdvancedEnemyAI>();
        if (monsterScript != null)
        {
            monsterTransform = monsterScript.transform;
        }
    }

    void Update()
    {
        if (monsterTransform == null || virtualCameraNoise == null) return;

        float distanceToMonster = Vector3.Distance(transform.position, monsterTransform.position);

        if (distanceToMonster < maxShakeDistance)
        {
            float proximityFactor = 1f - (distanceToMonster / maxShakeDistance);

           
            virtualCameraNoise.AmplitudeGain = proximityFactor * maxAmplitude;
            virtualCameraNoise.FrequencyGain = proximityFactor * maxFrequency;
        }
        else
        {
            virtualCameraNoise.AmplitudeGain = 0f;
            virtualCameraNoise.FrequencyGain = 0f;
        }
    }
}