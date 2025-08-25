using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RentACar.Application.Features.CQRS.Commands.AboutCommands
{
    public class RemoveAboutCommand
    {
        // Remove command only needs the ID of the entity to be removed. No needed other properties.
        public RemoveAboutCommand(int ıd)
        {
            Id = ıd;
        }

        public int Id { get; set; }
    }
}
