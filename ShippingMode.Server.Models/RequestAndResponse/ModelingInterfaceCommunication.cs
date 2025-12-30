using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ShippingMode.Server.Models
{
    public class ModelingInterfaceCommunication
    {
        public string Modeling { get; set; }

        public bool FireLabel { get; set; }

        public bool PositiveRotation { get; set; }

        public bool ShippingMark { get; set; }

        public bool The9SLable { get; set; }

        public bool ShippingLabe { get; set; }

        public double ModelingLength { get; set; }

        public double ModelingWidth { get; set; }

        public double ModelingHeight { get; set; }

        public List<ModelingInterfaceCommunicationDerivedData> ModelingLableList { get; set; }
    }
}
