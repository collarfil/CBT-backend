using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CBT.Models.DTO
{
    public class SidebarItemDto
    {
        public string Label { get; set; }
        public string Icon { get; set; }
        public string Route { get; set; }
        public List<SidebarItemDto> Children { get; set; }
    }

}
