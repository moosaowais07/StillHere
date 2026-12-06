using UnityEngine;

public class RepeatPieces : MonoBehaviour
{
    public GameObject piece;
    public int count = 60;
    public float spacing = 4f;

    void Start()
    {
        for (int i = 0; i < count; i++)
        {
            Vector3 pos = piece.transform.position + new Vector3(i * spacing, 0f, 0f);
            Instantiate(piece, pos, Quaternion.identity, transform);
        }
        piece.SetActive(false);
    }
}