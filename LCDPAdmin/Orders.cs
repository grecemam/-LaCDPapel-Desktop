using Google.Cloud.Firestore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LCDPAdmin
{
    [FirestoreData]
    public class Orders
    {
        [FirestoreProperty]
        public string order_number { get; set; }
        [FirestoreProperty]
        public string status { get; set; }
        [FirestoreProperty]
        public string date { get; set; }
        [FirestoreProperty]
        public int price { get; set; }
        [FirestoreProperty]
        public string address { get; set; }

        [FirestoreProperty]
        
        public string id_user { get; set; }
        [FirestoreProperty]
        public string number_card { get; set; }
        [FirestoreProperty]
        public string order_id { get; set; }
        
        [FirestoreProperty]
        public string payment_method { get; set; }


    }
}
