using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.InputSystem;

//Static object Player with references to all components of the player
public class Player : MonoBehaviour
{
    [HideInInspector] public static Player instance;
    
    [TitleGroup("References"),ShowInInspector] public PlayerInput PlayerInput { private set; get; }
    [TitleGroup("References")] public DefaultInputActions.PlayerActions playerActions;

    private void Awake()
    {
        if (instance == null) instance = this;

        PlayerInput = new PlayerInput();
    }
}
