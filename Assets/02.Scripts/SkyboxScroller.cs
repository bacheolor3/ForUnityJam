using UnityEngine;

public class SkyboxScroller : MonoBehaviour
{
    [SerializeField] private float rotateSpeed = 1f;
    [SerializeField] private Material skyboxMaterial;

    private void Update()
    {
        if(skyboxMaterial != null)
        {
            float rotation = Time.time * rotateSpeed;
            skyboxMaterial.SetFloat("_Rotation", rotation);
        }
    }
}
