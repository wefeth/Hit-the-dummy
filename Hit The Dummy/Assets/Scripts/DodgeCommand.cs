using UnityEngine;

public class DodgeCommand : ICommand
{
    private PlayerCombat _player;

    public DodgeCommand(PlayerCombat player)
    {
        _player = player;
    }

    public void Execute()
    {
        _player.Dodge();
    }
}
