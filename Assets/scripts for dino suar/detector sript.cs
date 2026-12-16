using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
public class detectorsript : MonoBehaviour
{
    [SerializeField] float restarttime = 1f;
    [SerializeField] ParticleSystem detectorparticals;

    dinosuarscript playercontroller;


    private void Start()
    {
        playercontroller = FindFirstObjectByType<dinosuarscript>();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        
        int outdexlayer = LayerMask.NameToLayer("floor");

        if (collision.gameObject.layer == outdexlayer)
        {
            playercontroller.disableplayer();
            detectorparticals.Play();
            Invoke("RestartTime", restarttime);
        }
        
    }

    void RestartTime()
    {
        SceneManager.LoadScene(0);
    }
}
