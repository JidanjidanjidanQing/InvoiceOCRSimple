using System.Text.RegularExpressions;

namespace OCRSimple.Utility
{
    public class InvoiceName
    {
        public static string isRuleWorked(string text)
        {
            if (text.Length < 10)
            {
                return null;
            }

            int i = 0;
            while (i < text.Length)
            {
                if (!char.IsDigit(text[i]))
                    return null;
                i++;
            }

            return text;
        }

        public static string readInvoiceName(string text)
        {
            string invoiceName = null;

            if (true)
            {
                var invoiceNameRegex = new Regex(@"名称：(\d+)");
                var invoiceNameMatch = invoiceNameRegex.Match(text);
                invoiceName = invoiceNameMatch.Groups[1].Value;

                if (InvoiceName.isRuleWorked(invoiceName) != null)
                    return invoiceName;
            }

            //2024.05.25 更新规则
            if (true)
            {
                int i = 5;

                while (i < text.Length && char.IsDigit(text[i]))
                {
                    i++;
                }

                invoiceName = text.Substring(5, i - 5);

                if (InvoiceName.isRuleWorked(invoiceName) != null)
                    return invoiceName;
            }

            return null;
        }
    }
}
