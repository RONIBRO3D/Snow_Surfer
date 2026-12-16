using UnityEngine;

public class charselectmanager : MonoBehaviour
{
    [SerializeField] GameObject scorecanvas;
    [SerializeField] GameObject dinosuarsprite;
    [SerializeField] GameObject frogsprite;

    void Start()
    {
        Time.timeScale = 0;
    }

    void Beagingame()
    {
        Time.timeScale = 1;
        scorecanvas.SetActive(true);
        gameObject.SetActive(false);
    }

    public void choosedino()
    {
        dinosuarsprite.SetActive(true);
        Beagingame();
    }

    public void choosefrog()
    {
        frogsprite.SetActive(true);
        Beagingame();
    }
}
