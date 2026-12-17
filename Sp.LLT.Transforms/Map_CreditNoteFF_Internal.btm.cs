namespace Sp.LLT.Transforms {
    
    
    [Microsoft.XLANGs.BaseTypes.SchemaReference(@"Sp.LLT.Schemas.CreditNoteFF", typeof(global::Sp.LLT.Schemas.CreditNoteFF))]
    [Microsoft.XLANGs.BaseTypes.SchemaReference(@"Sp.LLT.Schemas.CreditNoteInternal", typeof(global::Sp.LLT.Schemas.CreditNoteInternal))]
    public sealed class Map_CreditNoteFF_Internal : global::Microsoft.XLANGs.BaseTypes.TransformBase {
        
        private const string _strMap = @"<?xml version=""1.0"" encoding=""UTF-16""?>
<xsl:stylesheet xmlns:xsl=""http://www.w3.org/1999/XSL/Transform"" xmlns:msxsl=""urn:schemas-microsoft-com:xslt"" xmlns:var=""http://schemas.microsoft.com/BizTalk/2003/var"" exclude-result-prefixes=""msxsl var s0 userCSharp"" version=""1.0"" xmlns:s0=""http://Sp.LLT.Schemas.CreditNoteFF"" xmlns:userCSharp=""http://schemas.microsoft.com/BizTalk/2003/userCSharp"">
  <xsl:output omit-xml-declaration=""yes"" method=""xml"" version=""1.0"" />
  <xsl:template match=""/"">
    <xsl:apply-templates select=""/s0:CreditNoteFF"" />
  </xsl:template>
  <xsl:template match=""/s0:CreditNoteFF"">
    <CreditNotes>
      <!-- Loop through all HDR records -->
      <xsl:for-each select=""CreditNotes[normalize-space(Section) = 'HDR']"">
        <!--<xsl:for-each select=""InvoiceHeader"">-->
        <xsl:variable name=""varSection"" select=""string(Section/text())"" />
        <!--<xsl:if test=""$varSection = 'HDR'"">-->
        <xsl:variable name=""cnNo"" select=""normalize-space(CreditNoteNumber/text())"" />
        <CreditNote>
          <CreditNoteNumber>
            <xsl:value-of select=""$cnNo""/>
          </CreditNoteNumber>
          <IssueDate>
            <xsl:value-of select=""IssueDate/text()"" />
          </IssueDate>
          <TaxPointDate>
            <xsl:value-of select=""TaxPointDate/text()"" />
          </TaxPointDate>
          <OriginalInvoiceNumber>
            <xsl:value-of select=""OriginalInvoiceNumber/text()"" />
          </OriginalInvoiceNumber>
          <CreditReason>
            <xsl:value-of select=""CreditReason/text()"" />
          </CreditReason>
          <SellerName>
            <xsl:value-of select=""SellerName/text()"" />
          </SellerName>
          <SellerUEN>
            <xsl:value-of select=""SellerUEN/text()"" />
          </SellerUEN>
          <SellerGSTRegNo>
            <xsl:value-of select=""SellerGSTRegNo/text()"" />
          </SellerGSTRegNo>
          <BuyerName>
            <xsl:value-of select=""BuyerName/text()"" />
          </BuyerName>
          <BuyerUEN>
            <xsl:value-of select=""BuyerUEN/text()"" />
          </BuyerUEN>
          <BuyerGSTRegNo>
            <xsl:value-of select=""BuyerGSTRegNo/text()"" />
          </BuyerGSTRegNo>
          <BuyerContactName>
            <xsl:value-of select=""BuyerContactName/text()"" />
          </BuyerContactName>
          <BuyerContactEmail>
            <xsl:value-of select=""BuyerContactEmail/text()"" />
          </BuyerContactEmail>
          <SupplierContactName>
            <xsl:value-of select=""SupplierContactName/text()"" />
          </SupplierContactName>
          <SupplierContactEmail>
            <xsl:value-of select=""SupplierContactEmail/text()"" />
          </SupplierContactEmail>
          <Currency>
            <xsl:value-of select=""Currency/text()"" />
          </Currency>
          <LineExtensionAmount_Total>
            <xsl:value-of select=""LineExtensionAmount_Total/text()"" />
          </LineExtensionAmount_Total>
          <TaxExclusiveAmount_Total>
            <xsl:value-of select=""TaxExclusiveAmount_Total/text()"" />
          </TaxExclusiveAmount_Total>
          <TaxInclusiveAmount_Total>
            <xsl:value-of select=""TaxInclusiveAmount_Total/text()"" />
          </TaxInclusiveAmount_Total>
          <TaxTotalAmount>
            <xsl:value-of select=""TaxTotalAmount/text()"" />
          </TaxTotalAmount>
          <PayableAmount>
            <xsl:value-of select=""PayableAmount/text()"" />
          </PayableAmount>
          <InterfaceFileName>NA</InterfaceFileName>
          <InterfaceStatus>NA</InterfaceStatus>
          <InterfaceMessage>NA</InterfaceMessage>
          <Lines>
            <!-- Find all LIN records that belong to this HDR -->
            <xsl:for-each select=""../CreditNotes[normalize-space(Section)='LIN' and normalize-space(CreditNoteNumber)=$cnNo]"">
              <Line>
                <LineNumber>
                  <xsl:value-of select=""LineNumber/text()"" />
                </LineNumber>
                <ItemDescription>
                  <xsl:value-of select=""ItemDescription/text()"" />
                </ItemDescription>
                <Quantity>
                  <xsl:value-of select=""Quantity/text()"" />
                </Quantity>
                <UOM>
                  <xsl:value-of select=""UOM/text()"" />
                </UOM>
                <UnitPrice>
                  <xsl:value-of select=""UnitPrice/text()"" />
                </UnitPrice>
                <LineExtensionAmount>
                  <xsl:value-of select=""LineExtensionAmount/text()"" />
                </LineExtensionAmount>
                <GSTPercent>
                  <xsl:value-of select=""GSTPercent/text()"" />
                </GSTPercent>
                <GSTAmount>
                  <xsl:value-of select=""GSTAmount/text()"" />
                </GSTAmount>
                <TaxCategoryCode>
                  <xsl:value-of select=""TaxCategoryCode/text()"" />
                </TaxCategoryCode>
              </Line>
            </xsl:for-each>
          </Lines>
        </CreditNote>
      </xsl:for-each>
    </CreditNotes>
  </xsl:template>
  <msxsl:script language=""C#"" implements-prefix=""userCSharp"">
    <![CDATA[
public string StringConcat()
{
   return """";
}



]]>
  </msxsl:script>
</xsl:stylesheet>";
        
        private const int _useXSLTransform = 0;
        
        private const string _strArgList = @"<ExtensionObjects />";
        
        private const string _strSrcSchemasList0 = @"Sp.LLT.Schemas.CreditNoteFF";
        
        private const global::Sp.LLT.Schemas.CreditNoteFF _srcSchemaTypeReference0 = null;
        
        private const string _strTrgSchemasList0 = @"Sp.LLT.Schemas.CreditNoteInternal";
        
        private const global::Sp.LLT.Schemas.CreditNoteInternal _trgSchemaTypeReference0 = null;
        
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
                _SrcSchemas[0] = @"Sp.LLT.Schemas.CreditNoteFF";
                return _SrcSchemas;
            }
        }
        
        public override string[] TargetSchemas {
            get {
                string[] _TrgSchemas = new string [1];
                _TrgSchemas[0] = @"Sp.LLT.Schemas.CreditNoteInternal";
                return _TrgSchemas;
            }
        }
    }
}
