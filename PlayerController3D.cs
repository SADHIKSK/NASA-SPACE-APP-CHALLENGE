using UnityEngine;

public class PlayerController3D : MonoBehaviour
{
    public float moveSpeed = 5f;
    public GameObject axe;
    public GameObject treePrefab;
    public Transform treePlantPoint;
    public float axeReach = 2f;

    private Rigidbody rb;
    private Vector3 moveInput;

    private int seeds = 0;
    private int coins = 0;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (axe != null)
            axe.SetActive(false);
    }

    void Update()
    {
        moveInput.x = Input.GetAxis("Horizontal");
        moveInput.z = Input.GetAxis("Vertical");

        // Axe swing (cut tree)
        if (Input.GetKeyDown(KeyCode.X))
        {
            if (axe != null)
            {
                axe.SetActive(true); // Show axe, you can trigger animation here
                Invoke("HideAxe", 0.5f); // Hide after 0.5s
            }

            RaycastHit hit;
            if (Physics.Raycast(transform.position + Vector3.up, transform.forward, out hit, axeReach))
            {
                if (hit.collider.CompareTag("Tree"))
                {
                    Destroy(hit.collider.gameObject); // Remove the tree
                    seeds += 10;
                    coins += 3;
                    Debug.Log($"Tree Cut! Seeds: {seeds}, Coins: {coins}");
                }
            }
        }

        // Plant tree
        if (Input.GetKeyDown(KeyCode.P))
        {
            if (seeds > 0)
            {
                if (treePrefab != null && treePlantPoint != null)
                {
                    Instantiate(treePrefab, treePlantPoint.position, Quaternion.identity);
                    seeds--;
                    Debug.Log($"Tree Planted! Seeds left: {seeds}");
                }
            }
            else
            {
                Debug.Log("No seed");
            }
        }
    }

    void HideAxe()
    {
        if (axe != null)
            axe.SetActive(false);
    }

    void FixedUpdate()
    {
        rb.velocity = new Vector3(moveInput.x, rb.velocity.y, moveInput.z) * moveSpeed;
    }
}