using UnityEngine;

public class AttackCommand : ICommand
{
    private PlayerCombat _player;

    public AttackCommand(PlayerCombat player)
    {
        _player = player;
    }

    public void Execute()
    {
        _player.Attack();
    }
}
