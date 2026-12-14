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

    public void AttemptRotateClockwise()
    {
        LevelRotator.Instance.RotateClockwise();
    }

    public void AttemptRotateCounterClockwise()
    {
        LevelRotator.Instance.RotateCounterClockwise();
    }
}
