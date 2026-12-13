using UnityEngine;

// Orienta un letrero 3D hacia la cámara principal en todo momento.
public class MirarCamara : MonoBehaviour
{
    Transform camara;

    void Start()
    {
        if (Camera.main != null)
        {
            camara = Camera.main.transform;
        }
    }

    void LateUpdate()
    {
        if (camara == null)
        {
            if (Camera.main != null)
            {
                camara = Camera.main.transform;
            }
            return;
        }

        Vector3 dir = transform.position - camara.position;
        dir.y = 0f;
        if (dir.sqrMagnitude > 0.001f)
        {
            transform.rotation = Quaternion.LookRotation(dir);
        }
    }
}
