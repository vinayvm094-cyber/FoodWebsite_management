using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using NammaVeeduRGCET.DAL;
using NammaVeeduRGCET.Models;

namespace NammaVeeduRGCET.BLL
{
    public class UserService
    {
        private readonly IUnitOfWork _unitOfWork;

        public UserService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public User AuthenticateUser(string email, string password)
        {
            var user = _unitOfWork.UserRepository.FirstOrDefault(u => u.Email == email && u.IsActive && !u.IsBlocked);
            
            if (user != null && VerifyPassword(password, user.Password))
            {
                user.LastLogin = DateTime.Now;
                _unitOfWork.UserRepository.Update(user);
                _unitOfWork.Save();
                return user;
            }
            
            return null;
        }

        public bool RegisterUser(User user)
        {
            try
            {
                // Check if email already exists
                if (_unitOfWork.UserRepository.Any(u => u.Email == user.Email))
                {
                    return false;
                }

                // Hash password
                user.Password = HashPassword(user.Password);
                user.CreatedDate = DateTime.Now;
                user.IsActive = true;
                user.Role = "Customer";
                user.IsBlocked = false;

                _unitOfWork.UserRepository.Insert(user);
                _unitOfWork.Save();
                return true;
            }
            catch (Exception ex)
            {
                // Log the error for debugging
                System.Diagnostics.Debug.WriteLine($"RegisterUser Error: {ex.Message}");
                return false;
            }
        }

        public bool UpdateUser(User user)
        {
            try
            {
                user.UpdatedDate = DateTime.Now;
                _unitOfWork.UserRepository.Update(user);
                _unitOfWork.Save();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool ChangePassword(int userId, string currentPassword, string newPassword)
        {
            try
            {
                var user = _unitOfWork.UserRepository.GetById(userId);
                if (user != null && VerifyPassword(currentPassword, user.Password))
                {
                    user.Password = HashPassword(newPassword);
                    _unitOfWork.UserRepository.Update(user);
                    _unitOfWork.Save();
                    return true;
                }
                return false;
            }
            catch
            {
                return false;
            }
        }

        public User GetUserById(int userId)
        {
            return _unitOfWork.UserRepository.GetById(userId);
        }

        public User GetUserByEmail(string email)
        {
            return _unitOfWork.UserRepository.FirstOrDefault(u => u.Email == email);
        }

        public IEnumerable<User> GetAllCustomers()
        {
            return _unitOfWork.UserRepository.Find(u => u.Role == "Customer");
        }

        public IEnumerable<User> GetCustomersPaged(int pageNumber, int pageSize)
        {
            return _unitOfWork.UserRepository.GetPaged(pageNumber, pageSize, u => u.Role == "Customer");
        }

        public bool BlockUser(int userId)
        {
            try
            {
                var user = _unitOfWork.UserRepository.GetById(userId);
                if (user != null && user.Role != "Admin")
                {
                    user.IsBlocked = true;
                    _unitOfWork.UserRepository.Update(user);
                    _unitOfWork.Save();
                    return true;
                }
                return false;
            }
            catch
            {
                return false;
            }
        }

        public bool UnblockUser(int userId)
        {
            try
            {
                var user = _unitOfWork.UserRepository.GetById(userId);
                if (user != null)
                {
                    user.IsBlocked = false;
                    _unitOfWork.UserRepository.Update(user);
                    _unitOfWork.Save();
                    return true;
                }
                return false;
            }
            catch
            {
                return false;
            }
        }

        public int GetTotalCustomersCount()
        {
            return _unitOfWork.UserRepository.Count(u => u.Role == "Customer");
        }

        public int GetActiveCustomersCount()
        {
            return _unitOfWork.UserRepository.Count(u => u.Role == "Customer" && u.IsActive && !u.IsBlocked);
        }

        // Admin Management Methods
        public IEnumerable<User> GetAllAdmins()
        {
            return _unitOfWork.UserRepository.Find(u => u.Role == "Admin");
        }

        public bool CreateUser(User user)
        {
            try
            {
                // Check if email already exists
                if (_unitOfWork.UserRepository.Any(u => u.Email == user.Email))
                {
                    return false;
                }

                // Hash password
                user.Password = HashPassword(user.Password);
                user.CreatedDate = DateTime.Now;
                user.IsActive = true;
                user.IsBlocked = false;

                _unitOfWork.UserRepository.Insert(user);
                _unitOfWork.Save();
                return true;
            }
            catch (Exception ex)
            {
                // Log the error for debugging
                System.Diagnostics.Debug.WriteLine($"CreateUser Error: {ex.Message}");
                return false;
            }
        }

        public bool DeleteUser(int userId)
        {
            try
            {
                var user = _unitOfWork.UserRepository.GetById(userId);
                if (user != null)
                {
                    _unitOfWork.UserRepository.Delete(user);
                    _unitOfWork.Save();
                    return true;
                }
                return false;
            }
            catch
            {
                return false;
            }
        }

        public bool ResetPassword(int userId, string newPassword)
        {
            try
            {
                var user = _unitOfWork.UserRepository.GetById(userId);
                if (user != null)
                {
                    user.Password = HashPassword(newPassword);
                    user.UpdatedDate = DateTime.Now;
                    _unitOfWork.UserRepository.Update(user);
                    _unitOfWork.Save();
                    return true;
                }
                return false;
            }
            catch
            {
                return false;
            }
        }

        private string HashPassword(string password)
        {
            // Simple hash for demo - in production use proper hashing like BCrypt
            using (SHA256 sha256Hash = SHA256.Create())
            {
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(password + "NammaVeeduRGCETSalt"));
                return Convert.ToBase64String(bytes);
            }
        }

        private bool VerifyPassword(string password, string hashedPassword)
        {
            // For demo purposes, also check plain text passwords from seed data
            if (password == hashedPassword)
                return true;

            return HashPassword(password) == hashedPassword;
        }

        // Test database connectivity
        public bool TestDatabaseConnection()
        {
            try
            {
                var count = _unitOfWork.UserRepository.Count();
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Database Connection Error: {ex.Message}");
                return false;
            }
        }
    }
}
