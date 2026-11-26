using MauiApp3.Data;
using MauiApp3.Model;

namespace MauiApp3.Commands
{
    public class EditPlayerCommandHandler(PlayerRepository playerRepository)
    {
        public bool Handle(EditPlayerCommand command)
        {
            Player? player = playerRepository.FindById(command.Id);
            if (player is null)
            {
                return false;
            }

            player.Name = command.Name;
            player.Level = command.Level;
            return true;
        }
    }
}