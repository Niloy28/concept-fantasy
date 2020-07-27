using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using OdinSerializer;

public class Test : SerializedMonoBehaviour
{
    public Dictionary<int, int> test;

    protected override void OnAfterDeserialize()
    {
        test = new Dictionary<int, int>();
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
