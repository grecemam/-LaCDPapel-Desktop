using Google.Cloud.Firestore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LCDPAdmin
{
    [FirestoreData]
    public class Users
    {
        [FirestoreProperty]
        public string email { get; set; }

        [FirestoreProperty]
        public string uid { get; set; }
        
    }
}
