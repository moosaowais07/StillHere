using System.Collections;
using UnityEngine;

// Hangs on the ceiling, flashes a warning, then drops an arrow. Repeats forever.
public class ArrowShooter : MonoBehaviour
{
    public GameObject arrowPrefab;
    public Transform firePoint;
    public float interval = 2f;      // time between arrows
    public float startDelay = 0f;    // offset so shooters don't fire together
    public Sprite[] warningFrames;   // shooter frames to play before firing
    public float warningTime = 0.6f; // how long the warning lasts

    IEnumerator Start()
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        Sprite idle = sr.sprite;
        yield return new WaitForSeconds(startDelay);

        while (true)
        {
            if (warningFrames.Length > 0)
            {
                float step = warningTime / warningFrames.Length;
                foreach (Sprite frame in warningFrames)
                {
                    sr.sprite = frame;
                    yield return new WaitForSeconds(step);
                }
            }
            else
            {
                yield return new WaitForSeconds(warningTime);
            }

            Instantiate(arrowPrefab, firePoint.position, Quaternion.identity, transform.parent);
            sr.sprite = idle;
            yield return new WaitForSeconds(interval);
        }
    }
}