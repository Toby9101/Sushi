using System.Collections.Generic;
using UnityEngine;

public class SushiRotationManager : MonoBehaviour
{
    [Header("ŽõŽi‚ð‰ñ‚·")]
    [SerializeField] private Transform sushiParent;
    [SerializeField] private float rotationSpeed = 1.0f;

    private List<Transform> sushiTransform = new List<Transform>();
    private Vector3 sushiVec;
    void Start()
    {
        sushiVec.y = rotationSpeed;

        for(int i = 0; i < sushiParent.childCount; i++)
        {
            sushiTransform.Add(sushiParent.GetChild(i));
        }
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if(sushiTransform.Count > 0)
        {
            for(int i = 0; i < sushiTransform.Count; i++)
            {
                if(sushiTransform[i] == null)
                {
                    //ƒvƒŒƒCƒ„[‚ª‚à‚µŽõŽi‚ð‚Æ‚Á‚Ä‚¢‚½‚çList‚©‚çíœ‚µ‚ÄŽŸ‚Ìƒ‹[ƒv‚Ö
                    sushiTransform.RemoveAt(i);
                    continue;
                }
                //ŽõŽi‚ð‰ñ“]‚³‚¹‚é
                sushiTransform[i].Rotate(sushiVec);
            }
        }
    }
}
