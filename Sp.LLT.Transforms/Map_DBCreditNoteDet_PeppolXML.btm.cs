namespace Sp.LLT.Transforms {
    
    
    [Microsoft.XLANGs.BaseTypes.SchemaReference(@"Sp.LLT.Schemas.uspInvoiceDetails_TypedProcedure_dbo+InterfaceLLTInvoiceDetailsResponse", typeof(global::Sp.LLT.Schemas.uspInvoiceDetails_TypedProcedure_dbo.InterfaceLLTInvoiceDetailsResponse))]
    [Microsoft.XLANGs.BaseTypes.SchemaReference(@"Sp.LLT.Schemas.LLTPeppolCreditNote", typeof(global::Sp.LLT.Schemas.LLTPeppolCreditNote))]
    public sealed class Map_DBCreditNoteDet_PeppolXML : global::Microsoft.XLANGs.BaseTypes.TransformBase {
        
        private const string _strMap = @"<?xml version=""1.0"" encoding=""UTF-16""?>
<xsl:stylesheet xmlns:xsl=""http://www.w3.org/1999/XSL/Transform"" xmlns:msxsl=""urn:schemas-microsoft-com:xslt"" xmlns:var=""http://schemas.microsoft.com/BizTalk/2003/var"" exclude-result-prefixes=""msxsl var s1 s0 userCSharp"" version=""1.0"" xmlns:s0=""http://schemas.microsoft.com/Sql/2008/05/ProceduresResultSets/dbo/InterfaceLLTInvoiceDetails"" xmlns:ns0=""urn:oasis:names:specification:ubl:schema:xsd:CreditNote-2"" xmlns:cac=""urn:oasis:names:specification:ubl:schema:xsd:CommonAggregateComponents-2"" xmlns:s1=""http://schemas.microsoft.com/Sql/2008/05/TypedProcedures/dbo"" xmlns:cbc=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" xmlns:userCSharp=""http://schemas.microsoft.com/BizTalk/2003/userCSharp"">
  <xsl:output omit-xml-declaration=""yes"" method=""xml"" version=""1.0"" />
  <xsl:template match=""/"">
    <xsl:apply-templates select=""/s1:InterfaceLLTInvoiceDetailsResponse"" />
  </xsl:template>
  <xsl:template match=""/s1:InterfaceLLTInvoiceDetailsResponse"">
    <ns0:CreditNote>
      <xsl:if test=""s1:StoredProcedureResultSet0/s0:StoredProcedureResultSet0/s0:UBLVersionID"">
        <cbc:UBLVersionID>
          <xsl:value-of select=""s1:StoredProcedureResultSet0/s0:StoredProcedureResultSet0/s0:UBLVersionID/text()"" />
        </cbc:UBLVersionID>
      </xsl:if>
      <xsl:if test=""s1:StoredProcedureResultSet0/s0:StoredProcedureResultSet0/s0:CustomizationID"">
        <cbc:CustomizationID>
          <xsl:value-of select=""s1:StoredProcedureResultSet0/s0:StoredProcedureResultSet0/s0:CustomizationID/text()"" />
        </cbc:CustomizationID>
      </xsl:if>
      <xsl:if test=""s1:StoredProcedureResultSet0/s0:StoredProcedureResultSet0/s0:ProfileID"">
        <cbc:ProfileID>
          <xsl:value-of select=""s1:StoredProcedureResultSet0/s0:StoredProcedureResultSet0/s0:ProfileID/text()"" />
        </cbc:ProfileID>
      </xsl:if>
      <xsl:if test=""s1:StoredProcedureResultSet0/s0:StoredProcedureResultSet0/s0:InvoiceNumber"">
        <cbc:ID>
          <xsl:value-of select=""s1:StoredProcedureResultSet0/s0:StoredProcedureResultSet0/s0:InvoiceNumber"" />
        </cbc:ID>
      </xsl:if>
      <xsl:if test=""s1:StoredProcedureResultSet0/s0:StoredProcedureResultSet0/s0:UUID"">
        <cbc:UUID>
          <xsl:value-of select=""s1:StoredProcedureResultSet0/s0:StoredProcedureResultSet0/s0:UUID"" />
        </cbc:UUID>
      </xsl:if>
      <xsl:if test=""s1:StoredProcedureResultSet0/s0:StoredProcedureResultSet0/s0:IssueDate"">
        <cbc:IssueDate>
          <xsl:value-of select=""s1:StoredProcedureResultSet0/s0:StoredProcedureResultSet0/s0:IssueDate/text()"" />
        </cbc:IssueDate>
      </xsl:if>
      <xsl:if test=""s1:StoredProcedureResultSet0/s0:StoredProcedureResultSet0/s0:InvoiceTypeCode"">
        <cbc:CreditNoteTypeCode>
          <xsl:value-of select=""s1:StoredProcedureResultSet0/s0:StoredProcedureResultSet0/s0:InvoiceTypeCode/text()"" />
        </cbc:CreditNoteTypeCode>
      </xsl:if>
      <xsl:if test=""s1:StoredProcedureResultSet0/s0:StoredProcedureResultSet0/s0:InvoiceNote"">
        <cbc:Note>
          <xsl:value-of select=""s1:StoredProcedureResultSet0/s0:StoredProcedureResultSet0/s0:InvoiceNote/text()"" />
        </cbc:Note>
      </xsl:if>
      <xsl:if test=""s1:StoredProcedureResultSet0/s0:StoredProcedureResultSet0/s0:Currency"">
        <cbc:DocumentCurrencyCode>
          <xsl:value-of select=""s1:StoredProcedureResultSet0/s0:StoredProcedureResultSet0/s0:Currency/text()"" />
        </cbc:DocumentCurrencyCode>
      </xsl:if>
      <xsl:if test=""s1:StoredProcedureResultSet0/s0:StoredProcedureResultSet0/s0:BuyerRefNo"">
        <cbc:BuyerReference>
          <xsl:value-of select=""s1:StoredProcedureResultSet0/s0:StoredProcedureResultSet0/s0:BuyerRefNo/text()"" />
        </cbc:BuyerReference>
      </xsl:if>
      <xsl:if test=""s1:StoredProcedureResultSet0/s0:StoredProcedureResultSet0/s0:ExternalDocumentRef"">
        <cac:BillingReference>
          <cac:InvoiceDocumentReference>
            <cbc:ID>
              <xsl:value-of select=""s1:StoredProcedureResultSet0/s0:StoredProcedureResultSet0/s0:ExternalDocumentRef/text()"" />
            </cbc:ID>
          </cac:InvoiceDocumentReference>
        </cac:BillingReference>
      </xsl:if>
      <cac:AccountingSupplierParty>
        <cac:Party>
          <xsl:if test=""s1:StoredProcedureResultSet0/s0:StoredProcedureResultSet0/s0:SupplierPartyEndPointID"">
            <cbc:EndpointID schemeID=""0195"">
              <xsl:value-of select=""s1:StoredProcedureResultSet0/s0:StoredProcedureResultSet0/s0:SupplierPartyEndPointID/text()"" />
            </cbc:EndpointID>
          </xsl:if>
          <xsl:if test=""s1:StoredProcedureResultSet0/s0:StoredProcedureResultSet0/s0:SupplierPartyIdentificationID"">
            <cac:PartyIdentification>
              <cbc:ID schemeID=""0195"">
                <xsl:value-of select=""s1:StoredProcedureResultSet0/s0:StoredProcedureResultSet0/s0:SupplierPartyIdentificationID/text()"" />
              </cbc:ID>
            </cac:PartyIdentification>
          </xsl:if>
          <xsl:if test=""s1:StoredProcedureResultSet0/s0:StoredProcedureResultSet0/s0:SupplierPartyName"">
            <cac:PartyName>
              <cbc:Name>
                <xsl:value-of select=""s1:StoredProcedureResultSet0/s0:StoredProcedureResultSet0/s0:SupplierPartyName/text()"" />
              </cbc:Name>
            </cac:PartyName>
          </xsl:if>
          <cac:PostalAddress>
            <xsl:if test=""s1:StoredProcedureResultSet0/s0:StoredProcedureResultSet0/s0:SupplierAddress1"">
              <cbc:StreetName>
                <xsl:value-of select=""s1:StoredProcedureResultSet0/s0:StoredProcedureResultSet0/s0:SupplierAddress1/text()"" />
              </cbc:StreetName>
            </xsl:if>
            <xsl:if test=""s1:StoredProcedureResultSet0/s0:StoredProcedureResultSet0/s0:SupplierPostalcode"">
              <cbc:PostalZone>
                <xsl:value-of select=""s1:StoredProcedureResultSet0/s0:StoredProcedureResultSet0/s0:SupplierPostalcode/text()"" />
              </cbc:PostalZone>
            </xsl:if>
            <cac:AddressLine>
              <cbc:Line>Singapore</cbc:Line>
            </cac:AddressLine>
            <cac:Country>
              <cbc:IdentificationCode>SG</cbc:IdentificationCode>
            </cac:Country>
          </cac:PostalAddress>
          <xsl:if test=""s1:StoredProcedureResultSet0/s0:StoredProcedureResultSet0/s0:SupplierTaxSchemeCompID"">
            <cac:PartyTaxScheme>
              <cbc:CompanyID>
                <xsl:value-of select=""s1:StoredProcedureResultSet0/s0:StoredProcedureResultSet0/s0:SupplierTaxSchemeCompID/text()"" />
              </cbc:CompanyID>

              <xsl:if test=""s1:StoredProcedureResultSet0/s0:StoredProcedureResultSet0/s0:SupplierTaxSchemeID"">
                <cac:TaxScheme>
                  <cbc:ID>
                    <xsl:value-of select=""s1:StoredProcedureResultSet0/s0:StoredProcedureResultSet0/s0:SupplierTaxSchemeID/text()"" />
                  </cbc:ID>
                </cac:TaxScheme>
              </xsl:if>
            </cac:PartyTaxScheme>
          </xsl:if>
          <xsl:if test=""s1:StoredProcedureResultSet0/s0:StoredProcedureResultSet0/s0:SupplierLERegName"">
            <cac:PartyLegalEntity>
              <cbc:RegistrationName>
                <xsl:value-of select=""s1:StoredProcedureResultSet0/s0:StoredProcedureResultSet0/s0:SupplierLERegName/text()"" />
              </cbc:RegistrationName>
              <xsl:if test=""s1:StoredProcedureResultSet0/s0:StoredProcedureResultSet0/s0:SupplierLECompanyID"">
                <cbc:CompanyID>
                  <xsl:value-of select=""s1:StoredProcedureResultSet0/s0:StoredProcedureResultSet0/s0:SupplierLECompanyID/text()"" />
                </cbc:CompanyID>
              </xsl:if>
            </cac:PartyLegalEntity>
          </xsl:if>
          <xsl:if test=""s1:StoredProcedureResultSet0/s0:StoredProcedureResultSet0/s0:SupplierContactName"">
            <cac:Contact>
              <cbc:Name>
                <xsl:value-of select=""s1:StoredProcedureResultSet0/s0:StoredProcedureResultSet0/s0:SupplierContactName/text()"" />
              </cbc:Name>
              <xsl:if test=""s1:StoredProcedureResultSet0/s0:StoredProcedureResultSet0/s0:SupplierContactEmail"">
                <cbc:ElectronicMail>
                  <xsl:value-of select=""s1:StoredProcedureResultSet0/s0:StoredProcedureResultSet0/s0:SupplierContactEmail/text()"" />
                </cbc:ElectronicMail>
              </xsl:if>
            </cac:Contact>
          </xsl:if>
        </cac:Party>
      </cac:AccountingSupplierParty>
      <cac:AccountingCustomerParty>
        <cac:Party>
          <xsl:if test=""s1:StoredProcedureResultSet0/s0:StoredProcedureResultSet0/s0:CustomerPartyEndPointID"">
            <cbc:EndpointID schemeID=""0195"">
              <xsl:value-of select=""s1:StoredProcedureResultSet0/s0:StoredProcedureResultSet0/s0:CustomerPartyEndPointID/text()"" />
            </cbc:EndpointID>
          </xsl:if>
          <xsl:if test=""s1:StoredProcedureResultSet0/s0:StoredProcedureResultSet0/s0:CustomerPartyIdentificationID"">
            <cac:PartyIdentification>
              <cbc:ID schemeID=""0195"">
                <xsl:value-of select=""s1:StoredProcedureResultSet0/s0:StoredProcedureResultSet0/s0:CustomerPartyIdentificationID/text()"" />
              </cbc:ID>
            </cac:PartyIdentification>
          </xsl:if>
          <xsl:if test=""s1:StoredProcedureResultSet0/s0:StoredProcedureResultSet0/s0:CustomerPartyName"">
            <cac:PartyName>
              <cbc:Name>
                <xsl:value-of select=""s1:StoredProcedureResultSet0/s0:StoredProcedureResultSet0/s0:CustomerPartyName/text()"" />
              </cbc:Name>
            </cac:PartyName>
          </xsl:if>
          <cac:PostalAddress>
            <xsl:if test=""s1:StoredProcedureResultSet0/s0:StoredProcedureResultSet0/s0:CustomerAddress"">
              <cbc:StreetName>
                <xsl:value-of select=""s1:StoredProcedureResultSet0/s0:StoredProcedureResultSet0/s0:CustomerAddress/text()"" />
              </cbc:StreetName>
            </xsl:if>
            <xsl:if test=""s1:StoredProcedureResultSet0/s0:StoredProcedureResultSet0/s0:CustomerPostalcode"">
              <cbc:PostalZone>
                <xsl:value-of select=""s1:StoredProcedureResultSet0/s0:StoredProcedureResultSet0/s0:CustomerPostalcode/text()"" />
              </cbc:PostalZone>
            </xsl:if>
            <cac:Country>
              <cbc:IdentificationCode>SG</cbc:IdentificationCode>
            </cac:Country>
          </cac:PostalAddress>
          <xsl:if test=""s1:StoredProcedureResultSet0/s0:StoredProcedureResultSet0/s0:CustomerLERegName"">
            <cac:PartyLegalEntity>
              <cbc:RegistrationName>
                <xsl:value-of select=""s1:StoredProcedureResultSet0/s0:StoredProcedureResultSet0/s0:CustomerLERegName/text()"" />
              </cbc:RegistrationName>
            </cac:PartyLegalEntity>
          </xsl:if>
            <xsl:if test=""normalize-space(s1:StoredProcedureResultSet0/s0:StoredProcedureResultSet0/s0:CustomerContactName) != ''"">
            <cac:Contact>
              <cbc:Name>
                <xsl:value-of select=""s1:StoredProcedureResultSet0/s0:StoredProcedureResultSet0/s0:CustomerContactName/text()"" />
              </cbc:Name>
              <xsl:if test=""s1:StoredProcedureResultSet0/s0:StoredProcedureResultSet0/s0:CustomerContactEmail"">
                <cbc:ElectronicMail>
                  <xsl:value-of select=""s1:StoredProcedureResultSet0/s0:StoredProcedureResultSet0/s0:CustomerContactEmail/text()"" />
                </cbc:ElectronicMail>
              </xsl:if>
            </cac:Contact>
          </xsl:if>
        </cac:Party>
      </cac:AccountingCustomerParty>
      <!--<xsl:if test=""s1:StoredProcedureResultSet0/s0:StoredProcedureResultSet0/s0:PaymentMeans"">
        <cac:PaymentMeans>
          <cbc:PaymentMeansCode>
            <xsl:value-of select=""s1:StoredProcedureResultSet0/s0:StoredProcedureResultSet0/s0:PaymentMeans/text()"" />
          </cbc:PaymentMeansCode>
        </cac:PaymentMeans>
      </xsl:if>-->
      <xsl:if test=""s1:StoredProcedureResultSet0/s0:StoredProcedureResultSet0/s0:PaymentTerms"">
        <cac:PaymentTerms>
          <cbc:Note>
            <xsl:value-of select=""s1:StoredProcedureResultSet0/s0:StoredProcedureResultSet0/s0:PaymentTerms/text()"" />
          </cbc:Note>
        </cac:PaymentTerms>
      </xsl:if>
      <xsl:if test=""s1:StoredProcedureResultSet0/s0:StoredProcedureResultSet0/s0:TaxTotalAmount"">
        <cac:TaxTotal>
          <cbc:TaxAmount>
            <xsl:attribute name=""currencyID"">
              <xsl:value-of select=""s1:StoredProcedureResultSet0/s0:StoredProcedureResultSet0/s0:Currency/text()"" />
            </xsl:attribute>
            <xsl:value-of select=""s1:StoredProcedureResultSet0/s0:StoredProcedureResultSet0/s0:TaxTotalAmount/text()"" />
          </cbc:TaxAmount>
          <cac:TaxSubtotal>
            <cbc:TaxableAmount>
              <xsl:attribute name=""currencyID"">
                <xsl:value-of select=""s1:StoredProcedureResultSet0/s0:StoredProcedureResultSet0/s0:Currency/text()"" />
              </xsl:attribute>
              <xsl:value-of select=""s1:StoredProcedureResultSet0/s0:StoredProcedureResultSet0/s0:TotalExclGST/text()"" />
            </cbc:TaxableAmount>
            <cbc:TaxAmount>
              <xsl:attribute name=""currencyID"">
                <xsl:value-of select=""s1:StoredProcedureResultSet0/s0:StoredProcedureResultSet0/s0:Currency/text()"" />
              </xsl:attribute>
              <xsl:value-of select=""s1:StoredProcedureResultSet0/s0:StoredProcedureResultSet0/s0:TaxTotalAmount/text()"" />
            </cbc:TaxAmount>
            <cac:TaxCategory>
              <cbc:ID>
                <xsl:value-of select=""s1:StoredProcedureResultSet1/s0:StoredProcedureResultSet1/s0:TaxCategoryCode/text()"" />
              </cbc:ID>
              <cbc:Percent>
                <xsl:value-of select=""s1:StoredProcedureResultSet1/s0:StoredProcedureResultSet1/s0:GSTPercent/text()"" />
              </cbc:Percent>
              <cac:TaxScheme>
                <cbc:ID>
                  <xsl:value-of select=""s1:StoredProcedureResultSet1/s0:StoredProcedureResultSet1/s0:TaxSchemeID/text()"" />
                </cbc:ID>
              </cac:TaxScheme>
            </cac:TaxCategory>
          </cac:TaxSubtotal>
        </cac:TaxTotal>
      </xsl:if>
      <cac:LegalMonetaryTotal>
        <xsl:if test=""s1:StoredProcedureResultSet0/s0:StoredProcedureResultSet0/s0:TotalExclGST"">
          <cbc:LineExtensionAmount>
            <xsl:attribute name=""currencyID"">
              <xsl:value-of select=""s1:StoredProcedureResultSet0/s0:StoredProcedureResultSet0/s0:Currency/text()"" />
            </xsl:attribute>
            <xsl:value-of select=""s1:StoredProcedureResultSet0/s0:StoredProcedureResultSet0/s0:TotalExclGST/text()"" />
          </cbc:LineExtensionAmount>
        </xsl:if>
        <xsl:if test=""s1:StoredProcedureResultSet0/s0:StoredProcedureResultSet0/s0:TotalExclGST"">
          <cbc:TaxExclusiveAmount>
            <xsl:attribute name=""currencyID"">
              <xsl:value-of select=""s1:StoredProcedureResultSet0/s0:StoredProcedureResultSet0/s0:Currency/text()"" />
            </xsl:attribute>
            <xsl:value-of select=""s1:StoredProcedureResultSet0/s0:StoredProcedureResultSet0/s0:TotalExclGST/text()"" />
          </cbc:TaxExclusiveAmount>
        </xsl:if>
        <xsl:if test=""s1:StoredProcedureResultSet0/s0:StoredProcedureResultSet0/s0:TotalInclGST"">
          <cbc:TaxInclusiveAmount>
            <xsl:attribute name=""currencyID"">
              <xsl:value-of select=""s1:StoredProcedureResultSet0/s0:StoredProcedureResultSet0/s0:Currency/text()"" />
            </xsl:attribute>
            <xsl:value-of select=""s1:StoredProcedureResultSet0/s0:StoredProcedureResultSet0/s0:TotalInclGST/text()"" />
          </cbc:TaxInclusiveAmount>
        </xsl:if>
        <xsl:if test=""s1:StoredProcedureResultSet0/s0:StoredProcedureResultSet0/s0:PayableAmount"">
          <cbc:PayableAmount>
            <xsl:attribute name=""currencyID"">
              <xsl:value-of select=""s1:StoredProcedureResultSet0/s0:StoredProcedureResultSet0/s0:Currency/text()"" />
            </xsl:attribute>
            <xsl:value-of select=""s1:StoredProcedureResultSet0/s0:StoredProcedureResultSet0/s0:PayableAmount/text()"" />
          </cbc:PayableAmount>
        </xsl:if>
      </cac:LegalMonetaryTotal>

      <xsl:for-each select=""s1:StoredProcedureResultSet1/s0:StoredProcedureResultSet1"">
        <cac:CreditNoteLine>
          <cbc:ID>
            <xsl:if test=""s0:LineNumber"">
              <xsl:value-of select=""s0:LineNumber/text()"" />
            </xsl:if>
          </cbc:ID>
          <xsl:if test=""s0:ItemDescription"">
            <cbc:Note>
              <xsl:value-of select=""s0:ItemDescription/text()"" />
            </cbc:Note>
          </xsl:if>
          <cbc:CreditedQuantity>
            <xsl:if test=""s0:UOM"">
              <xsl:attribute name=""unitCode"">
                <xsl:value-of select=""s0:UOM/text()"" />
              </xsl:attribute>
            </xsl:if>
            <xsl:if test=""s0:Quantity"">
              <xsl:value-of select=""s0:Quantity/text()"" />
            </xsl:if>
          </cbc:CreditedQuantity>
          <cbc:LineExtensionAmount>
            <xsl:attribute name=""currencyID"">
              <xsl:value-of select=""../../s1:StoredProcedureResultSet0/s0:StoredProcedureResultSet0/s0:Currency/text()"" />
            </xsl:attribute>
            <xsl:if test=""s0:LineExtensionAmount"">
              <xsl:value-of select=""s0:LineExtensionAmount/text()"" />
            </xsl:if>
          </cbc:LineExtensionAmount>
          <cac:OrderLineReference>
            <cbc:LineID>
              <xsl:if test=""s0:LineNumber"">
                <xsl:value-of select=""s0:LineNumber/text()"" />
              </xsl:if>
            </cbc:LineID>
          </cac:OrderLineReference>
          <cac:Item>
            <xsl:if test=""s0:ItemDescription"">
              <cbc:Description>
                <xsl:value-of select=""s0:ItemDescription/text()"" />
              </cbc:Description>
            </xsl:if>
            <xsl:if test=""s0:ItemDescription"">
              <cbc:Name>
                <xsl:value-of select=""s0:ItemDescription/text()"" />
              </cbc:Name>
            </xsl:if>
            <cac:ClassifiedTaxCategory>
              <cbc:ID>
                <xsl:if test=""s0:TaxCategoryCode"">
                  <xsl:value-of select=""s0:TaxCategoryCode/text()"" />
                </xsl:if>
              </cbc:ID>
              <xsl:if test=""s0:GSTPercent"">
                <cbc:Percent>
                  <xsl:value-of select=""s0:GSTPercent/text()"" />
                </cbc:Percent>
              </xsl:if>
              <cac:TaxScheme>
                <cbc:ID>
                  <xsl:if test=""s0:TaxSchemeID"">
                    <xsl:value-of select=""s0:TaxSchemeID/text()"" />
                  </xsl:if>
                </cbc:ID>
              </cac:TaxScheme>
            </cac:ClassifiedTaxCategory>
          </cac:Item>
          <cac:Price>
            <cbc:PriceAmount>
              <xsl:attribute name=""currencyID"">
                <xsl:value-of select=""../../s1:StoredProcedureResultSet0/s0:StoredProcedureResultSet0/s0:Currency/text()"" />
              </xsl:attribute>
              <xsl:if test=""s0:UnitPrice"">
                <xsl:value-of select=""s0:UnitPrice/text()"" />
              </xsl:if>
            </cbc:PriceAmount>
          </cac:Price>
        </cac:CreditNoteLine>
      </xsl:for-each>
    </ns0:CreditNote>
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
        
        private const string _strSrcSchemasList0 = @"Sp.LLT.Schemas.uspInvoiceDetails_TypedProcedure_dbo+InterfaceLLTInvoiceDetailsResponse";
        
        private const global::Sp.LLT.Schemas.uspInvoiceDetails_TypedProcedure_dbo.InterfaceLLTInvoiceDetailsResponse _srcSchemaTypeReference0 = null;
        
        private const string _strTrgSchemasList0 = @"Sp.LLT.Schemas.LLTPeppolCreditNote";
        
        private const global::Sp.LLT.Schemas.LLTPeppolCreditNote _trgSchemaTypeReference0 = null;
        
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
                _SrcSchemas[0] = @"Sp.LLT.Schemas.uspInvoiceDetails_TypedProcedure_dbo+InterfaceLLTInvoiceDetailsResponse";
                return _SrcSchemas;
            }
        }
        
        public override string[] TargetSchemas {
            get {
                string[] _TrgSchemas = new string [1];
                _TrgSchemas[0] = @"Sp.LLT.Schemas.LLTPeppolCreditNote";
                return _TrgSchemas;
            }
        }
    }
}
