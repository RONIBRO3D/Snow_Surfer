using UnityEngine;

public class playerparticalscripts : MonoBehaviour
{
    [SerializeField] ParticleSystem dinosuarpartical;

   
    void OnCollisionEnter2D(Collision2D collision)
    {
        int outdexlayer = LayerMask.NameToLayer("floor");

        if (collision.gameObject.layer == outdexlayer)
        {
            dinosuarpartical.Play();
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        int outdexlayer = LayerMask.NameToLayer("floor");

        if (collision.gameObject.layer == outdexlayer)
        {
            dinosuarpartical.Stop();
        }
    }

}
