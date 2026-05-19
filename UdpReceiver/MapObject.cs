using System;
using System.Collections.Generic;
using System.Text;

namespace UdpReceiver
{
    public class MapObject
    {
        public int Id { get; set; }

        public double Lat { get; set; }

        public double Lon { get; set; }

        public string Name { get; set; }

        public float Distance { get; set; }

        public float Altitude { get; set; }

        public int Speed { get; set; }
    }
}
