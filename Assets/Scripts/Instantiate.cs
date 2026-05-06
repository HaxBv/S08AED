using Sirenix.OdinInspector;
using UnityEngine;

public class Instantiate : MonoBehaviour
{
    public DataBaseEntities dataBaseEntities;

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    [Button]
    public BaseEntityData Set(BaseEntityData entity)
    {
        //dataBaseEntities.GetRandomEntity()
        return entity; 
    }
}
