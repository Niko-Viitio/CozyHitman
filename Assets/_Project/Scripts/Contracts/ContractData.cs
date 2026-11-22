using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "ContractData", menuName = "ScriptableObjects/ContractData")]
public class ContractData : ScriptableObject
{
    public string targetName;
    public RawImage photo;
    public List<TraitData> traits;
    //If traits should themselves add functionality.
    //public List<TraitData> traits
    [TextArea] public string hintText;
    public float baseFee;
    public float bonus;
   
}
