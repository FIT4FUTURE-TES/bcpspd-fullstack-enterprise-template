using Google.Cloud.Firestore;
using EnterpriseApp.Core.Entities;
using EnterpriseApp.Core.Interfaces;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EnterpriseApp.Infrastructure.Repositories
{
    public class FirebaseUserRepository : IUserRepository
    {
        private readonly FirestoreDb _firestoreDb;
        private const string _collectionName = "Users";

        public FirebaseUserRepository(IFirebaseClient firebaseClient)
        {
            _firestoreDb = firebaseClient.GetClient();
        }

        public async Task<User> GetByIdAsync(Guid id)
        {
            // Get a reference to the specific document using the Guid as the document ID
            DocumentReference docRef = _firestoreDb.Collection(_collectionName).Document(id.ToString());
            DocumentSnapshot snapshot = await docRef.GetSnapshotAsync();

            if (snapshot.Exists)
            {
                // Convert the Firestore document data back to the User entity
                // Note: Firestore's ConvertTo<T> requires the entity class to have public properties/fields
                return snapshot.ConvertTo<User>();
            }
            return null;
        }

        public async Task<Guid> AddAsync(User user)
        {
            if (user.Id == Guid.Empty)
            {
                user.Id = Guid.NewGuid();
            }

            DocumentReference docRef = _firestoreDb.Collection(_collectionName).Document(user.Id.ToString());

            // Set/Put the user object data in Firestore (will create or overwrite if the document ID exists)
            await docRef.SetAsync(user);

            return user.Id;
        }

        // --- Boilerplate implementations for remaining methods ---
        // These are placeholders for methods required by the IUserRepository interface.

        public Task<User> GetUserByIdAsync(int id) => throw new NotImplementedException("Use GetByIdAsync(Guid id) for consistency with Guid primary keys.");
        public Task<User?> GetUserByUsernameAsync(string username) => throw new NotImplementedException("Method not implemented for Firebase.");
        public Task<IEnumerable<User>> GetAllUsersAsync() => throw new NotImplementedException("Method not implemented for Firebase.");
        public Task UpdateUserAsync(User user) => throw new NotImplementedException("Method not implemented for Firebase.");
        public Task DeleteUserAsync(int id) => throw new NotImplementedException("Method not implemented for Firebase.");
        public Task<User> GetByEmailAsync(string email) => throw new NotImplementedException("Method not implemented for Firebase.");
        public Task<IEnumerable<User>> GetAllAsync() => throw new NotImplementedException("Method not implemented for Firebase.");
        public Task<bool> UpdateAsync(User user) => throw new NotImplementedException("Method not implemented for Firebase.");
        public Task<bool> DeleteAsync(Guid id) => throw new NotImplementedException("Method not implemented for Firebase.");

    }
}
