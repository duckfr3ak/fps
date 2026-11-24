using UnityEngine;

public class enemyattack : MonoBehaviour
{
    PlayerHealth target;

    [SerializeField] float damage = 40f;

    void Start()
    {
        target = FindAnyObjectByType<PlayerHealth>();
    }



    public void AttackHitEvent ()

    {
        if(target == null)
        {
            return;
        }

        //print("oof");

        target.TakeDamage(damage);
    }
}
