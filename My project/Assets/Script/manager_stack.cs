using UnityEngine;

using UnityEngine;
using System.Collections.Generic;

public class manager_stack : MonoBehaviour
{
    public Stack<int> score = new Stack<int>();
    void Start()
    {
        score.Push(0);
        score.Push(10);
        score.Push(50);
        score.Push(100);
        score.Push(1000);

        for(int i = 0; i < score.Count; i++)
        {
            Debug.Log("score = " +score.Pop());
        }
        print("Peek = " + score.Peek());

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
