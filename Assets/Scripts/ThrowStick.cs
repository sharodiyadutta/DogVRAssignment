using UnityEngine;

public class StickThrower : MonoBehaviour
{
    public Rigidbody rb;

    public void ThrowStick()
    {
        rb.velocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        // Throw the stick forward from the player’s viewpoint
        rb.AddForce(Camera.main.transform.forward * 10f, ForceMode.Impulse);
    }
}
