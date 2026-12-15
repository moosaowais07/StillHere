using System.Collections;
using UnityEngine;



public class ArrowShooter : MonoBehaviour
{
    public GameObject arrowPrefab;
    public Transform firePoint;
    public float interval = 2f;      
    public float startDelay = 0f;    
    public Sprite[] warningFrames;   
    public float warningTime = 0.6f; 

    MazeRoom room;

    IEnumerator Start()
    {
        room = GetComponentInParent<MazeRoom>();
        if (room == null)
            Debug.LogWarning("ArrowShooter: put this shooter inside a room (a child of the Locked Room).", this);

        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        Sprite idle = sr.sprite;

        while (true)
        {
            
            while (!SaadIsInMyRoom())
                yield return null;

            yield return new WaitForSeconds(startDelay);

            
            while (SaadIsInMyRoom())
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

                if (SaadIsInMyRoom()) 
                {
                    Instantiate(arrowPrefab, firePoint.position, Quaternion.identity, transform.parent);
                    AudioManager.Play("Arrow");
                }

                sr.sprite = idle;
                yield return new WaitForSeconds(interval);
            }
        }
    }

    bool SaadIsInMyRoom()
    {
        return room != null && MazeManager.Instance != null && MazeManager.Instance.CurrentRoom == room;
    }
}