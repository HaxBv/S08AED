using UnityEngine;
using System.Collections.Generic;
using Sirenix.OdinInspector;
[CreateAssetMenu(fileName = "DataBaseEntities", menuName = "Scriptable Objects/DataBaseEntity")]
public class DataBaseEntities : SerializedScriptableObject
{
    [FoldoutGroup("References"), PreviewField(150)]
    public GameObject entityPrefab;
    public Dictionary<Rarity, List<BaseEntityData>> dataBaseEntities = new();

    public BaseEntityData GetRandomEntity(Rarity rarity)
    {
        if(dataBaseEntities.TryGetValue(rarity, out List<BaseEntityData> entities))
        {
            return entities[Random.Range(0, entities.Count)];
        }
        else
        {
            throw new System.Exception("La Rareza Definida no Existe");
        }
    }

    public GameObject InstantiateEntity(Rarity rarity, Vector3 Position)
    {
        GameObject obj = Instantiate(entityPrefab);
        obj.GetComponent<Instantiate>().Set(GetRandomEntity(rarity));

        obj.transform.position = Position;

        return null;
    }
}
