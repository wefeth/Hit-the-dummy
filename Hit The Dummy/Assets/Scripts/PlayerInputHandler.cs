using UnityEngine;

public class PlayerInputHandler : MonoBehaviour
{
    private ICommand attackCommand;
    private ICommand dodgeCommand;

    private void Start()
    {
        PlayerCombat pCombat = GetComponent<PlayerCombat>();

        // encapsulates the attack logic inside the command
        attackCommand = new AttackCommand(pCombat);
        dodgeCommand = new DodgeCommand(pCombat);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Mouse0))
        {
            attackCommand.Execute();
        }

        if (Input.GetKeyDown(KeyCode.LeftShift))
        {
            dodgeCommand.Execute();
        }
    }
}
