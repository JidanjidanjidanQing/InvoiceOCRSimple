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

            //int i = 0;
            //while (i < text.Length)
            //{
            //    if (!char.IsDigit(text[i]))
            //        return null;
            //    i++;
            //}

            return text;
        }

        public static string readInvoiceName(string text)
        {
            string invoiceName = null;

            if (true)
            {
                var invoiceNameRegex = new Regex(@"名称：(.+有限公司)");
                var invoiceNameMatch = invoiceNameRegex.Match(text);
                invoiceName = invoiceNameMatch.Groups[1].Value;

                if (InvoiceName.isRuleWorked(invoiceName) != null)
                    return invoiceName;
            }

            return null;
        }
    }
}
