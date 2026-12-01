using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment1_oop_Roote
{  

	
    public struct Shipment
    {
        #region Part01 Q2.a&b
        // public string
        //    destination; public
        //    double weight; public
        //    decimal Deliveryfee;

        //the design shold be like this to make the code more readable and clear like this:
        public string destination;
        public double weight;
        public decimal Deliveryfee;
        #endregion
        // Part01 Q2.b:b) How can private fields and public properties improve this design? 

        // Private fields protect data from direct access, while public properties provide controlled access and validation
    }


}
