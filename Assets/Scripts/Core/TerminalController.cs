using UnityEngine;

// Asegúrate de que IInteractable ya exista en tu proyecto:
// public interface IInteractable { void Interact(); }

public class TerminalController : MonoBehaviour, IInteractable
{
    // Haz público para arrastrar la Point Light desde el Inspector
    public Light terminalLight;

    // Lleva la cuenta del estado (true = activo = verde)
    private bool _isActive = false;

    // Método requerido por IInteractable
   public void Interact()
{
    // Alternar estado
    _isActive = !_isActive;

    Debug.Log("Valor de _isActive ahora es: " + _isActive);

    if (terminalLight == null)
    {
        Debug.LogWarning("TerminalController: terminalLight no está asignada.");
        return;
    }

    // Cambiar color
    terminalLight.color = _isActive ? Color.green : Color.red;
    terminalLight.intensity = 15f; // para que se note más

    Debug.Log($"Estado del sistema: {(_isActive ? "Activo" : "Inactivo")}");
}


    // Opcional: en Start definimos color inicial según _isActive
    private void Start()
    {
        if (terminalLight != null)
            terminalLight.color = _isActive ? Color.green : Color.red;
    }



}
