using UnityEngine;

public class GameStateController : MonoBehaviour
{
    [field: SerializeField]
    public Unit PlayerUnitPrefab { get; private set; }

    [field: SerializeField]
    public Transform PlayerUnitSpawnLocation { get; private set; }

    [field: SerializeField]
    public UnitSpawner UnitSpawner { get; private set; }
}