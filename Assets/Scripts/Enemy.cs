using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using System;

public class Enemy : MonoBehaviour
{
    public NavMeshAgent agent;
    [SerializeField] float attackingShootCooldown;
    [SerializeField] float chasingShootCooldown;

    private bool canAttack = true;
    public int health = 2;
    [SerializeField] float chasingRange;
    [SerializeField] float attackingRange;
    public GameObject bullet;
    public float bulletSpeed;

    private Transform player;
    public GameObject texture;
    public GameObject head;
    [SerializeField] GameManager gameManager;
    void Awake(){
        player = GameObject.Find("Player").transform;
        agent = GetComponent<NavMeshAgent>();
    }

    void Update(){
        float distanceFromPlayer = Vector3.Distance(player.position, gameObject.transform.position);
        // Check distance, then raycast from the enemy to the player.
        // If the raycast hits something that's not the player, 
        // then the enemy can't see the player.
        transform.LookAt(player.position + new Vector3(0, 0.75f, 0));
        texture.transform.rotation = Quaternion.Euler(90, transform.eulerAngles.y, 0);
        if (distanceFromPlayer > chasingRange) {
            return;
        } else if (distanceFromPlayer <= attackingRange) {
            Attacking();
        } else if (distanceFromPlayer <= chasingRange) {
            Chasing();
        }

    }

    // void Idle(){
    // }
    void Chasing(){
        agent.SetDestination(player.position);
        if (canAttack) {
            canAttack = false;
            Shoot();
            Invoke("BulletCooldown", chasingShootCooldown);
        }
    }
    void Attacking(){
        agent.SetDestination(transform.position);
        if (canAttack) {
            canAttack = false;
            Shoot();
            Invoke("BulletCooldown", attackingShootCooldown);
        }
    }

    void Shoot() {
        GameObject currentBullet = Instantiate(bullet, transform.position + (transform.forward * 2), transform.rotation);
        currentBullet.GetComponent<Rigidbody>().AddForce(transform.forward * bulletSpeed);
    }

    void BulletCooldown(){
        canAttack = true;
    }

    public void Damage(int damage){
        health -= damage;
        if (health <= 0) {
            gameManager.kills += 1;
        }
    }
}