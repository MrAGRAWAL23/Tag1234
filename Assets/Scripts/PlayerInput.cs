using UnityEngine;

public class PlayerInput : MonoBehaviour
{
    public static PlayerInput Instance;

    // Player 1
    public float player1Horizontal;
    public bool player1Jump;

    // Player 2
    public float player2Horizontal;
    public bool player2Jump;

    // Player 3
    public float player3Horizontal;
    public bool player3Jump;

    // Player 4
    public float player4Horizontal;
    public bool player4Jump;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Update()
    {
        ReadPlayer1Input();
        ReadPlayer2Input();
        ReadPlayer3Input();
        ReadPlayer4Input();
    }

    private void ReadPlayer1Input()
    {
        player1Horizontal = 0f;

        if (Input.GetKey(KeyCode.A))
            player1Horizontal = -1f;

        if (Input.GetKey(KeyCode.D))
            player1Horizontal = 1f;

        player1Jump = Input.GetKeyDown(KeyCode.W);
    }

    private void ReadPlayer2Input()
    {
        player2Horizontal = 0f;

        if (Input.GetKey(KeyCode.LeftArrow))
            player2Horizontal = -1f;

        if (Input.GetKey(KeyCode.RightArrow))
            player2Horizontal = 1f;

        player2Jump = Input.GetKeyDown(KeyCode.UpArrow);
    }

    private void ReadPlayer3Input()
    {
        player3Horizontal = 0f;

        if (Input.GetKey(KeyCode.Keypad4))
            player3Horizontal = -1f;

        if (Input.GetKey(KeyCode.Keypad6))
            player3Horizontal = 1f;

        player3Jump = Input.GetKeyDown(KeyCode.Keypad8);
    }

    private void ReadPlayer4Input()
    {
        player4Horizontal = 0f;

        if (Input.GetKey(KeyCode.J))
            player4Horizontal = -1f;

        if (Input.GetKey(KeyCode.L))
            player4Horizontal = 1f;

        player4Jump = Input.GetKeyDown(KeyCode.I);
    }
}