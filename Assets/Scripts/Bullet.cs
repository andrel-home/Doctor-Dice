using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        Invoke("DestroyBullet", 4f);
    }

    // Update is called once per frame
    private void OnTriggerEnter(Collider other) {
        if (other.transform.gameObject.tag == "Enemy" || other.transform.gameObject.tag == "Bullet") return;
        else if (other.transform.gameObject.tag == "Player"){
            other.transform.gameObject.GetComponent<Player>().TakeDamage(1);
        }
        DestroyBullet();
    }
    void DestroyBullet(){
        Destroy(gameObject);
    }
}
