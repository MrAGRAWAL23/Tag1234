using UnityEngine;

public class PlayerTrigger : MonoBehaviour
{
    private PlayerController owner;

    private void Awake()
    {
        owner = GetComponentInParent<PlayerController>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerController otherPlayer =
            other.GetComponentInParent<PlayerController>();

        if (otherPlayer == null)
            return;

        if (otherPlayer == owner)
            return;

        if (GameManager.Instance == null)
            return;

        // Only the player who is currently IT can tag.
        if (!GameManager.Instance.IsIt(owner))
            return;

        GameManager.Instance.TransferTag(
            owner,
            otherPlayer
        );
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        PlayerController otherPlayer =
            other.GetComponentInParent<PlayerController>();

        if (otherPlayer == null)
            return;

        if (otherPlayer == owner)
            return;

        if (GameManager.Instance == null)
            return;

        GameManager.Instance.PlayersSeparated(
            owner,
            otherPlayer
        );
    }
}