using UnityEngine;

public class UnitSpawner : MonoBehaviour
{
    public Unit Spawn(Unit unitPrefab, Transform location)
    {
        // Spawn and hold a reference to the Unit
        Unit newUnit = Instantiate(
            unitPrefab,
            location.position,
            location.rotation
        );

        // Additional setup can go here later:
        // spawn effects, animations, etc.

        return newUnit;
    }
}