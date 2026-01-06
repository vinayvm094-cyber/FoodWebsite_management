using System;
using System.Linq;
using NammaVeeduRGCET.DAL;

namespace NammaVeeduRGCET
{
    public class TestContext
    {
        public static void TestDatabaseConnection()
        {
            try
            {
                using (var context = new NammaVeeduRGCETContext())
                {
                    // Test if context can be created
                    Console.WriteLine("Database context created successfully!");
                    
                    // Test if database exists
                    var exists = context.Database.Exists();
                    Console.WriteLine($"Database exists: {exists}");
                    
                    // Test model access
                    var userCount = context.Users.Count();
                    Console.WriteLine($"User count: {userCount}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}
