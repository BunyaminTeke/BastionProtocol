using System;
using System.Collections.Generic;
using UnityEngine;

public class WeaponController : MonoBehaviour
{
    [SerializeField] private List<Weapon> weapons = new List<Weapon>();

    private int currentWeaponIndex;

    public event Action<Weapon> OnWeaponChanged;
    public Weapon CurrentWeapon => weapons[currentWeaponIndex];

    void Start()
    {
        currentWeaponIndex = 0;
        for (int i = 0; i < weapons.Count; i++)
        {
            weapons[i].gameObject.SetActive(i == currentWeaponIndex);
        }

        OnWeaponChanged?.Invoke(CurrentWeapon);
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

    public void RefillAmmo()
    {
        weapons[0].AddAmmo(60);
        weapons[1].AddAmmo(80);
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
        OnWeaponChanged?.Invoke(CurrentWeapon);
    }

}