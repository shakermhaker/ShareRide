using ShareRide.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShareRide.Domain.Entities
{
    public class RideApp : BaseEntity<int>
    {
        public string Name { get; private set; } = default!;

        private RideApp() { }

        public RideApp(string name)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(name);
            Name = name.Trim();
        }
    }
}
