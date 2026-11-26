using MauiApp3.Model;


namespace MauiApp3.Data
{
    public class PlayerRepository
    {
        private int _lastPlayerId;

        public PlayerRepository()
        {
            _lastPlayerId = Players.Max(player => player.Id);
        }

        public int NextId() => ++_lastPlayerId;

        public Player? FindById(int id) => Players.FirstOrDefault(player => player.Id == id);

        public List<Player> Players { get; } = new()
        {
            new Player
            {
                Id = 1,
                Name = "test",
                Level = 1500,
            },
            new Player
            {
                Id = 31,
                Name = "noname",
                Level = 4021
            }
        };
    }
}
