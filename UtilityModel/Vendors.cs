using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Utility.Model
{
    public class Vendors
    {
        protected List<Vendor> _vendors = new List<Vendor>();


        public Vendors()
        {
            LoadVendors();
        }

        protected List<Vendors> LoadVendors()
        {
            //!TODO:
            return new List<Vendors>();
        }

        public Vendor? Find(string name)
        {
            //!TODO:
            return null;
        }
    }
}
