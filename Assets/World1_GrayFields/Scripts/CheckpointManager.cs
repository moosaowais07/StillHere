
using System.Collections;
using UnityEngine;

public class CheckpointManager : MonoBehaviour
{
    [SerializeField] private GameObject checkpointPopup;

    private Vector3 currentCheckpoint;
    private Transform currentFlag;
    private Coroutine popupRoutine;

    private void Awake()
    {
        currentCheckpoint = GameObject.FindGameObjectWithTag("Player")
            .transform.position;
    }

    public void SetCheckpoint(Transform flag)
    {
        currentCheckpoint = flag.position;
        if (currentFlag == flag)
            return;

        currentFlag = flag;
        if (checkpointPopup == null)
            return;

        if (popupRoutine != null)
            StopCoroutine(popupRoutine);
        popupRoutine = StartCoroutine(ShowCheckpointPopup());
    }

    private IEnumerator ShowCheckpointPopup()
    {
        checkpointPopup.SetActive(true);
        yield return new WaitForSecondsRealtime(2f);
        checkpointPopup.SetActive(false);
        popupRoutine = null;
    }

    public void RespawnPlayer(GameObject player)
    {
        player.transform.position = currentCheckpoint;

        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
        }

        Debug.Log("Saad respawned at checkpoint!");
    }
}
