using UnityEngine;

public class StatsCalculations : MonoBehaviour
{
    [SerializeField] private Stats stats;

    private void Awake()
    {
        if (stats == null)
        {
            stats = GetComponent<Stats>();
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
