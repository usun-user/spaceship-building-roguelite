using UnityEngine;

public class RotateInput : MonoBehaviour
{
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q))
        {
            AttemptRotateClockwise();
        } 
        else if (Input.GetKeyDown(KeyCode.E))
        {
            AttemptRotateCounterClockwise();
        }
    }

    void AttemptRotateClockwise()
    {
        LevelRotator.Instance.RotateClockwise();
    }

    void AttemptRotateCounterClockwise()
    {
        LevelRotator.Instance.RotateCounterClockwise();
    }
}
