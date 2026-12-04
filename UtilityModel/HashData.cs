using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ScanPay.Utility.Model
{
    public class HashData
    {
       public string Generate(string data, int iterations = 1000)
        {
            //generate a random salt for hashing
            byte[] salt = RandomNumberGenerator.GetBytes(24);

            //hash password given salt and iterations (default to 1000)
            //iterations provide difficulty when cracking

            using var pbkdf2 = new Rfc2898DeriveBytes(
                data,
                salt,
                iterations: 100_000,
                hashAlgorithm: HashAlgorithmName.SHA256
            );

            byte[] hash = pbkdf2.GetBytes(24);
            //return delimited string with salt | #iterations | hash
            return Convert.ToBase64String(salt) + "|" + iterations + "|" +
                Convert.ToBase64String(hash);
        }

        ///
        /// Returns true of hash of test password matches hashed password within origDelimHash
        ///
        public bool IsValid(string matchData, string origDelimHash)
        {
            //extract original values from delimited hash text
            var origHashedParts = origDelimHash.Split('|');
            var origSalt = Convert.FromBase64String(origHashedParts[0]);
            var origIterations = Int32.Parse(origHashedParts[1]);
            var origHash = origHashedParts[2];

            //hash password given salt and iterations (default to 1000)
            //iterations provide difficulty when cracking

            using var pbkdf2 = new Rfc2898DeriveBytes(
                matchData,
                origSalt,
                iterations: 100_000,
                hashAlgorithm: HashAlgorithmName.SHA256
            );

            byte[] testHash = pbkdf2.GetBytes(24);

            //if hash values match then return success
            if (Convert.ToBase64String(testHash) == origHash)
                return true;

            //no match return false
            return false;
        }
    }
}
