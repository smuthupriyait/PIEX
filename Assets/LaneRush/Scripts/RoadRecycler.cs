using UnityEngine;

// Makes the road feel endless: when a road piece, building or tree is behind the car,
// it jumps forward to the end of the road again.
public class RoadRecycler : MonoBehaviour
{
    public Transform car;                 // the player's car
    public Transform[] groups;            // CityRoad, Sidewalks, Buildings, Props
    public float loopLength = 210f;       // total road length (14 pieces x 15)
    public float behindDistance = 30f;    // how far behind the car before a piece moves

    void Update()
    {
        foreach (Transform group in groups)
        {
            foreach (Transform piece in group)
            {
                if (piece.position.z < car.position.z - behindDistance)
                {
                    piece.position += Vector3.forward * loopLength;
                }
            }
        }
    }
}
