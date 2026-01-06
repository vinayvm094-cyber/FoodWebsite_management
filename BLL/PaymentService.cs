using System;
using System.Collections.Generic;
using System.Linq;
using NammaVeeduRGCET.DAL;
using NammaVeeduRGCET.Models;

namespace NammaVeeduRGCET.BLL
{
    public class PaymentService
    {
        private readonly IUnitOfWork _unitOfWork;

        public PaymentService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // Create a new payment record
        public Payment CreatePayment(int orderId, int userId, string paymentMethod, decimal amount)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"PaymentService: Creating payment record for Order {orderId}, User {userId}, Method {paymentMethod}, Amount {amount}");

                var payment = new Payment
                {
                    OrderId = orderId,
                    UserId = userId,
                    PaymentMethod = paymentMethod,
                    Amount = amount,
                    PaymentStatus = "Pending",
                    PaymentDate = DateTime.Now,
                    CreatedDate = DateTime.Now
                };

                System.Diagnostics.Debug.WriteLine($"PaymentService: Calling repository insert...");
                _unitOfWork.PaymentRepository.Insert(payment);

                System.Diagnostics.Debug.WriteLine($"PaymentService: Calling unit of work save...");
                _unitOfWork.Save();

                System.Diagnostics.Debug.WriteLine($"PaymentService: Payment record created successfully with ID {payment.PaymentId}");
                return payment;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"PaymentService: Error creating payment record: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"PaymentService: Stack trace: {ex.StackTrace}");

                if (ex.InnerException != null)
                {
                    System.Diagnostics.Debug.WriteLine($"PaymentService: Inner exception: {ex.InnerException.Message}");
                }

