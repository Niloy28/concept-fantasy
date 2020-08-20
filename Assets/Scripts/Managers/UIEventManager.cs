using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIEventManager : MonoBehaviour
{
    public static event EventHandler<Character> OnStatusMenuOpened;

    private void Update()
    {
        OnStatusMenuOpened?.Invoke(this, new Character());
    }
}
