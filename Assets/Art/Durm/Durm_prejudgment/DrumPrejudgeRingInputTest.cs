using UnityEngine;

/// <summary>
/// Space: start prejudge
/// J: hit
/// </summary>
public class DrumPrejudgeRingInputTest : MonoBehaviour
{
    [SerializeField] private DrumPrejudgeRingController controller;
    [SerializeField] private float testDelay = 0.6f;

    private void Awake()
    {
        if (controller == null)
        {
            controller = GetComponent<DrumPrejudgeRingController>();
        }
    }

    private void Update()
    {
        if (controller == null)
        {
            return;
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            controller.StartPrejudgeByDelay(testDelay);
        }

        if (Input.GetKeyDown(KeyCode.J))
        {
            controller.NotifyHit();
        }
    }
}
