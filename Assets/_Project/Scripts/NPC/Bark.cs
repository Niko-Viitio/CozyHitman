using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace NPC
{
    public class Bark : MonoBehaviour
    {
        [SerializeField] private TMP_Text label;
        [SerializeField] private float aliveTime;
        [SerializeField] private Vector3 constantSpeed;
        
        void Awake()
        {
            //if (label != null) label.text = "jjpok\npo[p\nojpo\njpo";
            //Debug.Log("Reset label");
        }

        public void SetText(string text)
        {
            if (label != null) label.text = text;
            Debug.Log("Set text "+text);
        }

        void Update()
        {
            transform.position += constantSpeed * Time.deltaTime;
            aliveTime -= Time.deltaTime;
            if (aliveTime <= 0)
            {
                Destroy(gameObject);
            }
        }
    }
}