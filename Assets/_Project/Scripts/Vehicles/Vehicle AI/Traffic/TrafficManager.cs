using UnityEngine;

namespace Vehicles
{
     /// <summary>
     /// 
     /// </summary>


    public class TrafficManager : MonoSingleton<TrafficManager>
    {
        [SerializeField] private GameObject[] Vehicles;
        [SerializeField] private GameObject[] WayPoints;
        [SerializeField] private Vector3 TrafficDirection;

        [SerializeField] private float TrafficSpeed;
    }

}
