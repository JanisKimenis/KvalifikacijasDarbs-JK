using UnityEngine;

public class assignController : MonoBehaviour
{
    public enum difficultyLevel { easy, medium, hard };
    //The job of this class is to assign what controlls the battle-bot that is spawned in the game with this script. 
    //It will assign the player or the AI to the battle-bot.
    [Header("Controller Assignment")]
    [SerializeField] private bool isPlayerControlled;

    [Header("Difficulty For AI (Ignored if isPlayerController)")]
    
    [SerializeField] private difficultyLevel aiDifficulty;

    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
