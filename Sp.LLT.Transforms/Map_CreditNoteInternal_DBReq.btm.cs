namespace Sp.LLT.Transforms {
    
    
    [Microsoft.XLANGs.BaseTypes.SchemaReference(@"Sp.LLT.Schemas.CreditNoteInternalSingle", typeof(global::Sp.LLT.Schemas.CreditNoteInternalSingle))]
    [Microsoft.XLANGs.BaseTypes.SchemaReference(@"Sp.LLT.Schemas.uspLLTInvInsert_TypedProcedure_dbo+InterfaceLLTInvoiceInsert", typeof(global::Sp.LLT.Schemas.uspLLTInvInsert_TypedProcedure_dbo.InterfaceLLTInvoiceInsert))]
    public sealed class Map_CreditNoteInternal_DBReq : global::Microsoft.XLANGs.BaseTypes.TransformBase {
        
        private const string _strMap = @"<?xml version=""1.0"" encoding=""UTF-16""?>
<xsl:stylesheet xmlns:xsl=""http://www.w3.org/1999/XSL/Transform"" xmlns:msxsl=""urn:schemas-microsoft-com:xslt"" xmlns:var=""http://schemas.microsoft.com/BizTalk/2003/var"" exclude-result-prefixes=""msxsl var userCSharp"" version=""1.0"" xmlns:ns4=""http://schemas.microsoft.com/Sql/2008/05/ProceduresResultSets/dbo/InterfaceLLTInvoiceInsert"" xmlns:ns0=""http://schemas.microsoft.com/Sql/2008/05/TypedProcedures/dbo"" xmlns:ns3=""http://schemas.microsoft.com/Sql/2008/05/Types/TableTypes/dbo"" xmlns:userCSharp=""http://schemas.microsoft.com/BizTalk/2003/userCSharp"">
  <xsl:output omit-xml-declaration=""yes"" method=""xml"" version=""1.0"" />
  <xsl:template match=""/"">
    <xsl:apply-templates select=""/CreditNote"" />
  </xsl:template>
  <xsl:template match=""/CreditNote"">
    <ns0:InterfaceLLTInvoiceInsert>
      <ns0:InvHeaderType>
        <ns3:InvoiceHeaderTableType>
          <ns3:DocumentType>CreditNote</ns3:DocumentType>
          <ns3:InvoiceNumber>
            <xsl:value-of select=""substring(CreditNoteNumber/text(),1,50)"" />
          </ns3:InvoiceNumber>
          <ns3:SellerName>
            <xsl:value-of select=""SellerName/text()"" />
          </ns3:SellerName>
          <ns3:SellerUEN>
            <xsl:value-of select=""SellerUEN/text()"" />
          </ns3:SellerUEN>
          <ns3:SellerGSTRegNo>
            <xsl:value-of select=""SellerGSTRegNo/text()"" />
          </ns3:SellerGSTRegNo>
          <ns3:IssueDate>
            <xsl:value-of select=""IssueDate/text()"" />
          </ns3:IssueDate>
          <ns3:DocumentDate>
            <xsl:value-of select=""TaxPointDate/text()"" />
          </ns3:DocumentDate>
          <ns3:DueDate>
            <xsl:value-of select=""TaxPointDate/text()"" />
          </ns3:DueDate>
          <ns3:PaymentTermsCode>NA</ns3:PaymentTermsCode>
          <ns3:InvoiceNote>
            <xsl:value-of select=""CreditReason/text()"" />
          </ns3:InvoiceNote>
          <ns3:BuyerContactName>
            <xsl:value-of select=""BuyerContactName/text()"" />
          </ns3:BuyerContactName>
          <ns3:BuyerContactEmail>
            <xsl:value-of select=""BuyerContactEmail/text()"" />
          </ns3:BuyerContactEmail>
          <ns3:SupplierContactName>
            <xsl:value-of select=""SupplierContactName/text()"" />
          </ns3:SupplierContactName>
          <ns3:SupplierContactEmail>
            <xsl:value-of select=""SupplierContactEmail/text()"" />
          </ns3:SupplierContactEmail>
          <ns3:CustomerName>
            <xsl:value-of select=""BuyerName/text()"" />
          </ns3:CustomerName>
          <ns3:CustomerAddress>NA</ns3:CustomerAddress>
          <ns3:CustomerUEN>
            <xsl:value-of select=""substring(BuyerUEN/text(),1,50)"" />
          </ns3:CustomerUEN>
          <ns3:CustomerGSTRegNo>
            <xsl:value-of select=""BuyerGSTRegNo/text()"" />
          </ns3:CustomerGSTRegNo>
          <ns3:CustomerGroup>NA</ns3:CustomerGroup>
          <ns3:ExternalDocumentRef>
            <xsl:value-of select=""OriginalInvoiceNumber/text()"" />
          </ns3:ExternalDocumentRef>
          <ns3:Currency>
            <xsl:value-of select=""Currency/text()"" />
          </ns3:Currency>
         <ns3:TotalExclGST>
            <xsl:value-of select=""TaxExclusiveAmount_Total/text()"" />
          </ns3:TotalExclGST>
          <ns3:TotalInclGST>
            <xsl:value-of select=""TaxInclusiveAmount_Total/text()"" />
          </ns3:TotalInclGST>
          <ns3:TaxTotalAmount>
            <xsl:value-of select=""TaxTotalAmount/text()"" />
          </ns3:TaxTotalAmount>
          <ns3:PayableAmount>
            <xsl:value-of select=""PayableAmount/text()"" />
          </ns3:PayableAmount>
          <ns3:InterfaceFileName>
            <xsl:value-of select=""InterfaceFileName/text()"" />
          </ns3:InterfaceFileName>
          <ns3:InterfaceStatus>
            <xsl:value-of select=""InterfaceStatus/text()"" />
          </ns3:InterfaceStatus>
          <ns3:InterfaceMessage>
            <xsl:value-of select=""InterfaceMessage/text()"" />
          </ns3:InterfaceMessage>
        </ns3:InvoiceHeaderTableType>
      </ns0:InvHeaderType>
      <ns0:InvDetailsType>
        <xsl:for-each select=""Lines/Line"">
          <ns3:InvoiceDetailsTableType>
            <ns3:LineNumber>
              <xsl:value-of select=""LineNumber/text()"" />
            </ns3:LineNumber>
            <ns3:ItemDescription>
              <xsl:value-of select=""ItemDescription/text()"" />
            </ns3:ItemDescription>
            <ns3:Quantity>
              <xsl:value-of select=""substring(Quantity/text(),1,20)"" />
            </ns3:Quantity>
            <ns3:UOM>
              <xsl:value-of select=""substring(UOM/text(),1,20)"" />
            </ns3:UOM>
            <ns3:UnitPrice>
              <xsl:value-of select=""substring(UnitPrice/text(),1,50)"" />
            </ns3:UnitPrice>
            <ns3:LineExtensionAmount>
              <xsl:value-of select=""substring(LineExtensionAmount/text(),1,50)"" />
            </ns3:LineExtensionAmount>
             <ns3:LineAmountInclGST>0.00</ns3:LineAmountInclGST>
            <ns3:GSTAmount>
              <xsl:value-of select=""substring(GSTAmount/text(),1,50)"" />
            </ns3:GSTAmount>
            <ns3:GSTPercent>
              <xsl:value-of select=""substring(GSTPercent/text(),1,50)"" />
            </ns3:GSTPercent>
            <ns3:TaxCategoryCode>
              <xsl:value-of select=""TaxCategoryCode/text()"" />
            </ns3:TaxCategoryCode>
          </ns3:InvoiceDetailsTableType>
        </xsl:for-each>
      </ns0:InvDetailsType>
    </ns0:InterfaceLLTInvoiceInsert>
  </xsl:template>
  <msxsl:script language=""C#"" implements-prefix=""userCSharp""><![CDATA[
public string StringConcat()
{
   return """";
}



]]></msxsl:script>
</xsl:stylesheet>";
        
        private const int _useXSLTransform = 0;
        
        private const string _strArgList = @"<ExtensionObjects />";
        
        private const string _strSrcSchemasList0 = @"Sp.LLT.Schemas.CreditNoteInternalSingle";
        
        private const global::Sp.LLT.Schemas.CreditNoteInternalSingle _srcSchemaTypeReference0 = null;
        
        private const string _strTrgSchemasList0 = @"Sp.LLT.Schemas.uspLLTInvInsert_TypedProcedure_dbo+InterfaceLLTInvoiceInsert";
        
        private const global::Sp.LLT.Schemas.uspLLTInvInsert_TypedProcedure_dbo.InterfaceLLTInvoiceInsert _trgSchemaTypeReference0 = null;
        
        public override string XmlContent {
            get {
                return _strMap;
            }
        }
        
        public override int UseXSLTransform {
            get {
                return _useXSLTransform;
            }
        }
        
        public override string XsltArgumentListContent {
            get {
                return _strArgList;
            }
        }
        
        public override string[] SourceSchemas {
            get {
                string[] _SrcSchemas = new string [1];
                _SrcSchemas[0] = @"Sp.LLT.Schemas.CreditNoteInternalSingle";
                return _SrcSchemas;
            }
        }
        
        public override string[] TargetSchemas {
            get {
                string[] _TrgSchemas = new string [1];
                _TrgSchemas[0] = @"Sp.LLT.Schemas.uspLLTInvInsert_TypedProcedure_dbo+InterfaceLLTInvoiceInsert";
                return _TrgSchemas;
            }
        }
    }
}
