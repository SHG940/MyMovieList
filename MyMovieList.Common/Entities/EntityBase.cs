using System;
using System.Collections.Generic;
using System.Text;

namespace MyMovieList.Common.Entities {
    public class EntityBase : IEntity {
        public Guid? Id { get; set; }
    }
}
