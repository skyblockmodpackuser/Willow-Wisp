using UnityEngine;

public class LevelSwitcher : MonoBehaviour
{
    public GameObject levelA;
    public GameObject levelB;

    private bool isA = true;

    void Start()
    {
        Apply();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            isA = !isA;
            Apply();
        }
    }

    void Apply()
    {
        levelA.SetActive(isA);
        levelB.SetActive(!isA);
    }
}
