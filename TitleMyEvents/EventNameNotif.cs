using System;
using Microsoft.Xna.Framework;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewModdingAPI.Utilities;
using StardewValley;

namespace TitleMyEvents
{

	internal sealed class ModEntry : Mod
	{
		public override void Entry(IModHelper helper)
		{
			Event.RegisterCommand("notifyEventName", notifyEventName);
		}
		private void notifyEventName(Event @event, string[] args, EventContext context)
		{
		
			throw new NotImplementedException();
		}
	}
}