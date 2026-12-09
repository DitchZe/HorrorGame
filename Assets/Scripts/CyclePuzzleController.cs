using UnityEngine;
using UnityEngine.UI; // Use UnityEngine.UIElements if using modern UI Toolkit

public class CyclePuzzleController : MonoBehaviour
{
    [Header("Puzzle Settings")]
    public int totalLights = 5;
    private float minX = -15.0f;
    private float maxX = -10.0f;
    private float minY = -2.0f;
    private float maxY = 15.0f;


    public GameObject WinManager;
    
    [Header("Visual Components")]
    public Image[] lightImages; // Assign your 5 Button Images here in order (0 to 4)
    public Color colorOn = Color.yellow;
    public Color colorOff = Color.gray;

    // Track the true boolean state of each light
    [SerializeField]
    private bool[] lightStates;

    void Start()
    {
        lightStates = new bool[totalLights];
        RandomizePuzzle();
        randomizeLocation(minX, maxX, minY, maxY);

    }

    // Call this function when a user clicks a button. Pass the button's index (0-4).
    public void OnLightClicked(int index)
    {
        // 1. Toggle the clicked light
        ToggleLight(index);

        // 2. Toggle Left Neighbor (with modulo wrap-around)
        int leftNeighbor = (index - 1 + totalLights) % totalLights;
        ToggleLight(leftNeighbor);

        // 3. Toggle Right Neighbor (with modulo wrap-around)
        int rightNeighbor = (index + 1) % totalLights;
        ToggleLight(rightNeighbor);

        // Update visuals and check for win condition
        UpdateVisuals();
        CheckWinCondition();
    }

    private void ToggleLight(int index)
    {
        lightStates[index] = !lightStates[index];
    }

    private void UpdateVisuals()
    {
        for (int i = 0; i < totalLights; i++)
        {
            lightImages[i].color = lightStates[i] ? colorOn : colorOff;
        }
    }

    private void RandomizePuzzle()
    {
        // Don't just randomize bools freely, or the puzzle might be mathematically impossible!
        // Instead, simulate random "clicks" to ensure it's always solvable.
        for (int i = 0; i < 5; i++)
        {
            if (Random.value > 0.5f)
            {
                OnLightClicked(Random.Range(0, totalLights));
            }
        }
        
        // Ensure we didn't accidentally solve it instantly during setup
        if (IsPuzzleSolved()) 
        {
            RandomizePuzzle();
        }
    }

    private bool IsPuzzleSolved()
    {
        foreach (bool state in lightStates)
        {
            if (!state) return false; // If any light is false (off), puzzle isn't solved
        }
        return true;
    }

    private void CheckWinCondition()
    {
        if (IsPuzzleSolved())
        {
            Debug.Log("Game completed");
            Destroy(gameObject);
            RandomizePuzzle();
            UnityEngine.SceneManagement.SceneManager.LoadScene("Menu");
        }
    }

    private void randomizeLocation(float minx, float maxx, float miny, float maxy)
    {
        float randomX = Random.Range(minx, maxx);
        float randomY = Random.Range(miny, maxy);
        transform.position = new Vector3(randomX, randomY, transform.position.z);

        if (transform.position.x < minX || transform.position.x > maxX || transform.position.y < minY || transform.position.y > maxY)
        {
            randomizeLocation(minX, maxX, minY, maxY);
        }
    }

    private void OnTriggerEnter(Collider other)
    {

        if (other.CompareTag("Wall")) 
        {
        
            randomizeLocation(minX, maxX, minY, maxY);

        }

    }

}
