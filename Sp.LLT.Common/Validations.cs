using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml;

namespace Sp.LLT.Common
{
    public class Validations
    {
        public static string ValidateInvoice(XmlDocument InputXML)
        {
            System.Text.StringBuilder sb = new StringBuilder();
            try
            {
                //CustomerUEN
                if (string.IsNullOrWhiteSpace(InputXML.SelectSingleNode("/*[local-name()='Invoice']/*[local-name()='CustomerUEN']")?.InnerText))
                {
                    sb.Append("CustomerUEN field is missing |");
                }

                //PaymentTermsCode
                if (string.IsNullOrWhiteSpace(InputXML.SelectSingleNode("/*[local-name()='Invoice']/*[local-name()='PaymentTermsCode']")?.InnerText))
                {
                    sb.Append("PaymentTermsCode field is missing |");
                }
            }
            catch (Exception ex)
            {
                sb.Append("Error:" + ex.Message);
            }
            return sb.ToString();
        }

        public static string ValidateCreditNote(XmlDocument InputXML)
        {
            System.Text.StringBuilder sb = new StringBuilder();
            try
            {
                //CustomerUEN
                if (string.IsNullOrWhiteSpace(InputXML.SelectSingleNode("/*[local-name()='CreditNote']/*[local-name()='BuyerUEN']")?.InnerText))
                {
                    sb.Append("CustomerUEN field is missing |");
                }
                //CustomerUEN
                if (string.IsNullOrWhiteSpace(InputXML.SelectSingleNode("/*[local-name()='CreditNote']/*[local-name()='OriginalInvoiceNumber']")?.InnerText))
                {
                    sb.Append("OriginalInvoiceNumber field is missing |");
                }
            }
            catch (Exception ex)
            {
                sb.Append("Error:" + ex.Message);
            }
            return sb.ToString();
        }
    }
}
