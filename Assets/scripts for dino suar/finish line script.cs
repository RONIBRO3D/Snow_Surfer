using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class finishlinescript : MonoBehaviour
{
    [SerializeField] float Reloadetime = 1f;
    [SerializeField] ParticleSystem finishpartical;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        int Layerindex = LayerMask.NameToLayer("player");

        if (collision.gameObject.layer == Layerindex)
        {
            finishpartical.Play();
            Invoke("ReLodescene", Reloadetime);
            
        }

    }

    void ReLodescene()
    {
        SceneManager.LoadScene(0);
    }

}
