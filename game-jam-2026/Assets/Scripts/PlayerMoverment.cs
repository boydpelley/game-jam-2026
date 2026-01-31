using UnityEngine;

public class PlayerMoverment : MonoBehaviour {
    // Have option for speed change for stealth mode
    public float speed = 5f;

    void Update() {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        // Move the player based on input
        Vector3 movement = new Vector3(horizontal, 0, vertical) * speed * Time.deltaTime;
        transform.Translate(movement, Space.World);
    }
}
