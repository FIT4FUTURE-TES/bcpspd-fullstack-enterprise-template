using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Google.Cloud.Firestore;
using EnterpriseApp.Core.Interfaces;

namespace EnterpriseApp.Infrastructure.Data
{
    public class FirebaseConnectionClient : IFirebaseClient
    {
        private readonly FirestoreDb _dbClient;

        public FirebaseConnectionClient(string projectId)
        {
            if (string.IsNullOrWhiteSpace(projectId))
            {
                throw new ArgumentException("Firestore Project ID cannot be null or empty.", nameof(projectId));
            }

            try
            {
                _dbClient = FirestoreDb.Create(projectId);
            }
            catch(Exception ex)
            {
                throw new InvalidOperationException($"Failed to initialize Firestore client for project '{projectId}'. " 
                                                    +"Check your Google Cloud authentication setup (e.g., GOOGLE_APPLICATION_CREDENTIALS environment variable).", ex);
            }
        }

        public FirestoreDb GetClient()
        {
            return _dbClient;
        }
    }
}
