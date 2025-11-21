using UnityEngine;

public class UnitSpawner : MonoBehaviour
{
    public GameObject unitPrefab;
    public Transform spawnPoint;
    public EnergySystem energySystem;
    public float unitCost = 20f;

    public void SpawnUnit()
    {
        if (energySystem.SpendEnergy(unitCost))
        {
            Instantiate(unitPrefab, spawnPoint.position, Quaternion.identity);
        }
    }
}