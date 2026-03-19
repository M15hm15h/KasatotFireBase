using Firebase.Database;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using KasatotFireBase.Service.DBService;

namespace KasatotFireBase.Service.DBService.FireBase
{
    public class FirebaseRealtimeService : IDBInstance
    {
        protected FirebaseClient? _firebaseClient;

        public FirebaseRealtimeService()
        {
            _firebaseClient = new FirebaseClient("https://banknotopiadb-default-rtdb.europe-west1.firebasedatabase.app/");
        }
        public string Info()
        {
            return "Type: Google Firebase RealTime Database client";
        }
    }
}
