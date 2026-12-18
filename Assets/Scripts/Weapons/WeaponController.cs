using System.Collections.Generic;
using UnityEngine;

public class WeaponController : MonoBehaviour
{
    [SerializeField] private List<Weapon> weapons = new List<Weapon>();

    private int currentWeaponIndex;

    void Start()
    {
        currentWeaponIndex = 0;

        for (int i = 0; i < weapons.Count; i++)
        {
            weapons[i].gameObject.SetActive(i == currentWeaponIndex);
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            SwitchWeapon(0);
        }
        else if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            SwitchWeapon(1);
        }
    }


    void SwitchWeapon(int index)
    {
        if (index < 0 || index >= weapons.Count)
            return;

        if (currentWeaponIndex == index)
            return;

        weapons[currentWeaponIndex].gameObject.SetActive(false);
        weapons[index].gameObject.SetActive(true);

        currentWeaponIndex = index;
    }

}