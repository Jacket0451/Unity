using UnityEngine;

public class Shoot : MonoBehaviour
{
    [SerializeField] private GameObject BulletPrefab;
    [SerializeField] public Transform muzzle;

    [SerializeField] private float bulletForce;

    public float shootKeyPressed;

    private void Update()
    {
        if (shootKeyPressed != 0)
            shoot();
    }



    private void shoot()
    {
      GameObject bullet = Instantiate(BulletPrefab, muzzle.position,Quaternion.identity);
        bullet.GetComponent<Rigidbody>().AddForce(muzzle.forward * bulletForce);

    }
}
