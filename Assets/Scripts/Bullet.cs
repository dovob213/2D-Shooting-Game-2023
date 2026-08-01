using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float destroyDelay = 5f; // 인스턴스가 만들어지자마자 기본 삭제 시간

    private void Start()
    {
        Invoke("DestroyObject", destroyDelay);
    }

    private void DestroyObject()
    {
        Destroy(gameObject);
    }

    public int dmg;

    void OnTriggerEnter2D(Collider2D collision) {
        if(collision.gameObject.tag == "BorderBullet"){
            Destroy(gameObject);
        }
        if(collision.gameObject.tag == "Border"){
            Destroy(gameObject);
        }
    }
}
