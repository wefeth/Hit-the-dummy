using UnityEngine;

public class PlayerInputHandler : MonoBehaviour
{
    private ICommand attackCommand;

    private void Start()
    {
        PlayerCombat pCombat = GetComponent<PlayerCombat>();

        // encapsulates the attack logic inside the command
        attackCommand = new AttackCommand(pCombat);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Mouse0))
        {
            attackCommand.Execute();
        }
    }
}
