using UnityEngine;

public class MeshFix : MonoBehaviour
{
    void Start()
    {
        // Pega o MeshFilter do objeto
        MeshFilter meshFilter = GetComponent<MeshFilter>();

        // Cria uma cópia do mesh original
        Mesh meshCopia = Instantiate(meshFilter.sharedMesh);

        // Substitui o mesh original pela cópia
        meshFilter.mesh = meshCopia;

        // Agora você pode acessar vértices, normais, etc.
        Vector3[] vertices = meshCopia.vertices;
        Debug.Log("Mesh legível, vértices: " + vertices.Length);
    }
}
