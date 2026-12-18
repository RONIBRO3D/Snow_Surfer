using UnityEngine;

public class powerupmanager : MonoBehaviour
{
    [SerializeField] powerups Powerup;


    dinosuarscript dinosuar;
    SpriteRenderer spriteRenderer;
    float timeleft;

    void Start()
    {
        dinosuar = FindFirstObjectByType<dinosuarscript>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        timeleft = Powerup.GetTimevalue();
    }


    void Update()
    {
        countdown();
    }


    void countdown()
    {
        if (spriteRenderer.enabled == false)
        {
            if (timeleft > 0)
            {
                timeleft -= Time.deltaTime;

                if (timeleft <= 0)
                {
                    dinosuar.deactivatepowerups(Powerup);
                }
            }
        }
    }




    void OnTriggerEnter2D(Collider2D collision)
    {
        int indexlayer = LayerMask.NameToLayer("player");

        if (collision.gameObject.layer == indexlayer && spriteRenderer.enabled)
        {
            spriteRenderer.enabled = false;
            dinosuar.activatepowerups(Powerup);
           
        }
    }
}
