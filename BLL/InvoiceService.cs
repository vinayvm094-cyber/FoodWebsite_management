using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using NammaVeeduRGCET.Models;
using NammaVeeduRGCET.DAL;

namespace NammaVeeduRGCET.BLL
{
    public class InvoiceService : IDisposable
    {
        private readonly IUnitOfWork _unitOfWork;

        public InvoiceService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public InvoiceService()
        {
            _unitOfWork = new UnitOfWork(new NammaVeeduRGCETContext());
        }

        public string GenerateInvoiceHTML(int orderId)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"InvoiceService: Generating HTML invoice for Order {orderId}");

                var order = _unitOfWork.OrderRepository.GetById(orderId);
                if (order == null)
                {
                    throw new ArgumentException($"Order {orderId} not found");
                }

                // Get order items
                var orderItems = _unitOfWork.OrderItemRepository.Find(oi => oi.OrderId == orderId).ToList();
                if (!orderItems.Any())
                {
                    throw new InvalidOperationException($"No items found for Order {orderId}");
                }

                // Get customer details
                var customer = _unitOfWork.UserRepository.GetById(order.UserId);
                if (customer == null)
                {
                    throw new InvalidOperationException($"Customer not found for Order {orderId}");
                }

                System.Diagnostics.Debug.WriteLine($"InvoiceService: Found {orderItems.Count} items for order");

                // Generate HTML invoice
                var html = GenerateInvoiceHTMLContent(order, orderItems, customer);

