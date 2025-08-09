using System.Text.RegularExpressions;

namespace OCRSimple.Utility
{
    public class InvoiceTaxID
    {
        public static string isRuleWorked(string text)
        {
            if (text.Length < 13)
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

        public static string readInvoiceTaxID(string text)
        {
            string invoiceTaxID = null;

            if (true)
            {
                var invoiceTaxIDRegex = new Regex(@"纳税人识别号：(\d+)");
                var invoiceTaxIDMatch = invoiceTaxIDRegex.Match(text);
                invoiceTaxID = invoiceTaxIDMatch.Groups[1].Value;

                if (InvoiceTaxID.isRuleWorked(invoiceTaxID) != null)
                    return invoiceTaxID;
            }

            //2024.05.25 更新规则
            if (true)
            {
                int i = 5;

                while (i < text.Length && char.IsDigit(text[i]))
                {
                    i++;
                }

                invoiceTaxID = text.Substring(5, i - 5);

                if (InvoiceTaxID.isRuleWorked(invoiceTaxID) != null)
                    return invoiceTaxID;
            }

            return null;
        }
    }
}
