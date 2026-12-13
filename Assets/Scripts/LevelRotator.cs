using UnityEngine;

public class LevelRotator : MonoBehaviour
{
    public static LevelRotator Instance;

    //[SerializeField] AudioClip rotateSound, wallDisappearSound;
    //[SerializeField] AudioSource nonpersistentSoundSource;
    [SerializeField] Rigidbody2D levelBody;
    [SerializeField] float rotationSpeed = 180f;
    [SerializeField] float rotationAmount = 90f;

    [System.Serializable]
    public class ObjectGroup
    {
        public int associatedNumber;
        public GameObject[] objects;
    }

    public ObjectGroup[] objectGroups;

    float targetAngle;
    bool isRotating;
    int rotateNumber;

    void Awake()
    {
        Instance = this;
    }

    public void RotateClockwise()
    {
        StartRotation(-1);
    }

    public void RotateCounterClockwise()
    {
        StartRotation(1);
    }

    private void StartRotation(int direction)
    {
        if (isRotating || rotateNumber == 11)
            return;

        isRotating = true;
        rotateNumber++;

        GameManager.Instance.nonpersistentSoundSource.PlayOneShot(GameManager.Instance.rotateSound);

        GameManager.Instance.levelUIScript.IncreaseRotationText(rotateNumber);

        foreach (ObjectGroup group in objectGroups)
        {
            if (rotateNumber == group.associatedNumber)
            {
                foreach (GameObject obj in group.objects)
                {
                    obj.SetActive(false);
                }
            }
        }

        targetAngle = levelBody.rotation + direction * rotationAmount;
    }

    private void FixedUpdate()
    {
        if (!isRotating)
            return;

        float nextAngle = Mathf.MoveTowardsAngle(levelBody.rotation, targetAngle, rotationSpeed * Time.fixedDeltaTime);

        levelBody.MoveRotation(nextAngle);

        if (Mathf.Abs(Mathf.DeltaAngle(nextAngle, targetAngle)) < 0.01f)
        {
            levelBody.MoveRotation(targetAngle);
            isRotating = false;
        }
    }
}
