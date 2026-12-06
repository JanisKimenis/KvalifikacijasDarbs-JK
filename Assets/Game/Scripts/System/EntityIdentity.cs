using UnityEngine;

[RequireComponent(typeof(Stats))]
public class EntityIdentity : MonoBehaviour
{
    [Header("Identity")]
    [SerializeField] private int entityId;
    [SerializeField] private int ownerEntityId = -1; // Matches entityId for self; summoner's ID for summons
    [SerializeField] private int teamId;
    [SerializeField] private bool isBot;

    [Header("Multiplayer (Steamworks Ready)")]
    [Tooltip("0 for bots and summons; set to player's Steam ID for human players")]
    [SerializeField] private ulong steamId;

    public int EntityId => entityId;
    public int OwnerEntityId => ownerEntityId;
    public int TeamId => teamId;
    public bool IsBot => isBot;
    public ulong SteamId => steamId;

    public Stats Stats { get; private set; }

    private void Awake()
    {
        Stats = GetComponent<Stats>();
    }

    public void Initialize(int id, int team, bool bot, ulong playerSteamId = 0, int ownerId = -1)
    {
        entityId = id;
        teamId = team;
        isBot = bot;
        steamId = playerSteamId;
        ownerEntityId = ownerId >= 0 ? ownerId : id;
    }

    public bool IsSameTeam(EntityIdentity other)
    {
        return other != null && teamId == other.teamId;
    }

    public bool IsOwnedBy(int candidateOwnerId)
    {
        return ownerEntityId == candidateOwnerId;
    }
}