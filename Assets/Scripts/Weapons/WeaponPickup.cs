using UnityEngine;

public class WeaponPickup : MonoBehaviour
{
    public GameObject WeaponPrefab; // The weapon prefab to give
    public string WeaponName; // Must match class name or ID? Or just use prefab
    public float RotateSpeed = 90f;

    private void Update()
    {
        transform.Rotate(Vector3.up * RotateSpeed * Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        PlayerController player = other.GetComponent<PlayerController>();
        if (player != null)
        {
            // Check if player wants to pick up? 
            // Prompt says: "Weapon pickup system (press F/N to pick up)"
            // So this shouldn't auto-pickup.
            // But OnTriggerEnter is auto. 
            // We need OnTriggerStay + check Input.
        }
    }

    private void OnTriggerStay(Collider other)
    {
        PlayerController player = other.GetComponent<PlayerController>();
        // We can't access player input directly here cleanly without coupling.
        // Better: PlayerController has an "Interaction" system.
        // OR: Simple check via GetComponent<PlayerController>().GetInput().GetInteract() 
        // But PlayerController doesn't expose InputProvider publically yet. 
        // It has a method `HandleActions` which processes inputs.
        
        // Let's make PlayerController check for pickups.
        // PlayerController.OnTriggerStay -> if (Interact) -> Pickup.
    }
}
