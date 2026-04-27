namespace GreenCarWash.Common.Email
{
    public static class EmailContent
    {
        public static string OrderAssignedToCustomer(int orderId, string customerName, string carModel, string carNumber, string planName, string planPrice, DateTime scheduleDate)
        {
            return EmailTemplates.BaseTemplate(
                "✅ Order Confirmed",
                $@"
<p>Dear <strong>{customerName}</strong>,</p>
<p>Your order <strong>#{orderId}</strong> has been <span class='tag'>successfully placed</span>. Here are your booking details:</p>
<table style='width:100%;border-collapse:collapse;margin:16px 0;'>
  <tr style='background:#f0fdf4;'>
    <td style='padding:10px;border:1px solid #d1fae5;font-weight:bold;'>Order ID</td>
    <td style='padding:10px;border:1px solid #d1fae5;'>#{orderId}</td>
  </tr>
  <tr>
    <td style='padding:10px;border:1px solid #d1fae5;font-weight:bold;'>Car</td>
    <td style='padding:10px;border:1px solid #d1fae5;'>{carModel} ({carNumber})</td>
  </tr>
  <tr style='background:#f0fdf4;'>
    <td style='padding:10px;border:1px solid #d1fae5;font-weight:bold;'>Service Plan</td>
    <td style='padding:10px;border:1px solid #d1fae5;'>{planName}</td>
  </tr>
  <tr>
    <td style='padding:10px;border:1px solid #d1fae5;font-weight:bold;'>Price</td>
    <td style='padding:10px;border:1px solid #d1fae5;'>Rs. {planPrice}</td>
  </tr>
  <tr style='background:#f0fdf4;'>
    <td style='padding:10px;border:1px solid #d1fae5;font-weight:bold;'>Scheduled Date</td>
    <td style='padding:10px;border:1px solid #d1fae5;'>{scheduleDate:dddd, dd MMM yyyy hh:mm tt}</td>
  </tr>
  <tr>
    <td style='padding:10px;border:1px solid #d1fae5;font-weight:bold;'>Status</td>
    <td style='padding:10px;border:1px solid #d1fae5;'>Pending — A washer will be assigned shortly</td>
  </tr>
</table>
<p>Thank you for choosing <strong>Green Car Wash</strong> 🌱</p>
"
            );
        }

        public static string WasherAssignedToCustomer(int orderId, string customerName, string washerName, string carModel, string carNumber, string planName, string planPrice, DateTime scheduleDate)
        {
            return EmailTemplates.BaseTemplate(
                "🚗 Washer Assigned",
                $@"
<p>Dear <strong>{customerName}</strong>,</p>
<p>Great news! A washer has been <span class='tag'>assigned to your order</span>. Here are your updated booking details:</p>
<table style='width:100%;border-collapse:collapse;margin:16px 0;'>
  <tr style='background:#f0fdf4;'>
    <td style='padding:10px;border:1px solid #d1fae5;font-weight:bold;'>Order ID</td>
    <td style='padding:10px;border:1px solid #d1fae5;'>#{orderId}</td>
  </tr>
  <tr>
    <td style='padding:10px;border:1px solid #d1fae5;font-weight:bold;'>Assigned Washer</td>
    <td style='padding:10px;border:1px solid #d1fae5;'>{washerName}</td>
  </tr>
  <tr style='background:#f0fdf4;'>
    <td style='padding:10px;border:1px solid #d1fae5;font-weight:bold;'>Car</td>
    <td style='padding:10px;border:1px solid #d1fae5;'>{carModel} ({carNumber})</td>
  </tr>
  <tr>
    <td style='padding:10px;border:1px solid #d1fae5;font-weight:bold;'>Service Plan</td>
    <td style='padding:10px;border:1px solid #d1fae5;'>{planName}</td>
  </tr>
  <tr style='background:#f0fdf4;'>
    <td style='padding:10px;border:1px solid #d1fae5;font-weight:bold;'>Price</td>
    <td style='padding:10px;border:1px solid #d1fae5;'>Rs. {planPrice}</td>
  </tr>
  <tr>
    <td style='padding:10px;border:1px solid #d1fae5;font-weight:bold;'>Scheduled Date</td>
    <td style='padding:10px;border:1px solid #d1fae5;'>{scheduleDate:dddd, dd MMM yyyy hh:mm tt}</td>
  </tr>
  <tr style='background:#f0fdf4;'>
    <td style='padding:10px;border:1px solid #d1fae5;font-weight:bold;'>Status</td>
    <td style='padding:10px;border:1px solid #d1fae5;'>Assigned — Your washer is on the way!</td>
  </tr>
</table>
<p>Thank you for choosing <strong>Green Car Wash</strong> 🌱</p>
"
            );
        }
        public static string NewOrderNotifyWasher(int orderId, string washerName, string customerName, string carModel, string carNumber, string planName, string planPrice, string scheduleDate)
        {
            return EmailTemplates.BaseTemplate(
                "🚗 New Order Available",
                $@"
<p>Hello <strong>{washerName}</strong>,</p>
<p>A new car wash order is available. You can <span class='tag'>accept or decline</span> it from your dashboard.</p>
<table style='width:100%;border-collapse:collapse;margin:16px 0;'>
  <tr style='background:#f0fdf4;'>
    <td style='padding:10px;border:1px solid #d1fae5;font-weight:bold;'>Order ID</td>
    <td style='padding:10px;border:1px solid #d1fae5;'>#{orderId}</td>
  </tr>
  <tr>
    <td style='padding:10px;border:1px solid #d1fae5;font-weight:bold;'>Customer</td>
    <td style='padding:10px;border:1px solid #d1fae5;'>{customerName}</td>
  </tr>
  <tr style='background:#f0fdf4;'>
    <td style='padding:10px;border:1px solid #d1fae5;font-weight:bold;'>Car</td>
    <td style='padding:10px;border:1px solid #d1fae5;'>{carModel} ({carNumber})</td>
  </tr>
  <tr>
    <td style='padding:10px;border:1px solid #d1fae5;font-weight:bold;'>Service Plan</td>
    <td style='padding:10px;border:1px solid #d1fae5;'>{planName}</td>
  </tr>
  <tr style='background:#f0fdf4;'>
    <td style='padding:10px;border:1px solid #d1fae5;font-weight:bold;'>Price</td>
    <td style='padding:10px;border:1px solid #d1fae5;'>Rs. {planPrice}</td>
  </tr>
  <tr>
    <td style='padding:10px;border:1px solid #d1fae5;font-weight:bold;'>Scheduled Date</td>
    <td style='padding:10px;border:1px solid #d1fae5;'>{scheduleDate}</td>
  </tr>
</table>
<p>Please log in to your dashboard to accept or decline this order. 🌿</p>
"
            );
        }

        public static string OrderAcceptedToWasher(int orderId, string washerName, string customerName, string carModel, string carNumber, string planName, string scheduleDate)
        {
            return EmailTemplates.BaseTemplate(
                "✅ You Accepted an Order",
                $@"
<p>Hello <strong>{washerName}</strong>,</p>
<p>You have <span class='tag'>successfully accepted</span> the following order. Please be on time!</p>
<table style='width:100%;border-collapse:collapse;margin:16px 0;'>
  <tr style='background:#f0fdf4;'>
    <td style='padding:10px;border:1px solid #d1fae5;font-weight:bold;'>Order ID</td>
    <td style='padding:10px;border:1px solid #d1fae5;'>#{orderId}</td>
  </tr>
  <tr>
    <td style='padding:10px;border:1px solid #d1fae5;font-weight:bold;'>Customer</td>
    <td style='padding:10px;border:1px solid #d1fae5;'>{customerName}</td>
  </tr>
  <tr style='background:#f0fdf4;'>
    <td style='padding:10px;border:1px solid #d1fae5;font-weight:bold;'>Car</td>
    <td style='padding:10px;border:1px solid #d1fae5;'>{carModel} ({carNumber})</td>
  </tr>
  <tr>
    <td style='padding:10px;border:1px solid #d1fae5;font-weight:bold;'>Service Plan</td>
    <td style='padding:10px;border:1px solid #d1fae5;'>{planName}</td>
  </tr>
  <tr style='background:#f0fdf4;'>
    <td style='padding:10px;border:1px solid #d1fae5;font-weight:bold;'>Scheduled Date</td>
    <td style='padding:10px;border:1px solid #d1fae5;'>{scheduleDate}</td>
  </tr>
  <tr>
    <td style='padding:10px;border:1px solid #d1fae5;font-weight:bold;'>Status</td>
    <td style='padding:10px;border:1px solid #d1fae5;'>Accepted ✅</td>
  </tr>
</table>
<p>Thank you for your service. <strong>Green Car Wash</strong> 🌿</p>
"
            );
        }

        public static string AdminAssignedToWasher(int orderId, string washerName, string customerName, string carModel, string carNumber, string planName, string scheduleDate)
        {
            return EmailTemplates.BaseTemplate(
                "🚗 Order Assigned to You by Admin",
                $@"
<p>Hello <strong>{washerName}</strong>,</p>
<p>Admin has <span class='tag'>assigned an order to you</span>. Please be on time!</p>
<table style='width:100%;border-collapse:collapse;margin:16px 0;'>
  <tr style='background:#f0fdf4;'>
    <td style='padding:10px;border:1px solid #d1fae5;font-weight:bold;'>Order ID</td>
    <td style='padding:10px;border:1px solid #d1fae5;'>#{orderId}</td>
  </tr>
  <tr>
    <td style='padding:10px;border:1px solid #d1fae5;font-weight:bold;'>Customer</td>
    <td style='padding:10px;border:1px solid #d1fae5;'>{customerName}</td>
  </tr>
  <tr style='background:#f0fdf4;'>
    <td style='padding:10px;border:1px solid #d1fae5;font-weight:bold;'>Car</td>
    <td style='padding:10px;border:1px solid #d1fae5;'>{carModel} ({carNumber})</td>
  </tr>
  <tr>
    <td style='padding:10px;border:1px solid #d1fae5;font-weight:bold;'>Service Plan</td>
    <td style='padding:10px;border:1px solid #d1fae5;'>{planName}</td>
  </tr>
  <tr style='background:#f0fdf4;'>
    <td style='padding:10px;border:1px solid #d1fae5;font-weight:bold;'>Scheduled Date</td>
    <td style='padding:10px;border:1px solid #d1fae5;'>{scheduleDate}</td>
  </tr>
  <tr>
    <td style='padding:10px;border:1px solid #d1fae5;font-weight:bold;'>Status</td>
    <td style='padding:10px;border:1px solid #d1fae5;'>Assigned by Admin 🛡️</td>
  </tr>
</table>
<p>Thank you for your service. <strong>Green Car Wash</strong> 🌿</p>
"
            );
        }

        public static string OrderAcceptedToCustomer(int orderId, string customerName, string washerName, string carModel, string carNumber, string planName, string planPrice, string scheduleDate)
        {
            return EmailTemplates.BaseTemplate(
                "✅ Washer Accepted Your Order",
                $@"
<p>Dear <strong>{customerName}</strong>,</p>
<p>Your order has been <span class='tag'>accepted</span> by a washer. Here are your updated details:</p>
<table style='width:100%;border-collapse:collapse;margin:16px 0;'>
  <tr style='background:#f0fdf4;'>
    <td style='padding:10px;border:1px solid #d1fae5;font-weight:bold;'>Order ID</td>
    <td style='padding:10px;border:1px solid #d1fae5;'>#{orderId}</td>
  </tr>
  <tr>
    <td style='padding:10px;border:1px solid #d1fae5;font-weight:bold;'>Washer</td>
    <td style='padding:10px;border:1px solid #d1fae5;'>{washerName}</td>
  </tr>
  <tr style='background:#f0fdf4;'>
    <td style='padding:10px;border:1px solid #d1fae5;font-weight:bold;'>Car</td>
    <td style='padding:10px;border:1px solid #d1fae5;'>{carModel} ({carNumber})</td>
  </tr>
  <tr>
    <td style='padding:10px;border:1px solid #d1fae5;font-weight:bold;'>Service Plan</td>
    <td style='padding:10px;border:1px solid #d1fae5;'>{planName}</td>
  </tr>
  <tr style='background:#f0fdf4;'>
    <td style='padding:10px;border:1px solid #d1fae5;font-weight:bold;'>Price</td>
    <td style='padding:10px;border:1px solid #d1fae5;'>Rs. {planPrice}</td>
  </tr>
  <tr>
    <td style='padding:10px;border:1px solid #d1fae5;font-weight:bold;'>Scheduled Date</td>
    <td style='padding:10px;border:1px solid #d1fae5;'>{scheduleDate}</td>
  </tr>
  <tr style='background:#f0fdf4;'>
    <td style='padding:10px;border:1px solid #d1fae5;font-weight:bold;'>Status</td>
    <td style='padding:10px;border:1px solid #d1fae5;'>Accepted — Your washer is on the way! 🚗</td>
  </tr>
</table>
<p>Thank you for choosing <strong>Green Car Wash</strong> 🌱</p>
"
            );
        }

        public static string AdminAssignedToCustomer(int orderId, string customerName, string washerName, string scheduleDate)
        {
            return EmailTemplates.BaseTemplate(
                "✅ Washer Assigned by Admin",
                $@"
<p>Dear <strong>{customerName}</strong>,</p>
<p>Our admin has <span class='tag'>assigned a washer</span> to your order.</p>
<table style='width:100%;border-collapse:collapse;margin:16px 0;'>
  <tr style='background:#f0fdf4;'>
    <td style='padding:10px;border:1px solid #d1fae5;font-weight:bold;'>Order ID</td>
    <td style='padding:10px;border:1px solid #d1fae5;'>#{orderId}</td>
  </tr>
  <tr>
    <td style='padding:10px;border:1px solid #d1fae5;font-weight:bold;'>Assigned Washer</td>
    <td style='padding:10px;border:1px solid #d1fae5;'>{washerName}</td>
  </tr>
  <tr style='background:#f0fdf4;'>
    <td style='padding:10px;border:1px solid #d1fae5;font-weight:bold;'>Scheduled Date</td>
    <td style='padding:10px;border:1px solid #d1fae5;'>{scheduleDate}</td>
  </tr>
  <tr>
    <td style='padding:10px;border:1px solid #d1fae5;font-weight:bold;'>Status</td>
    <td style='padding:10px;border:1px solid #d1fae5;'>Assigned — Get ready! 🚗</td>
  </tr>
</table>
<p>Thank you for your patience. <strong>Green Car Wash</strong> 🌱</p>
"
            );
        }

        public static string OrderStatusChanged(int orderId, string status)
        {
            return EmailTemplates.BaseTemplate(
                $"✅ Order {status}",
                $@"
<p>Dear Customer,</p>
<p>Your order <strong>#{orderId}</strong> has been 
<span class='tag'>{status}</span>.</p>
<p>Thank you for choosing <strong>Green Car Wash</strong>.</p>
<p>We look forward to serving you again 🌱</p>
"
            );
        }

        public static string OrderCancelled(int orderId, string reason)
        {
            return EmailTemplates.BaseTemplate(
                "❌ Order Cancelled",
                $@"
<p>Dear Customer,</p>

<p>We regret to inform you that your order <strong>#{orderId}</strong> has been 
<span class='tag'>cancelled</span>.</p>

<p><strong>Reason:</strong> {reason}</p>

<p>We apologize for any inconvenience. Please feel free to schedule another order when a washer becomes available.</p>

<p>Thank you for your understanding. <strong>Green Car Wash</strong> 🌱</p>
"
            );
        }
    }
}

