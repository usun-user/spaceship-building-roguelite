using UnityEngine;
using UnityEngine.Tilemaps;

public class LevelRotator : MonoBehaviour
{
    public static LevelRotator Instance;

    [SerializeField] Rigidbody2D levelBody;
    [SerializeField] float rotationSpeed = 90f;
    [SerializeField] float rotationAmount = 90f;

    [System.Serializable]
    public class TileGroup
    {
        public Tilemap tilemap;
        public Vector3Int[] tilePositions;
    }

    [System.Serializable]
    public class ObjectGroup
    {
        public int associatedNumber;
        public GameObject[] objects;
        public TileGroup[] tileGroups;
    }

    public ObjectGroup[] objectGroups;

    float targetAngle, previousAngle, angularVelocity;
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

        // Deactivate objects and remove tiles
        if (objectGroups != null)
        {
            foreach (ObjectGroup group in objectGroups)
            {
                if (rotateNumber == group.associatedNumber)
                {
                    // Deactivate GameObjects
                    if (group.objects != null)
                    {
                        foreach (GameObject obj in group.objects)
                        {
                            if (obj != null)
                            {
                                obj.SetActive(false);
                            }
                        }
                    }

                    // Remove Tiles
                    if (group.tileGroups != null)
                    {
                        foreach (TileGroup tileGroup in group.tileGroups)
                        {
                            if (tileGroup.tilemap != null && tileGroup.tilePositions != null)
                            {
                                foreach (Vector3Int position in tileGroup.tilePositions)
                                {
                                    tileGroup.tilemap.SetTile(position, null);
                                }
                            }
                        }
                    }

                    GameManager.Instance.nonpersistentSoundSource.PlayOneShot(GameManager.Instance.wallDisappearSound);
                }
            }
        }

        previousAngle = levelBody.rotation;

        targetAngle = levelBody.rotation + direction * rotationAmount;
    }

    private void FixedUpdate()
    {
        if (!isRotating)
            return;

        float oldAngle = levelBody.rotation;

        float nextAngle = Mathf.MoveTowardsAngle(oldAngle, targetAngle, rotationSpeed * Time.fixedDeltaTime);

        levelBody.MoveRotation(nextAngle);

        angularVelocity = Mathf.DeltaAngle(oldAngle, nextAngle) / Time.fixedDeltaTime;

        if (Mathf.Abs(Mathf.DeltaAngle(nextAngle, targetAngle)) < 0.01f)
        {
            levelBody.MoveRotation(targetAngle);
            isRotating = false;
            angularVelocity = 0f;
        }

        /*
        float nextAngle = Mathf.MoveTowardsAngle(levelBody.rotation, targetAngle, rotationSpeed * Time.fixedDeltaTime);

        levelBody.MoveRotation(nextAngle);

        if (Mathf.Abs(Mathf.DeltaAngle(nextAngle, targetAngle)) < 0.01f)
        {
            levelBody.MoveRotation(targetAngle);
            isRotating = false;
        }
        */
    }
}
