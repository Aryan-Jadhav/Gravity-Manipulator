using UnityEngine;

public class Gravity_Manipulator : MonoBehaviour
{
    [SerializeField] private GameObject Environment;
    [SerializeField] private GameObject hologram;
    [SerializeField] private GameObject hologram_Holder;
    [SerializeField] private Transform player;

    public CameraController cameraController;
    public ThirdPersonController thirdPersonController;
    public Animator animator;

    public float rotationAngle = 90f;
    public float rotationDuration = 0.5f;

    private Vector3 lastInputDirection = Vector3.zero;
    private Vector3 cumulativeRotation = Vector3.zero;

    private bool isRotating = false;
    private Quaternion initialRotation;
    private Quaternion targetRotation;
    private float rotationProgress = 0f;
    private Vector3 rotationAxis;
    private Vector3 pivotPoint;

    private void Update()
    {
        if (isRotating)
        {
            rotationProgress += Time.deltaTime / rotationDuration;
            Quaternion newRotation = Quaternion.Slerp(initialRotation, targetRotation, rotationProgress);

            Quaternion deltaRotation = newRotation * Quaternion.Inverse(Environment.transform.rotation);
            Vector3 offset = Environment.transform.position - pivotPoint;
            Vector3 rotatedOffset = deltaRotation * offset;

            Environment.transform.position = pivotPoint + rotatedOffset;
            Environment.transform.rotation = newRotation;

            if (rotationProgress >= 1f)
            {
                isRotating = false;
                FinishRotation();
            }

            return;
        }

        float yRotation = Mathf.Round(player.eulerAngles.y / 90f) * 90f;
        bool isFacing90 = Mathf.Approximately(yRotation % 360f, 90f);
        bool isFacing270 = Mathf.Approximately(yRotation % 360f, 270f);
        bool invertAxis = Mathf.Approximately(yRotation % 360f, 180f);

        if (Input.GetKey(KeyCode.LeftArrow) ||
            Input.GetKey(KeyCode.RightArrow) ||
            Input.GetKey(KeyCode.UpArrow) ||
            Input.GetKey(KeyCode.DownArrow))
        {
            cameraController.enabled = false;
            thirdPersonController.enabled = false;

            if (hologram_Holder.transform.childCount < 1)
            {
                Instantiate(hologram, Vector3.zero, Quaternion.identity, hologram_Holder.transform);
                GameObject holo = hologram_Holder.transform.GetChild(0).gameObject;
                holo.transform.localPosition = new Vector3(0, -2.296f, 0);
                holo.transform.localEulerAngles = Vector3.zero;
                animator.SetBool("is idle", true);
                cumulativeRotation = Vector3.zero;
            }

            if (hologram_Holder.transform.childCount == 1)
            {
                if (Input.GetKeyDown(KeyCode.RightArrow))
                {
                    RotateHologram(Vector3.forward);
                    lastInputDirection = -Vector3.forward;
                }
                if (Input.GetKeyDown(KeyCode.LeftArrow))
                {
                    RotateHologram(Vector3.back);
                    lastInputDirection = -Vector3.back;
                }
                if (Input.GetKeyDown(KeyCode.UpArrow))
                {
                    RotateHologram(Vector3.left);
                    lastInputDirection = -Vector3.left;
                }
                if (Input.GetKeyDown(KeyCode.DownArrow))
                {
                    RotateHologram(Vector3.right);
                    lastInputDirection = -Vector3.right;
                }
            }
        }

        if (Input.GetKeyDown(KeyCode.Return))
        {
            if (hologram_Holder.transform.childCount > 0 && lastInputDirection != Vector3.zero)
            {
                Vector3 localEuler = hologram_Holder.transform.localEulerAngles;
                bool isFlat = Mathf.Approximately(Mathf.Repeat(localEuler.x, 360f), 0f) && Mathf.Approximately(Mathf.Repeat(localEuler.z, 360f), 0f);


                if (isFlat)
                {
                    // Skip rotation if hologram is flat
                    cameraController.enabled = true;
                    thirdPersonController.enabled = true;
                    hologram_Holder.transform.localEulerAngles = Vector3.zero;
                    Destroy(hologram_Holder.transform.GetChild(0).gameObject);
                    animator.SetBool("is idle", false);
                    lastInputDirection = Vector3.zero;
                    return;
                }
                Vector3 rotateAxis = lastInputDirection;

                if (isFacing90)
                {
                    if (rotateAxis == Vector3.left) rotateAxis = -Vector3.back;
                    else if (rotateAxis == Vector3.right) rotateAxis = -Vector3.forward;
                    else if (rotateAxis == Vector3.forward) rotateAxis = -Vector3.left;
                    else if (rotateAxis == Vector3.back) rotateAxis = -Vector3.right;
                }
                else if (isFacing270)
                {
                    if (rotateAxis == Vector3.left) rotateAxis = Vector3.back;
                    else if (rotateAxis == Vector3.right) rotateAxis = Vector3.forward;
                    else if (rotateAxis == Vector3.forward) rotateAxis = Vector3.left;
                    else if (rotateAxis == Vector3.back) rotateAxis = Vector3.right;
                }

                if (invertAxis)
                {
                    rotateAxis = -rotateAxis;
                }

                StartSmoothRotation(rotateAxis);
                Destroy(hologram_Holder.transform.GetChild(0).gameObject);
                animator.SetBool("is idle", false);
                lastInputDirection = Vector3.zero;
            }

            cameraController.enabled = true;
            thirdPersonController.enabled = true;
            hologram_Holder.transform.localEulerAngles = Vector3.zero;
        }
    }

    private void RotateHologram(Vector3 axis)
    {
        Vector3 newCumulative = cumulativeRotation;

        if (axis == Vector3.right) newCumulative.x += rotationAngle;
        if (axis == Vector3.left) newCumulative.x -= rotationAngle;
        if (axis == Vector3.forward) newCumulative.z += rotationAngle;
        if (axis == Vector3.back) newCumulative.z -= rotationAngle;

        if (Mathf.Abs(newCumulative.x) > 90f || Mathf.Abs(newCumulative.z) > 90f)
            return;

        hologram_Holder.transform.Rotate(axis * rotationAngle, Space.Self);
        cumulativeRotation = newCumulative;
    }

    private void StartSmoothRotation(Vector3 axis)
    {
        isRotating = true;
        rotationAxis = axis;
        rotationProgress = 0f;

        pivotPoint = player.position;
        initialRotation = Environment.transform.rotation;
        targetRotation = Quaternion.AngleAxis(rotationAngle, axis) * initialRotation;
    }

    private void FinishRotation()
    {
        Vector3 newPosition = Environment.transform.position;

        Transform[] children = new Transform[Environment.transform.childCount];
        for (int i = 0; i < Environment.transform.childCount; i++)
        {
            children[i] = Environment.transform.GetChild(i);
        }

        foreach (Transform child in children)
        {
            child.SetParent(null, true);
        }

        Environment.transform.rotation = Quaternion.identity;
        Environment.transform.position = newPosition;

        foreach (Transform child in children)
        {
            child.SetParent(Environment.transform, true);
        }
    }
}