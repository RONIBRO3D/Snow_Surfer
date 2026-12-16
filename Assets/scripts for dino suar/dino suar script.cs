using UnityEngine;
using UnityEngine.InputSystem;
public class dinosuarscript : MonoBehaviour
{
    [SerializeField] float torqueamount = 1f;
    [SerializeField] float BoostSpeed = 20f;
    [SerializeField] float BaseSpeed = 15f;
    [SerializeField] ParticleSystem boostparticle;
    [SerializeField] scoremanager Scoremanager;


    InputAction moveAction;
    Rigidbody2D myRigidbody2D;
    SurfaceEffector2D surfaceEffector;
    

    Vector2 moveVactor;
    bool playercancontrol = true;
    float previusRotation;
    float totalRotation;
    int activepowerupcount;

    void Start()
    {
        moveAction = InputSystem.actions.FindAction("Move");
       myRigidbody2D = GetComponent<Rigidbody2D>();
        surfaceEffector = FindFirstObjectByType<SurfaceEffector2D>();
    }

    void Update()
    {
        if (playercancontrol)
        {
            RotatePlayer();
            BoostPlayer();
            calculateflips();
        }
         

    }

    void RotatePlayer()
    {
       
        moveVactor = moveAction.ReadValue<Vector2>();

        if (moveVactor.x < 0)
        {
            myRigidbody2D.AddTorque(torqueamount);
        }

        else if (moveVactor.x > 0)
        {
            myRigidbody2D.AddTorque(-torqueamount);
        }
    }

    void BoostPlayer()
    {
        if (moveVactor.y > 0)
        {
            surfaceEffector.speed = BoostSpeed;
        }

        else 
        {
            surfaceEffector.speed = BaseSpeed;
        }
    }

    void calculateflips()
    {
        float currentrotation = transform.rotation.eulerAngles.z;

        totalRotation += Mathf.DeltaAngle(previusRotation, currentrotation);

        if (totalRotation > 340 || totalRotation < -340)
        {
            totalRotation = 0;
            Scoremanager.addscore(100);
        }

        
    
        previusRotation = currentrotation;
    }

  public void disableplayer()
  {
        playercancontrol = false;
  }

    public void activatepowerups(powerups power)
    {
        boostparticle.Play();
        activepowerupcount += 1;

        if (power.GetPowerupType() == "speed")
        {
            BaseSpeed += power.GetValuechange();
            BoostSpeed += power.GetValuechange();
        }

        if (power.GetPowerupType() == "torque")
        {

            torqueamount += power.GetValuechange();

        }
    }

    public void deactivatepowerups(powerups power)
    {
        activepowerupcount -= 1;

        if (activepowerupcount == 0)
        {
            boostparticle.Stop();
        }

        if (power.GetPowerupType() == "speed")
        {
            BaseSpeed -= power.GetValuechange();
            BoostSpeed -= power.GetValuechange();
        }

        if (power.GetPowerupType() == "torque")
        {

            torqueamount -= power.GetValuechange();

        }
    }
}
