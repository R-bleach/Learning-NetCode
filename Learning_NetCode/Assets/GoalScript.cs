using Unity.VisualScripting;
using UnityEngine;

public class GoalScript : MonoBehaviour
{
    [SerializeField]
    UIManager manager;
    [SerializeField]
    private int goalNumb;

    private void OnTriggerEnter(Collider other)
    {
        if (other.transform.tag == "Ball")
        {
            if (goalNumb == 1)
            {
                manager.score1.Value += 1;
            }
            else { manager.score2.Value += 1; }
            other.transform.position = new Vector3(0,2,0);
            manager.TrackScore();
        }
    }
}
