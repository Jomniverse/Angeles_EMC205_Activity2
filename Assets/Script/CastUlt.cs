using UnityEngine;

public class CastUlt : MonoBehaviour
{
    public LambsRespite castUlt;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            Instantiate(castUlt, transform.position, Quaternion.identity);
        }
    }
}