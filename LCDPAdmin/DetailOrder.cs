using Google.Cloud.Firestore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LCDPAdmin
{
    [FirestoreData]
    public class DetailOrder
    {
        [FirestoreProperty]
        public string id_product { get; set; }
        [FirestoreProperty]
        public string order_id { get; set; }
        [FirestoreProperty]


        public int quantity_product { get; set; }
        [FirestoreProperty]
        public string Order_number { get; set; }
        public string Order_price { get; set; }
      
        public Orders Order { get; set; }

    }
}
