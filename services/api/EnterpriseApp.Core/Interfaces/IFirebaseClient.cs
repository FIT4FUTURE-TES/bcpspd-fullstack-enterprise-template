using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Google.Cloud.Firestore;

namespace EnterpriseApp.Core.Interfaces
{
    public interface IFirebaseClient
    {
        FirestoreDb GetClient();
    }
}
