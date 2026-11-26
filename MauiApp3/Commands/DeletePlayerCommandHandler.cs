using MauiApp3.Data;
using MauiApp3.Model;

namespace MauiApp3.Commands
{
    public class DeletePlayerCommandHandler(PlayerRepository playerRepository)
    {
        public bool Handle(DeletePlayerCommand command)
        {
            Player? player = playerRepository.FindById(command.Id);
            return player is not null && playerRepository.Players.Remove(player);
        }
    }
}