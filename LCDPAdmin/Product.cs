using Google.Cloud.Firestore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LCDPAdmin
{
    [FirestoreData]
    public class Product
    {
        [FirestoreProperty]
        public string Uid { get; set; }

        [FirestoreProperty]
        public string Name { get; set; }

        [FirestoreProperty]
        public string Description { get; set; }

        [FirestoreProperty]
        public int Price { get; set; }

        [FirestoreProperty]
        public string PhotoUrl { get; set; }

    }
}
