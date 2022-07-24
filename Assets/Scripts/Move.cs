using UnityEngine;
using System.Collections;
public class Move : MonoBehaviour {
public GameObject player;
public int speedRotation = 3;
public int sp = 5;
public AnimationClip anima;
private int speed=1;
public int jumpSpeed = 50;

void Start () { 
  player = (GameObject)this.gameObject; 
  //animation.AddClip(anima, "animCube");
  }
  void Update(){
if (Input.GetKey("left shift")){speed = sp*2;}
else speed=sp; 
if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.LeftArrow)) 
  { 
  player.transform.position += player.transform.forward * speed * Time.deltaTime; 
  //animation.CrossFade("animCube");
  } 
if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.RightArrow)) 
  { 
  player.transform.position -= player.transform.forward * speed * Time.deltaTime; 
  } 
if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.DownArrow)) 
  {
            player.transform.position -= player.transform.right * speed * Time.deltaTime;
            //player.transform.Rotate(Vector3.down * speedRotation); 
  } 
  if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.UpArrow)) 
  {
            player.transform.position += player.transform.right * speed * Time.deltaTime;
            //player.transform.Rotate(Vector3.up * speedRotation); 
  } 
if (Input.GetKeyDown(KeyCode.Space)) 
  { 
  player.transform.position += player.transform.up * jumpSpeed * Time.deltaTime; 
  } 
 }
}