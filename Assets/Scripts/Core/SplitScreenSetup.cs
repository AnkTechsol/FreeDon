using UnityEngine;

public class SplitScreenSetup : MonoBehaviour
{
    public GameManager gameManager;
    public InputMapping inputMapping; // Configurable in Inspector

    private void Start()
    {
        if (!gameManager) gameManager = GameManager.Instance;
        
        // Setup Players
        if (gameManager.Player1 && gameManager.Player2)
        {
            // Player 1 (Top Half)
            Camera c1 = gameManager.Player1.PlayerCamera;
            c1.rect = new Rect(0, 0.5f, 1, 0.5f);
            
            // Player 2 (Bottom Half)
            Camera c2 = gameManager.Player2.PlayerCamera;
            c2.rect = new Rect(0, 0, 1, 0.5f);

            // Initialize Inputs
            // P1 gets Mouse/Key
            gameManager.Player1.Initialize(new Player1Input(inputMapping));
            
            // P2 gets Keyboard Only
            gameManager.Player2.Initialize(new Player2Input(inputMapping));
            
            // Set IDs
            gameManager.Player1.PlayerID = 1;
            gameManager.Player2.PlayerID = 2;
        }
    }
}
