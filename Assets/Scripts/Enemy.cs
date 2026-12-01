using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Health))]
public class Enemy : MonoBehaviour
{
    // VFX game object
    [SerializeField] private GameObject burst;
    private Health health;
    // This function is run the moment the enemy object is loaded into the scene
    private void Awake()
    {
        // Get the Health component
        health = GetComponent<Health>();
        
        // Subscribe (add) to Health's death event with a method below
        health.OnDeath += HandleDeath;
    }

    // Deletes the HandleDeath method from the OnDeath event.
    private void OnDestroy()
    {
        // Unsubscribe from health death event
        health.OnDeath -= HandleDeath; 
    }
    
    // Handles enemy death
    private void HandleDeath()
    {
        // Instantiate(creating a copy) the VFX prefab to the game objects position
        Instantiate(burst, transform.position, transform.rotation);
        
        // Remove the enemy from the screen.
        Destroy(gameObject, 0);

    }

    void Update()
    {
        // Testing that the enemy dies with keyboard input (X-Key).
        if (Keyboard.current.xKey.wasPressedThisFrame)
        {
            health.Hit(100);
        }
    }
}
