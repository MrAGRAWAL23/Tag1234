using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Gameplay")]
    [SerializeField] private GameObject gameplayElements;

    [Header("Players")]
    [SerializeField] private PlayerController player1;
    [SerializeField] private PlayerController player2;
    [SerializeField] private PlayerController player3;
    [SerializeField] private PlayerController player4;

    [Header("Player UI")]
    [SerializeField] private PlayerUI player1UI;
    [SerializeField] private PlayerUI player2UI;
    [SerializeField] private PlayerUI player3UI;
    [SerializeField] private PlayerUI player4UI;

    [Header("Game Settings")]
    [SerializeField] private int activePlayerCount = 4;
    [SerializeField] private float startingPoints = 60f;

    private PlayerInput playerInput;

    private PlayerController currentItPlayer;

    private float player1Points;
    private float player2Points;
    private float player3Points;
    private float player4Points;

    private bool gameRunning;

    // The two players involved in the most recent tag.
    private PlayerController lastTagPlayerA;
    private PlayerController lastTagPlayerB;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        playerInput = PlayerInput.Instance;
    }

    public void StartGame(int playerCount)
    {
        activePlayerCount = playerCount;

        // Enable all gameplay objects.
        if (gameplayElements != null)
        {
            gameplayElements.SetActive(true);
        }

        // Enable correct players and their UI.
        SetActivePlayers(playerCount);

        // Start the actual round.
        InitializeGame();
    }

    private void SetActivePlayers(int playerCount)
    {
        // -------------------------
        // Players
        // -------------------------

        player1.gameObject.SetActive(true);
        player2.gameObject.SetActive(playerCount >= 2);
        player3.gameObject.SetActive(playerCount >= 3);
        player4.gameObject.SetActive(playerCount >= 4);

        // -------------------------
        // Player UI
        // -------------------------

        player1UI.gameObject.SetActive(true);
        player2UI.gameObject.SetActive(playerCount >= 2);
        player3UI.gameObject.SetActive(playerCount >= 3);
        player4UI.gameObject.SetActive(playerCount >= 4);
    }

    private void Update()
    {
        GivePlayerInput();

        if (!gameRunning)
            return;

        UpdateItTimer();
        UpdatePlayerUI();
    }

    // =========================================================
    // GAME START
    // =========================================================

    private void InitializeGame()
    {
        player1Points = startingPoints;
        player2Points = startingPoints;
        player3Points = startingPoints;
        player4Points = startingPoints;

        currentItPlayer = GetRandomPlayer();

        gameRunning = true;

        // Clear previous tag information.
        lastTagPlayerA = null;
        lastTagPlayerB = null;

        Debug.Log(
            "GAME START! Player " +
            currentItPlayer.PlayerNumber +
            " is IT!"
        );

        UpdatePlayerUI();
    }

    // =========================================================
    // RANDOM IT PLAYER
    // =========================================================

    private PlayerController GetRandomPlayer()
    {
        int randomPlayer = Random.Range(1, activePlayerCount + 1);

        switch (randomPlayer)
        {
            case 1:
                return player1;

            case 2:
                return player2;

            case 3:
                return player3;

            case 4:
                return player4;

            default:
                return player1;
        }
    }

    // =========================================================
    // IT TIMER
    // =========================================================

    private void UpdateItTimer()
    {
        if (currentItPlayer == null)
            return;

        float amountToRemove = Time.deltaTime;

        if (currentItPlayer == player1)
        {
            player1Points -= amountToRemove;
            player1Points = Mathf.Max(0f, player1Points);
        }
        else if (currentItPlayer == player2)
        {
            player2Points -= amountToRemove;
            player2Points = Mathf.Max(0f, player2Points);
        }
        else if (currentItPlayer == player3)
        {
            player3Points -= amountToRemove;
            player3Points = Mathf.Max(0f, player3Points);
        }
        else if (currentItPlayer == player4)
        {
            player4Points -= amountToRemove;
            player4Points = Mathf.Max(0f, player4Points);
        }

        CheckGameOver();
    }

    // =========================================================
    // TAG TRANSFER
    // =========================================================

    public void TransferTag(
        PlayerController taggingPlayer,
        PlayerController taggedPlayer
    )
    {
        if (!gameRunning)
            return;

        // The player must currently be IT.
        if (taggingPlayer != currentItPlayer)
            return;

        // Can't tag yourself.
        if (taggingPlayer == taggedPlayer)
            return;

        // -----------------------------------------------------
        // Prevent immediate tag-back between the same two
        // players while their triggers are still overlapping.
        // -----------------------------------------------------

        if (IsPreviousTagPair(taggingPlayer, taggedPlayer))
        {
            return;
        }

        // -----------------------------------------------------
        // Transfer IT.
        // -----------------------------------------------------

        currentItPlayer = taggedPlayer;

        // Remember these two players.
        lastTagPlayerA = taggingPlayer;
        lastTagPlayerB = taggedPlayer;

        Debug.Log(
            "TAG! Player " +
            taggingPlayer.PlayerNumber +
            " passed through Player " +
            taggedPlayer.PlayerNumber
        );

        Debug.Log(
            "Player " +
            taggedPlayer.PlayerNumber +
            " is now IT!"
        );
    }

    // =========================================================
    // CHECK PREVIOUS TAG PAIR
    // =========================================================

    private bool IsPreviousTagPair(
        PlayerController playerA,
        PlayerController playerB
    )
    {
        if (lastTagPlayerA == null || lastTagPlayerB == null)
            return false;

        bool sameDirection =
            playerA == lastTagPlayerA &&
            playerB == lastTagPlayerB;

        bool reverseDirection =
            playerA == lastTagPlayerB &&
            playerB == lastTagPlayerA;

        return sameDirection || reverseDirection;
    }

    // =========================================================
    // CALLED WHEN PLAYERS SEPARATE
    // =========================================================

    public void PlayersSeparated(
        PlayerController playerA,
        PlayerController playerB
    )
    {
        if (lastTagPlayerA == null || lastTagPlayerB == null)
            return;

        bool samePair =
            (playerA == lastTagPlayerA &&
             playerB == lastTagPlayerB)
            ||
            (playerA == lastTagPlayerB &&
             playerB == lastTagPlayerA);

        if (!samePair)
            return;

        lastTagPlayerA = null;
        lastTagPlayerB = null;

        Debug.Log(
            "Players " +
            playerA.PlayerNumber +
            " and " +
            playerB.PlayerNumber +
            " separated. They can tag again."
        );
    }

    // =========================================================
    // GAME OVER
    // =========================================================

    private void CheckGameOver()
    {
        float currentPoints = GetPlayerPoints(currentItPlayer);

        if (currentPoints > 0f)
            return;

        gameRunning = false;

        Debug.Log(
            "GAME OVER! Player " +
            currentItPlayer.PlayerNumber +
            " lost!"
        );

        Debug.Log(
            "Winner: All other active players!"
        );
    }

    // =========================================================
    // GET POINTS
    // =========================================================

    private float GetPlayerPoints(PlayerController player)
    {
        if (player == player1)
            return player1Points;

        if (player == player2)
            return player2Points;

        if (player == player3)
            return player3Points;

        if (player == player4)
            return player4Points;

        return 0f;
    }

    // =========================================================
    // UI
    // =========================================================

    private void UpdatePlayerUI()
    {
        if (player1UI != null)
            player1UI.SetPoints(player1Points, startingPoints);

        if (player2UI != null)
            player2UI.SetPoints(player2Points, startingPoints);

        if (player3UI != null)
            player3UI.SetPoints(player3Points, startingPoints);

        if (player4UI != null)
            player4UI.SetPoints(player4Points, startingPoints);
    }

    // =========================================================
    // PLAYER INPUT
    // =========================================================

    private void GivePlayerInput()
    {
        if (playerInput == null)
            return;

        if (player1 != null)
        {
            player1.SetInput(
                playerInput.player1Horizontal,
                playerInput.player1Jump
            );
        }

        if (player2 != null)
        {
            player2.SetInput(
                playerInput.player2Horizontal,
                playerInput.player2Jump
            );
        }

        if (player3 != null)
        {
            player3.SetInput(
                playerInput.player3Horizontal,
                playerInput.player3Jump
            );
        }

        if (player4 != null)
        {
            player4.SetInput(
                playerInput.player4Horizontal,
                playerInput.player4Jump
            );
        }
    }

    // =========================================================
    // DEBUG / IT CHECK
    // =========================================================

    public bool IsIt(PlayerController player)
    {
        return player == currentItPlayer;
    }

    public void StopGame()
    {
        gameRunning = false;

        Debug.Log("GAME STOPPED");
    }
}