using UnityEngine;

public class AlternarCelular : MonoBehaviour
{
    public GameObject painelCelular;

    void Start()
    {
        if (painelCelular != null)
        {
            painelCelular.SetActive(false);
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.M))
        {
            if (painelCelular != null)
            {
                bool abrir = !painelCelular.activeSelf;
                painelCelular.SetActive(abrir);

                Cursor.visible = abrir;
                Cursor.lockState = abrir ? CursorLockMode.None : CursorLockMode.Locked;
            }
        }
    }
}