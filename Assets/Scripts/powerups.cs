using UnityEngine;

[CreateAssetMenu(fileName = "powerups", menuName = "powerups")]
public class powerups : ScriptableObject
{
    [SerializeField] string poweruptype;
    [SerializeField] float valuechange;
    [SerializeField] float timevalue;



    public string GetPowerupType()
    {
        return poweruptype;
    }

    public float GetValuechange()
    {
        return valuechange;
    }

    public float GetTimevalue()
    {
        return timevalue;
    }

}
