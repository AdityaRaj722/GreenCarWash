namespace GreenCarWash.Common.Email
{
    public static class EmailTemplates
    {
        public static string BaseTemplate(string title, string body)
        {
            return $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='UTF-8'>
    <style>
        body {{
            font-family: Arial, Helvetica, sans-serif;
            background-color: #f4f6f8;
            padding: 20px;
        }}
        .container {{
            max-width: 600px;
            background: #ffffff;
            margin: auto;
            border-radius: 8px;
            overflow: hidden;
            box-shadow: 0 2px 10px rgba(0,0,0,0.08);
        }}
        .header {{
            background-color: #2ecc71;
            color: #ffffff;
            padding: 20px;
            text-align: center;
            font-size: 24px;
        }}
        .content {{
            padding: 24px;
            color: #333333;
            line-height: 1.6;
        }}
        .highlight {{
            color: #2ecc71;
            font-weight: bold;
        }}
        .footer {{
            background: #f1f1f1;
            padding: 15px;
            text-align: center;
            font-size: 12px;
            color: #777777;
        }}
        .btn {{
            display: inline-block;
            margin-top: 20px;
            padding: 12px 18px;
            background-color: #2ecc71;
            color: #ffffff;
            text-decoration: none;
            border-radius: 6px;
            font-weight: bold;
        }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>{title}</div>
        <div class='content'>
            {body}
        </div>
        <div class='footer'>
            🌱 Green Car Wash • Eco-friendly car care<br/>
            Please do not reply to this email.
        </div>
    </div>
</body>
</html>";
        }
    }
}