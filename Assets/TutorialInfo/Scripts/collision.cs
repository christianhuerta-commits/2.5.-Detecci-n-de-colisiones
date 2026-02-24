using UnityEngine;

public class CollisionManager : MonoBehaviour 
{
   
    public void OnCollisionEnter2D(Collision2D coll) 
    {
        
        Debug.Log("¡Detección con sólido! Toco a: " + coll.gameObject.name);
    }
}