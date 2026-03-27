using System;
using CommandSystem;
using Exiled.API.Features;
using UnityEngine;

namespace ExiledTest.Commands
{
    [CommandHandler(typeof(RemoteAdminCommandHandler))]
    public class LookAtMeCommand : ICommand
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

            npc.LookAtPoint(Player.Get(sender).Position, 0.5f);
            
            response = "Shot";
            return true;
        }

        public string Command { get; } = "LookAtMe";
        public string[] Aliases { get; } = [];
        public string Description { get; } = "";
    }
}