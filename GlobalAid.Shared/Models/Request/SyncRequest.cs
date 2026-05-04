using System;
using System.Collections.Generic;

namespace GlobalAid.Shared.Models.Request
{
    public class SyncIdsRequest
    {
        public List<Guid> IdsUsuarios { get; set; } = new List<Guid>();
        public List<Guid> IdsRolesUsuarios { get; set; } = new List<Guid>();
        public List<Guid> IdsDesastres { get; set; } = new List<Guid>();
        public List<Guid> IdsVictimas { get; set; } = new List<Guid>();
        public List<Guid> IdsBitacora { get; set; } = new List<Guid>();
    }
}