using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerItem : MonoBehaviour
{
    int itemType = -1;
    bool speedUpItemTimer = false;
    public GameObject projectile;
    public GameObject radius;
    float tempSpeed;
    public GameObject speedItemGameObject;
    public GameObject radiusItemGameObject;
    public GameObject projectileItemGameObject;
    GameObject instantiatedItem;
    bool hasItem = false;
    public GameObject placementGameObject;
    Placements placementScript;
    public GameObject player;
    GameObject showGameObject;
    GameObject objectInstance;

    void Start()
    {
        placementScript = placementGameObject.GetComponent<Placements>();
    }

    // Update is called once per frame
    void Update()
    {
        if(hasItem && Input.GetKeyDown("space"))
        {
            Destroy (objectInstance);
            UseItem();
            hasItem = false;
        }
    }

    void UseItem()
    {
        switch(itemType)
		{
		case 0:
			SpeedUpItem();
			break;
        case 1:
			ProjectileItem();
			break;
        case 2:
			RadiusItem();
			break;
        }
    }

    void SpeedUpItem()
    {
        StartCoroutine(SpeedUpItemTimer());
    }

    IEnumerator SpeedUpItemTimer()
    {
        while(!speedUpItemTimer)
        {
            speedUpItemTimer = true;
            player.GetComponent<PlayerMovement>().itemSpeed = 3f;
            yield return new WaitForSeconds(.5f);
        }
        player.GetComponent<PlayerMovement>().itemSpeed = 1f;
        speedUpItemTimer = false;
        StopCoroutine(SpeedUpItemTimer());
    }

    void ProjectileItem()
    {
        Shoot();
    }

    void Shoot()
    {
        // Where the projectile will be created
        Vector3 shotSpawn = player.transform.position + (player.transform.forward * 10f);
        
        // Creates 1 projectile at shotSpawn
        GameObject projectileInstance = Instantiate(projectile, shotSpawn, player.transform.rotation) as GameObject;
        Rigidbody projectileRig = projectileInstance.GetComponent<Rigidbody>();
        projectileRig.velocity = player.transform.forward * 100;
        Destroy (projectileInstance, 1.5f);
    }

    void RadiusItem()
    {
        RadiusItemShow();

        for(int i = 0; i < placementScript.racerListOrdered.Count; i++)
        {
            if(Vector3.Distance(player.transform.position, placementScript.racerListOrdered[i].Racer.transform.position) < 10f && this.gameObject != placementScript.racerListOrdered[i].Racer)
            {
                placementScript.racerListOrdered[i].Racer.SendMessage("RadiusHit");
            }
        }
    }

    void RadiusItemShow()
    {
        // Where the projectile will be created
        Vector3 radiusSpawn = new Vector3(transform.position.x, transform.position.y - 1.25f, transform.position.z);
        
        // Creates 1 projectile at shotSpawn
        GameObject radiusInstance = Instantiate(radius, radiusSpawn, transform.rotation, this.transform) as GameObject;
        Destroy (radiusInstance, 0.5f);
    }

    void ShowItem()
    {
        // Where the projectile will be created
        Vector3 objectSpawn = new Vector3(transform.position.x, transform.position.y + 1f, transform.position.z);

        switch(itemType)
		{
		case 0:
			showGameObject = speedItemGameObject;
			break;
        case 1:
			showGameObject = projectileItemGameObject;
			break;
        case 2:
			showGameObject = radiusItemGameObject;
			break;
        }
        
        // Creates 1 projectile at shotSpawn
        objectInstance = Instantiate(showGameObject, objectSpawn, showGameObject.transform.rotation, player.transform) as GameObject;
    }

    void RadiusHit()
    {
        player.GetComponent<PlayerMovement>().spinOutTimer = 1f;
    }

    void OnTriggerEnter(Collider col)
    {
        if(col.gameObject.tag == "Item" && !hasItem)
        {
            hasItem = true;
            itemType = Random.Range(0,3);
            ShowItem();
        }
        if(col.gameObject.tag == "Projectile")
        {
            player.GetComponent<PlayerMovement>().spinOutTimer = 1f;
        }
        if(col.gameObject.tag == "Enemy")
        {
            player.GetComponent<PlayerMovement>().spinOutTimer = 1f;
        }
    }
}
