// using System.Collections;
// using System.Collections.Generic;
// // using UnityEditor.Experimental.GraphView;
// using UnityEngine;

// public class NPC_Patrol : MonoBehaviour
// {
//     [SerializeField] float speed = 2f;
//     [SerializeField] float pauseDuration = 1.5f;
//     public Vector2[] patrolPoints;
//     private Vector2 target;
//     private Rigidbody2D rb;
//     private Animator anim;
//     private int currentPatrolIndex;
//     private bool isPaused;
//     // Start is called before the first frame update
//     void Start()
//     {
//         rb = GetComponent<Rigidbody2D>();
//         anim = GetComponentInChildren<Animator>();
//         StartCoroutine(SetPatrolPoint());
//     }

//     // Update is called once per frame
//     void Update()
//     {
//         if (isPaused)
//         {
//             rb.velocity = Vector2.zero;
//             return;
//         }
//         Vector2 direction = ((Vector3)target - transform.position).normalized;
//         if (direction.x < 0 && transform.localScale.x > 0 || direction.x > 0 && transform.localScale.x < 0) 
//             transform.localScale = new Vector3(transform.localScale.x * -1, transform.localScale.y, transform.localScale.z);

//         rb.velocity = direction * speed;
//         if (Vector2.Distance(transform.position, target) < 0.1f)
//             StartCoroutine(SetPatrolPoint());
//     }

//     IEnumerator SetPatrolPoint()
//     {
//         isPaused = true;
//         anim.Play("Idle");

//         yield return new WaitForSeconds(pauseDuration);
//         currentPatrolIndex += 1;
//         if (currentPatrolIndex >= patrolPoints.Length) currentPatrolIndex = 0;
//         target = patrolPoints[currentPatrolIndex];

//         isPaused = false;
//         anim.Play("Walk");
//     }
// }