                System.Diagnostics.Debug.WriteLine($"InvoiceService: HTML invoice generated successfully, length: {html.Length} characters");
                return html;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"InvoiceService: Error generating HTML invoice: {ex.Message}");
                throw;
            }
        }

        public byte[] GenerateInvoicePDF(int orderId)
        {
            // For now, return HTML as bytes - can be enhanced later with proper PDF conversion
            var html = GenerateInvoiceHTML(orderId);
            return Encoding.UTF8.GetBytes(html);
        }

        private string GenerateInvoiceHTMLContent(Order order, System.Collections.Generic.List<OrderItem> orderItems, User customer)
        {
            var html = new StringBuilder();

            html.AppendLine("<!DOCTYPE html>");
            html.AppendLine("<html>");
            html.AppendLine("<head>");
            html.AppendLine("<meta charset='utf-8'>");
            html.AppendLine("<title>Invoice - " + order.OrderNumber + "</title>");
            html.AppendLine("<style>");
            html.AppendLine(GetInvoiceCSS());
            html.AppendLine("</style>");
            html.AppendLine("</head>");
            html.AppendLine("<body>");

            // Company Header
            html.AppendLine("<div class='header'>");
            html.AppendLine("<div class='company-info'>");
            html.AppendLine("<h1>FOODIE DELIGHT</h1>");
            html.AppendLine("<p>Delicious Food Delivery Service</p>");
            html.AppendLine("<p>Phone: +1 (555) 123-4567</p>");
            html.AppendLine("<p>Email: orders@foodiedelight.com</p>");
            html.AppendLine("<p>Website: www.foodiedelight.com</p>");
            html.AppendLine("</div>");
            html.AppendLine("<div class='invoice-title'>");
            html.AppendLine("<h1>INVOICE</h1>");
            html.AppendLine("</div>");
            html.AppendLine("</div>");

            // Invoice Details
            html.AppendLine("<div class='invoice-details'>");
            html.AppendLine("<table>");
            html.AppendLine("<tr>");
            html.AppendLine("<th>Invoice Number</th>");
            html.AppendLine("<th>Order Date</th>");
            html.AppendLine("<th>Order Status</th>");
            html.AppendLine("<th>Payment Status</th>");
            html.AppendLine("</tr>");
            html.AppendLine("<tr>");
            html.AppendLine($"<td>INV-{order.OrderNumber}</td>");
            html.AppendLine($"<td>{order.OrderDate:dd/MM/yyyy}</td>");
            html.AppendLine($"<td>{order.OrderStatus}</td>");
            html.AppendLine($"<td>{order.PaymentStatus}</td>");
            html.AppendLine("</tr>");
            html.AppendLine("</table>");
            html.AppendLine("</div>");

            // Customer Details
            html.AppendLine("<div class='customer-details'>");
            html.AppendLine("<div class='bill-to'>");
            html.AppendLine("<h3>BILL TO:</h3>");
            html.AppendLine($"<p><strong>{customer.FullName}</strong></p>");
            html.AppendLine($"<p>{customer.Email}</p>");
            html.AppendLine($"<p>{customer.PhoneNumber ?? "N/A"}</p>");
            html.AppendLine("</div>");
            html.AppendLine("<div class='deliver-to'>");
            html.AppendLine("<h3>DELIVER TO:</h3>");
            html.AppendLine($"<p><strong>{order.CustomerName}</strong></p>");
            html.AppendLine($"<p>{order.CustomerPhone}</p>");
            html.AppendLine($"<p>{order.DeliveryAddress}</p>");
            html.AppendLine("</div>");
            html.AppendLine("</div>");

            // Order Items
            html.AppendLine("<div class='order-items'>");
            html.AppendLine("<h3>Order Items</h3>");
            html.AppendLine("<table>");
            html.AppendLine("<tr>");
            html.AppendLine("<th>Item</th>");
            html.AppendLine("<th>Qty</th>");
            html.AppendLine("<th>Price</th>");
            html.AppendLine("<th>Total</th>");
            html.AppendLine("</tr>");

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
            html.AppendLine("</div>");

            // Totals
            html.AppendLine("<div class='totals'>");
            html.AppendLine("<table>");
            html.AppendLine("<tr>");
            html.AppendLine("<td>Subtotal:</td>");
            html.AppendLine($"<td>₹{order.TotalAmount:F2}</td>");
            html.AppendLine("</tr>");
            html.AppendLine("<tr class='total-row'>");
            html.AppendLine("<td><strong>TOTAL:</strong></td>");
            html.AppendLine($"<td><strong>₹{order.TotalAmount:F2}</strong></td>");
            html.AppendLine("</tr>");
            html.AppendLine("</table>");
            html.AppendLine("</div>");

            // Footer
            html.AppendLine("<div class='footer'>");
            html.AppendLine($"<p><strong>Payment Method:</strong> {order.PaymentMethod}</p>");
            if (!string.IsNullOrEmpty(order.SpecialInstructions))
            {
                html.AppendLine($"<p><strong>Special Instructions:</strong> {order.SpecialInstructions}</p>");
            }
            html.AppendLine("<p class='thank-you'>Thank you for choosing Foodie Delight!</p>");
            html.AppendLine("<p class='contact'>For any queries, please contact us at orders@foodiedelight.com or +1 (555) 123-4567</p>");
            html.AppendLine("</div>");

            html.AppendLine("</body>");
            html.AppendLine("</html>");

            return html.ToString();
        }

        private string GetInvoiceCSS()
        {
            return @"
                body {
                    font-family: Arial, sans-serif;
                    margin: 0;
                    padding: 20px;
                    color: #333;
                    line-height: 1.6;
                }

                .header {
                    display: flex;
                    justify-content: space-between;
                    align-items: flex-start;
                    margin-bottom: 30px;
                    border-bottom: 2px solid #e0e0e0;
                    padding-bottom: 20px;
                }

                .company-info h1 {
                    color: #2c3e50;
                    font-size: 28px;
                    margin: 0 0 10px 0;
                    font-weight: bold;
                }

                .company-info p {
                    margin: 5px 0;
                    color: #666;
                    font-size: 14px;
                }

                .invoice-title h1 {
                    color: #e74c3c;
                    font-size: 36px;
                    margin: 0;
                    font-weight: bold;
                    text-align: right;
                }

                .invoice-details {
                    margin-bottom: 30px;
                }

                .invoice-details table {
                    width: 100%;
                    border-collapse: collapse;
                    margin-bottom: 20px;
                }

                .invoice-details th {
                    background-color: #f8f9fa;
                    padding: 12px;
                    text-align: left;
                    border: 1px solid #dee2e6;
                    font-weight: bold;
                }

                .invoice-details td {
                    padding: 12px;
                    border: 1px solid #dee2e6;
                }

                .customer-details {
                    display: flex;
                    justify-content: space-between;
                    margin-bottom: 30px;
                }

                .bill-to, .deliver-to {
                    width: 48%;
                    border: 1px solid #dee2e6;
                    padding: 20px;
                    background-color: #f8f9fa;
                }

                .bill-to h3, .deliver-to h3 {
                    margin-top: 0;
                    color: #2c3e50;
                    font-size: 16px;
                }

                .bill-to p, .deliver-to p {
                    margin: 8px 0;
                }

                .order-items {
                    margin-bottom: 30px;
                }

                .order-items h3 {
                    color: #2c3e50;
                    margin-bottom: 15px;
                }

                .order-items table {
                    width: 100%;
                    border-collapse: collapse;
                }

                .order-items th {
                    background-color: #2c3e50;
                    color: white;
                    padding: 12px;
                    text-align: left;
                    border: 1px solid #2c3e50;
                }

                .order-items td {
                    padding: 12px;
                    border: 1px solid #dee2e6;
                }

                .order-items tr:nth-child(even) {
                    background-color: #f8f9fa;
                }

                .totals {
                    margin-bottom: 30px;
                    display: flex;
                    justify-content: flex-end;
                }

                .totals table {
                    width: 300px;
                    border-collapse: collapse;
                }

                .totals td {
                    padding: 10px;
                    border: 1px solid #dee2e6;
                    text-align: right;
                }

                .totals .total-row {
                    background-color: #f8f9fa;
                    font-weight: bold;
                    font-size: 16px;
                }

                .footer {
                    margin-top: 40px;
                    padding-top: 20px;
                    border-top: 1px solid #e0e0e0;
                }

                .footer p {
                    margin: 10px 0;
                }

                .thank-you {
                    text-align: center;
                    font-size: 18px;
                    font-weight: bold;
                    color: #27ae60;
                    margin: 20px 0;
                }

                .contact {
                    text-align: center;
                    font-size: 12px;
                    color: #666;
                }

                @media print {
                    body {
                        margin: 0;
                        padding: 15px;
                    }

                    .header {
                        page-break-inside: avoid;
                    }

                    .order-items {
                        page-break-inside: avoid;
                    }
                }
            ";
        }

        public void Dispose()
        {
            _unitOfWork?.Dispose();
        }
    }
}
