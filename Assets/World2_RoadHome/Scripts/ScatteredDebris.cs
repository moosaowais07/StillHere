using UnityEngine;

public class ScatterDebris : MonoBehaviour
{
    public GameObject piece;
    public int count = 10;
    public Vector2 area = new Vector2(3f, 0.35f);
    public float minSize = 0.05f;
    public float maxSize = 0.1f;

    void Start()
    {
        for (int i = 0; i < count; i++)
        {
            Vector3 offset = new Vector3(
                Random.Range(-area.x / 2f, area.x / 2f),
                Random.Range(-area.y / 2f, area.y / 2f),
                0f);

            GameObject p = Instantiate(piece,
                transform.position + offset,
                Quaternion.Euler(0f, 0f, Random.Range(0f, 180f)),
                transform);

            float s = Random.Range(minSize, maxSize);
            p.transform.localScale = new Vector3(s, s, 1f);
            p.SetActive(true);
        }
        piece.SetActive(false);
    }
}