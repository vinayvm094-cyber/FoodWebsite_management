using System;
using System.Text;
using NammaVeeduRGCET.Models;
using NammaVeeduRGCET.DAL;

namespace NammaVeeduRGCET.BLL
{
    public class SimpleInvoiceService : IDisposable
    {
        private readonly IUnitOfWork _unitOfWork;

        public SimpleInvoiceService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public SimpleInvoiceService()
        {
            _unitOfWork = new UnitOfWork(new NammaVeeduRGCETContext());
        }

        public string GenerateInvoiceHTML(int orderId)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"SimpleInvoiceService: Generating HTML invoice for Order {orderId}");

                var order = _unitOfWork.OrderRepository.GetById(orderId);
                if (order == null)
                {
                    throw new ArgumentException($"Order {orderId} not found");
                }

                var customer = _unitOfWork.UserRepository.GetById(order.UserId);
                if (customer == null)
                {
                    throw new InvalidOperationException($"Customer not found for Order {orderId}");
                }

                var html = new StringBuilder();
                
                html.AppendLine("<!DOCTYPE html>");
                html.AppendLine("<html>");
                html.AppendLine("<head>");
                html.AppendLine("<meta charset='utf-8'>");
                html.AppendLine($"<title>Invoice - {order.OrderNumber}</title>");
                html.AppendLine("<style>");
                html.AppendLine("body { font-family: Arial, sans-serif; margin: 20px; }");
                html.AppendLine("h1 { color: #2c3e50; }");
                html.AppendLine("table { width: 100%; border-collapse: collapse; margin: 20px 0; }");
                html.AppendLine("th, td { border: 1px solid #ddd; padding: 8px; text-align: left; }");
                html.AppendLine("th { background-color: #f2f2f2; }");
                html.AppendLine(".header { text-align: center; margin-bottom: 30px; }");
                html.AppendLine(".total { font-weight: bold; }");
                html.AppendLine("@media print { body { margin: 0; } }");
                html.AppendLine("</style>");
                html.AppendLine("</head>");
                html.AppendLine("<body>");
                
                // Header
                html.AppendLine("<div class='header'>");
                html.AppendLine("<h1>FOODIE DELIGHT</h1>");
                html.AppendLine("<p>Invoice</p>");
                html.AppendLine("</div>");
                
                // Invoice Details
                html.AppendLine("<table>");
                html.AppendLine("<tr><th>Invoice Number</th><th>Order Date</th><th>Status</th></tr>");
                html.AppendLine($"<tr><td>INV-{order.OrderNumber}</td><td>{order.OrderDate:dd/MM/yyyy}</td><td>{order.OrderStatus}</td></tr>");
                html.AppendLine("</table>");
                
                // Customer Details
                html.AppendLine("<h3>Customer Details</h3>");
                html.AppendLine("<table>");
                html.AppendLine($"<tr><td><strong>Name:</strong></td><td>{customer.FullName}</td></tr>");
                html.AppendLine($"<tr><td><strong>Email:</strong></td><td>{customer.Email}</td></tr>");
                html.AppendLine($"<tr><td><strong>Phone:</strong></td><td>{order.CustomerPhone}</td></tr>");
                html.AppendLine($"<tr><td><strong>Address:</strong></td><td>{order.DeliveryAddress}</td></tr>");
                html.AppendLine("</table>");
                
                // Order Items
                html.AppendLine("<h3>Order Items</h3>");
                html.AppendLine("<table>");
                html.AppendLine("<tr><th>Item</th><th>Quantity</th><th>Price</th><th>Total</th></tr>");
                
                var orderItems = _unitOfWork.OrderItemRepository.Find(oi => oi.OrderId == orderId);
                foreach (var item in orderItems)
                {
                    var foodItem = _unitOfWork.FoodItemRepository.GetById(item.FoodItemId);
                    var itemName = foodItem?.FoodName ?? "Unknown Item";
                    var itemTotal = item.Quantity * item.UnitPrice;
                    
                    html.AppendLine("<tr>");
                    html.AppendLine($"<td>{itemName}</td>");
                    html.AppendLine($"<td>{item.Quantity}</td>");
                    html.AppendLine($"<td>₹{item.UnitPrice:F2}</td>");
                    html.AppendLine($"<td>₹{itemTotal:F2}</td>");
                    html.AppendLine("</tr>");
                }
                
                html.AppendLine("</table>");
                
                // Total
                html.AppendLine("<table>");
                html.AppendLine($"<tr class='total'><td><strong>Total Amount:</strong></td><td><strong>₹{order.TotalAmount:F2}</strong></td></tr>");
                html.AppendLine($"<tr><td><strong>Payment Method:</strong></td><td>{order.PaymentMethod}</td></tr>");
                html.AppendLine($"<tr><td><strong>Payment Status:</strong></td><td>{order.PaymentStatus}</td></tr>");
                html.AppendLine("</table>");
                
                // Footer
                html.AppendLine("<div style='text-align: center; margin-top: 30px;'>");
                html.AppendLine("<p>Thank you for choosing Foodie Delight!</p>");
                html.AppendLine("<p>For queries: orders@foodiedelight.com | +1 (555) 123-4567</p>");
                html.AppendLine("</div>");
                
                html.AppendLine("</body>");
                html.AppendLine("</html>");
                
                System.Diagnostics.Debug.WriteLine($"SimpleInvoiceService: HTML invoice generated successfully");
                return html.ToString();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"SimpleInvoiceService: Error generating HTML invoice: {ex.Message}");
                throw;
            }
        }

        public byte[] GenerateInvoicePDF(int orderId)
        {
            var html = GenerateInvoiceHTML(orderId);
            return Encoding.UTF8.GetBytes(html);
        }

        public void Dispose()
        {
            _unitOfWork?.Dispose();
        }
    }
}
