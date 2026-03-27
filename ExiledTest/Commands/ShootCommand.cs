using System;
using CommandSystem;
using Exiled.API.Features;
namespace ExiledTest.Commands
{
    [CommandHandler(typeof(RemoteAdminCommandHandler))]
    public class ShootCommand : ICommand
    {
        public bool Execute(ArraySegment<string> arguments, ICommandSender sender, out string response)
        {
            if (arguments.Count < 1)
            {
                response = "First argument must be player";
                return false;
            }
            
            var player = Player.Get(arguments.At(0));

            if (player is not Npc npc)
            {
                response = "Player must be Npc";
                return false;
            }

            npc.Reload(false);
            npc.Shoot(false);
            
            response = "Shot";
            return true;
        }

        public string Command { get; } = "ShootNpc";
        public string[] Aliases { get; } = [];
        public string Description { get; } = "";
    }
}