namespace Sp.LLT.Transforms {
    
    
    [Microsoft.XLANGs.BaseTypes.SchemaReference(@"Sp.LLT.Schemas.InvoiceFF", typeof(global::Sp.LLT.Schemas.InvoiceFF))]
    [Microsoft.XLANGs.BaseTypes.SchemaReference(@"Sp.LLT.Schemas.InvoiceXML", typeof(global::Sp.LLT.Schemas.InvoiceXML))]
    public sealed class Map_InvoiceFF_InvoiceInternal : global::Microsoft.XLANGs.BaseTypes.TransformBase {
        
        private const string _strMap = @"<?xml version=""1.0"" encoding=""UTF-16""?>
<xsl:stylesheet xmlns:xsl=""http://www.w3.org/1999/XSL/Transform"" xmlns:msxsl=""urn:schemas-microsoft-com:xslt"" xmlns:var=""http://schemas.microsoft.com/BizTalk/2003/var"" exclude-result-prefixes=""msxsl var s0 userCSharp"" version=""1.0"" xmlns:ns0=""http://Sp.LLT.Schemas.InvoiceXML"" xmlns:s0=""http://Sp.LLT.Schemas.InvoiceFF"" xmlns:userCSharp=""http://schemas.microsoft.com/BizTalk/2003/userCSharp"">
  <xsl:output omit-xml-declaration=""yes"" method=""xml"" version=""1.0"" />
  <xsl:template match=""/"">
    <xsl:apply-templates select=""/s0:InvoiceFF"" />
  </xsl:template>
  <xsl:template match=""/s0:InvoiceFF"">
    <ns0:Invoices>
      <!-- Loop through all HDR records -->
      <xsl:for-each select=""InvoiceHeader[translate(Section, '&#x0D;&#x0A;', '') = 'HDR']"">
        <!--<xsl:for-each select=""InvoiceHeader"">-->
        <xsl:variable name=""varSection"" select=""string(Section/text())"" />
        <!--<xsl:if test=""$varSection = 'HDR'"">-->
        <Invoice>
          <SellerName>
            <xsl:value-of select=""SellerName/text()"" />
          </SellerName>
          <SellerUEN>
            <xsl:value-of select=""SellerUEN/text()"" />
          </SellerUEN>
          <SellerGSTRegNo>
            <xsl:value-of select=""SellerGSTRegNo/text()"" />
          </SellerGSTRegNo>
          <InvoiceNumber>
            <xsl:value-of select=""InvoiceNumber/text()"" />
          </InvoiceNumber>
          <IssueDate>
            <xsl:value-of select=""IssueDate/text()"" />
          </IssueDate>
          <DocumentDate>
            <xsl:value-of select=""DocumentDate/text()"" />
          </DocumentDate>
          <DueDate>
            <xsl:value-of select=""DueDate/text()"" />
          </DueDate>
          <PaymentTermsCode>
            <xsl:value-of select=""PaymentTermsCode/text()"" />
          </PaymentTermsCode>
          <InvoiceNote>
            <xsl:value-of select=""InvoiceNote/text()"" />
          </InvoiceNote>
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
          <CustomerName>
            <xsl:value-of select=""CustomerName/text()"" />
          </CustomerName>
          <CustomerAddress>
            <xsl:value-of select=""CustomerAddress/text()"" />
          </CustomerAddress>
          <CustomerUEN>
            <xsl:value-of select=""CustomerUEN/text()"" />
          </CustomerUEN>
          <CustomerGSTRegNo>
            <xsl:value-of select=""CustomerGSTRegNo/text()"" />
          </CustomerGSTRegNo>
          <CustomerGroup>
            <xsl:value-of select=""CustomerGroup/text()"" />
          </CustomerGroup>
          <ExternalDocumentRef>
            <xsl:value-of select=""substring(ExternalDocumentRef/text(),1,50)"" />
          </ExternalDocumentRef>
          <PaymentMeans>
            <xsl:value-of select=""PaymentMeans/text()"" />
          </PaymentMeans>
          <Currency>
            <xsl:value-of select=""Currency/text()"" />
          </Currency>
          <TotalExclGST>
            <xsl:value-of select=""TotalExclGST/text()"" />
          </TotalExclGST>
          <TotalInclGST>
            <xsl:value-of select=""TotalInclGST/text()"" />
          </TotalInclGST>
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
            <xsl:for-each select=""//InvoiceHeader[Section='LIN' and InvoiceNumber=current()/InvoiceNumber]"">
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
                <LineAmountInclGST>
                  <xsl:value-of select=""LineAmountInclGST/text()"" />
                </LineAmountInclGST>
                <GSTAmount>
                  <xsl:value-of select=""GSTAmount/text()"" />
                </GSTAmount>
                <GSTPercent>
                  <xsl:value-of select=""GSTPercent/text()"" />
                </GSTPercent>
                <TaxCategoryCode>
                  <xsl:value-of select=""TaxCategoryCode/text()"" />
                </TaxCategoryCode>
              </Line>
            </xsl:for-each>
          </Lines>
        </Invoice>
        <!--</xsl:if>-->
      </xsl:for-each>
    </ns0:Invoices>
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
        
        private const string _strSrcSchemasList0 = @"Sp.LLT.Schemas.InvoiceFF";
        
        private const global::Sp.LLT.Schemas.InvoiceFF _srcSchemaTypeReference0 = null;
        
        private const string _strTrgSchemasList0 = @"Sp.LLT.Schemas.InvoiceXML";
        
        private const global::Sp.LLT.Schemas.InvoiceXML _trgSchemaTypeReference0 = null;
        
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
                _SrcSchemas[0] = @"Sp.LLT.Schemas.InvoiceFF";
                return _SrcSchemas;
            }
        }
        
        public override string[] TargetSchemas {
            get {
                string[] _TrgSchemas = new string [1];
                _TrgSchemas[0] = @"Sp.LLT.Schemas.InvoiceXML";
                return _TrgSchemas;
            }
        }
    }
}
