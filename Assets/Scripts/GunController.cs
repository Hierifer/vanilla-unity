using UnityEngine;

public class GunController : MonoBehaviour
{
    public float damage = 10f;
    public float range = 100f;
    public Camera tpsCamera; // 引用主相机
    public ParticleSystem muzzleFlash;
    public GameObject impactEffect;
    public LayerMask ignoreLayer; // 射击时忽略的层（例如玩家自己）

    void Update()
    {
        if (Input.GetButtonDown("Fire1"))
        {
            Shoot();
        }
    }

    void Shoot()
    {
        if (muzzleFlash != null)
            muzzleFlash.Play();

        RaycastHit hit;
        // 从相机中心发射射线，注意加上 layerMask
        // ~ignoreLayer 表示除了 ignoreLayer 以外的所有层
        if (Physics.Raycast(tpsCamera.transform.position, tpsCamera.transform.forward, out hit, range, ~ignoreLayer))
        {
            Debug.Log("Hit: " + hit.transform.name);

            Health target = hit.transform.GetComponent<Health>();
            if (target != null)
            {
                target.TakeDamage(damage);
            }

            if (impactEffect != null)
            {
                GameObject impactGO = Instantiate(impactEffect, hit.point, Quaternion.LookRotation(hit.normal));
                Destroy(impactGO, 2f);
            }
        }
    }
}