                throw new Exception($"Failed to create payment record: {ex.Message}", ex);
            }
        }

        // Create UPI payment record with additional details
        public Payment CreateUpiPayment(int orderId, int userId, decimal amount, string upiId, string transactionId, string upiRefNumber)
        {
            var payment = new Payment
            {
                OrderId = orderId,
                UserId = userId,
                PaymentMethod = "UPI",
                Amount = amount,
                PaymentStatus = "Completed", // UPI payments are typically instant
                PaymentDate = DateTime.Now,
                CreatedDate = DateTime.Now,
                CompletionDate = DateTime.Now,
                TransactionId = transactionId ?? GenerateTransactionId(),
                UpiId = upiId,
                PaymentGateway = "UPI Gateway",
                PaymentDetails = $"UPI ID: {upiId}, Transaction: {transactionId}, Reference: {upiRefNumber}"
            };

            _unitOfWork.PaymentRepository.Insert(payment);
            _unitOfWork.Save();

            return payment;
        }

        // Process card payment (simulation)
        public PaymentResponse ProcessCardPayment(CardPaymentRequest request)
        {
            try
            {
                // Simulate payment processing delay
                System.Threading.Thread.Sleep(2000);

                // Simulate payment gateway response (100% success rate for testing)
                var isSuccess = true; // Always succeed for testing

                var response = new PaymentResponse
                {
                    Success = isSuccess,
                    TransactionId = GenerateTransactionId(),
                    PaymentStatus = isSuccess ? "Completed" : "Failed",
                    Message = isSuccess ? "Payment processed successfully" : "Payment failed due to insufficient funds",
                    ErrorCode = isSuccess ? null : "INSUFFICIENT_FUNDS"
                };

                // Update payment record
                try
                {
                    var payment = GetPaymentByOrderId(request.OrderId);
                    if (payment != null)
                    {
                        System.Diagnostics.Debug.WriteLine($"PaymentService: Updating card payment record for Order {request.OrderId}");

                        payment.PaymentStatus = response.PaymentStatus;
                        payment.TransactionId = response.TransactionId;
                        payment.CompletionDate = isSuccess ? DateTime.Now : (DateTime?)null;
                        payment.FailureReason = isSuccess ? null : response.Message;
                        payment.PaymentGateway = "Demo Gateway";
                        payment.UpdatedDate = DateTime.Now;

                        // Only set card details if they exist in the model
                        try
                        {
                            if (!string.IsNullOrEmpty(request.CardNumber) && request.CardNumber.Length >= 4)
                            {
                                payment.PaymentDetails = $"Card ending in {request.CardNumber.Substring(request.CardNumber.Length - 4)}";
                            }
                        }
                        catch (Exception cardEx)
                        {
                            System.Diagnostics.Debug.WriteLine($"PaymentService: Error setting card details: {cardEx.Message}");
                        }

                        System.Diagnostics.Debug.WriteLine($"PaymentService: Calling repository update...");
                        _unitOfWork.PaymentRepository.Update(payment);

                        System.Diagnostics.Debug.WriteLine($"PaymentService: Calling unit of work save...");
                        _unitOfWork.Save();

                        System.Diagnostics.Debug.WriteLine($"PaymentService: Card payment record updated successfully");
                    }
                    else
                    {
                        System.Diagnostics.Debug.WriteLine($"PaymentService: No payment record found for Order {request.OrderId}");
                    }
                }
                catch (Exception updateEx)
                {
                    System.Diagnostics.Debug.WriteLine($"PaymentService: Card payment database update error: {updateEx.Message}");
                    System.Diagnostics.Debug.WriteLine($"PaymentService: Stack trace: {updateEx.StackTrace}");

                    // Return error response but don't crash
                    return new PaymentResponse
                    {
                        Success = false,
                        PaymentStatus = "Failed",
                        Message = "Payment processed but failed to update database: " + updateEx.Message,
                        ErrorCode = "DATABASE_UPDATE_ERROR"
                    };
                }

                return response;
            }
            catch (Exception ex)
            {
                return new PaymentResponse
                {
                    Success = false,
                    PaymentStatus = "Failed",
                    Message = "Payment processing error: " + ex.Message,
                    ErrorCode = "PROCESSING_ERROR"
                };
            }
        }

        // Process UPI payment (simulation)
        public PaymentResponse ProcessUpiPayment(UpiPaymentRequest request)
        {
            try
            {
                // Simulate payment processing delay
                System.Threading.Thread.Sleep(1500);

                // Simulate UPI payment response (100% success rate for testing)
                var isSuccess = true; // Always succeed for testing

                var response = new PaymentResponse
                {
                    Success = isSuccess,
                    TransactionId = GenerateTransactionId(),
                    PaymentStatus = isSuccess ? "Completed" : "Failed",
                    Message = isSuccess ? "UPI payment successful" : "UPI payment failed - Invalid UPI ID",
                    ErrorCode = isSuccess ? null : "INVALID_UPI_ID"
                };

                // Update payment record (skip database operations if Payment table doesn't exist)
                try
                {
                    var payment = GetPaymentByOrderId(request.OrderId);
                    if (payment != null)
                    {
                        System.Diagnostics.Debug.WriteLine($"PaymentService: Updating payment record for Order {request.OrderId}");

                        payment.PaymentStatus = response.PaymentStatus;
                        payment.TransactionId = response.TransactionId;
                        payment.CompletionDate = isSuccess ? DateTime.Now : (DateTime?)null;
                        payment.FailureReason = isSuccess ? null : response.Message;
                        payment.UpiId = request.UpiId;
                        payment.PaymentGateway = "UPI Gateway";
                        payment.UpdatedDate = DateTime.Now;

                        System.Diagnostics.Debug.WriteLine($"PaymentService: Calling repository update...");
                        _unitOfWork.PaymentRepository.Update(payment);

                        System.Diagnostics.Debug.WriteLine($"PaymentService: Calling unit of work save...");
                        _unitOfWork.Save();

                        System.Diagnostics.Debug.WriteLine($"PaymentService: Payment record updated successfully");
                    }
                    else
                    {
                        System.Diagnostics.Debug.WriteLine($"PaymentService: No payment record found for Order {request.OrderId} - continuing without database update");
                    }
                }
                catch (Exception updateEx)
                {
                    System.Diagnostics.Debug.WriteLine($"PaymentService: Database update error: {updateEx.Message}");
                    System.Diagnostics.Debug.WriteLine($"PaymentService: Continuing with payment processing despite database error");

                    // Continue with success response - don't fail payment due to database issues
                    if (updateEx.InnerException != null)
                    {
                        System.Diagnostics.Debug.WriteLine($"PaymentService: Inner exception: {updateEx.InnerException.Message}");
                    }
                }

                return response;
            }
            catch (Exception ex)
            {
                return new PaymentResponse
                {
                    Success = false,
                    PaymentStatus = "Failed",
                    Message = "UPI processing error: " + ex.Message,
                    ErrorCode = "PROCESSING_ERROR"
                };
            }
        }

        // Process Cash on Delivery
        public PaymentResponse ProcessCashOnDelivery(int orderId)
        {
            try
            {
                string transactionId = GenerateTransactionId();

                try
                {
                    var payment = GetPaymentByOrderId(orderId);
                    if (payment != null)
                    {
                        System.Diagnostics.Debug.WriteLine($"PaymentService: Processing COD for Order {orderId}");

                        payment.PaymentStatus = "Pending";
                        payment.TransactionId = transactionId;
                        payment.PaymentNotes = "Cash on Delivery - Payment to be collected upon delivery";
                        payment.UpdatedDate = DateTime.Now;

                        System.Diagnostics.Debug.WriteLine($"PaymentService: Updating COD payment record...");
                        _unitOfWork.PaymentRepository.Update(payment);
                        _unitOfWork.Save();

                        System.Diagnostics.Debug.WriteLine($"PaymentService: COD payment record updated successfully");
                    }
                    else
                    {
                        System.Diagnostics.Debug.WriteLine($"PaymentService: No payment record found for COD Order {orderId}");
                    }
                }
                catch (Exception updateEx)
                {
                    System.Diagnostics.Debug.WriteLine($"PaymentService: COD database update error: {updateEx.Message}");
                    // Continue with success response even if database update fails
                }

                return new PaymentResponse
                {
                    Success = true,
                    TransactionId = transactionId,
                    PaymentStatus = "Pending",
                    Message = "Order placed successfully. Payment will be collected on delivery."
                };
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"PaymentService: COD processing error: {ex.Message}");
                return new PaymentResponse
                {
                    Success = false,
                    PaymentStatus = "Failed",
                    Message = "Error processing cash on delivery: " + ex.Message,
                    ErrorCode = "PROCESSING_ERROR"
                };
            }
        }

        // Get payment by order ID
        public Payment GetPaymentByOrderId(int orderId)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"PaymentService: Attempting to get payment for Order {orderId}");
                var payment = _unitOfWork.PaymentRepository.FirstOrDefault(p => p.OrderId == orderId);
                System.Diagnostics.Debug.WriteLine($"PaymentService: Payment query completed. Found: {payment != null}");
                return payment;
            }
            catch (System.Data.Entity.Core.EntityCommandExecutionException ex)
            {
                // Handle case where Payment table doesn't exist
                if (ex.InnerException?.Message?.Contains("Invalid object name 'dbo.Payment'") == true)
                {
                    System.Diagnostics.Debug.WriteLine("PaymentService: Payment table does not exist in database");
                    return null; // Return null instead of crashing
                }
                System.Diagnostics.Debug.WriteLine($"PaymentService: Entity command execution error: {ex.Message}");
                if (ex.InnerException != null)
                {
                    System.Diagnostics.Debug.WriteLine($"PaymentService: Inner exception: {ex.InnerException.Message}");
                }
                return null; // Return null instead of crashing
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"PaymentService: Error getting payment by order ID {orderId}: {ex.Message}");
                if (ex.InnerException != null)
                {
                    System.Diagnostics.Debug.WriteLine($"PaymentService: Inner exception: {ex.InnerException.Message}");
                }
                return null;
            }
        }

        // Get payment by ID
        public Payment GetPaymentById(int paymentId)
        {
            return _unitOfWork.PaymentRepository.GetById(paymentId);
        }

        // Get user payments
        public IEnumerable<Payment> GetUserPayments(int userId)
        {
            return _unitOfWork.PaymentRepository.Find(p => p.UserId == userId).OrderByDescending(p => p.PaymentDate);
        }

        // Update payment status
        public bool UpdatePaymentStatus(int paymentId, string status, string notes = null)
        {
            try
            {
                var payment = _unitOfWork.PaymentRepository.GetById(paymentId);
                if (payment != null)
                {
                    payment.PaymentStatus = status;
                    payment.PaymentNotes = notes;
                    payment.UpdatedDate = DateTime.Now;

                    if (status == "Completed")
                        payment.CompletionDate = DateTime.Now;

                    _unitOfWork.PaymentRepository.Update(payment);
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

        // Generate transaction ID
        private string GenerateTransactionId()
        {
            return "TXN" + DateTime.Now.ToString("yyyyMMddHHmmss") + new Random().Next(1000, 9999);
        }

        // Get card type from card number
        private string GetCardType(string cardNumber)
        {
            if (cardNumber.StartsWith("4"))
                return "Visa";
            else if (cardNumber.StartsWith("5") || cardNumber.StartsWith("2"))
                return "MasterCard";
            else if (cardNumber.StartsWith("3"))
                return "American Express";
            else
                return "Unknown";
        }

        // Get payment statistics
        public object GetPaymentStatistics()
        {
            var payments = _unitOfWork.PaymentRepository.GetAll();
            
            return new
            {
                TotalPayments = payments.Count(),
                CompletedPayments = payments.Count(p => p.PaymentStatus == "Completed"),
                PendingPayments = payments.Count(p => p.PaymentStatus == "Pending"),
                FailedPayments = payments.Count(p => p.PaymentStatus == "Failed"),
                TotalAmount = payments.Where(p => p.PaymentStatus == "Completed").Sum(p => p.Amount),
                TodayPayments = payments.Count(p => p.PaymentDate.Date == DateTime.Today),
                TodayAmount = payments.Where(p => p.PaymentDate.Date == DateTime.Today && p.PaymentStatus == "Completed").Sum(p => p.Amount)
            };
        }
    }
}
