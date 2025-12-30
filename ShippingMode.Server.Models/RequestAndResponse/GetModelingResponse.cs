using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ShippingMode.Server.Models
{
    public class GetModelingResponse: GeneralResponse
    {
        public string Boxcpn { get; set; }
        public string Modeling { get; set; }

        public bool FireLabel { get; set; }

        public bool PositiveRotation { get; set; }

        public double ModelingLength { get; set; }

        public double ModelingWidth { get; set; }

        public double ModelingHeight { get; set; }

        public List<ModelingInterfaceCommunicationDerivedData> ModelingLableList { get; set; }
    }
}
