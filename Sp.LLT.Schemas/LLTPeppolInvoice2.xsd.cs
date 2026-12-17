namespace Sp.LLT.Schemas {
    using Microsoft.XLANGs.BaseTypes;
    
    
    [global::System.CodeDom.Compiler.GeneratedCodeAttribute("Microsoft.BizTalk.Schema.Compiler", "3.0.1.0")]
    [global::System.Diagnostics.DebuggerNonUserCodeAttribute()]
    [global::System.Runtime.CompilerServices.CompilerGeneratedAttribute()]
    [SchemaType(SchemaTypeEnum.Document)]
    [System.SerializableAttribute()]
    [SchemaRoots(new string[] {@"InvoicePeriod", @"OrderReference", @"BillingReference", @"DespatchDocumentReference", @"ReceiptDocumentReference", @"OriginatorDocumentReference", @"ContractDocumentReference", @"AdditionalDocumentReference", @"ProjectReference", @"AccountingSupplierParty", @"AccountingCustomerParty", @"PayeeParty", @"TaxRepresentativeParty", @"Delivery", @"PaymentMeans", @"PaymentTerms", @"TaxTotal", @"LegalMonetaryTotal", @"InvoiceLine"})]
    [Microsoft.XLANGs.BaseTypes.SchemaReference(@"Sp.LLT.Schemas.LLTPeppolInvoice1", typeof(global::Sp.LLT.Schemas.LLTPeppolInvoice1))]
    public sealed class LLTPeppolInvoice2 : Microsoft.XLANGs.BaseTypes.SchemaBase {
        
        [System.NonSerializedAttribute()]
        private static object _rawSchema;
        
        [System.NonSerializedAttribute()]
        private const string _strSchema = @"<?xml version=""1.0"" encoding=""utf-16""?>
<xs:schema xmlns:b=""http://schemas.microsoft.com/BizTalk/2003"" xmlns:tns=""urn:oasis:names:specification:ubl:schema:xsd:CommonAggregateComponents-2"" attributeFormDefault=""unqualified"" elementFormDefault=""qualified"" targetNamespace=""urn:oasis:names:specification:ubl:schema:xsd:CommonAggregateComponents-2"" xmlns:xs=""http://www.w3.org/2001/XMLSchema"">
  <xs:import schemaLocation=""Sp.LLT.Schemas.LLTPeppolInvoice1"" namespace=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" />
  <xs:annotation>
    <xs:appinfo>
      <references xmlns=""http://schemas.microsoft.com/BizTalk/2003"">
        <reference targetNamespace=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" />
      </references>
    </xs:appinfo>
  </xs:annotation>
  <xs:element name=""InvoicePeriod"">
    <xs:complexType>
      <xs:sequence>
        <xs:element xmlns:q1=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q1:StartDate"" />
        <xs:element xmlns:q2=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q2:EndDate"" />
      </xs:sequence>
    </xs:complexType>
  </xs:element>
  <xs:element name=""OrderReference"">
    <xs:complexType>
      <xs:sequence>
        <xs:element xmlns:q3=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q3:ID"" />
        <xs:element xmlns:q4=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q4:SalesOrderID"" />
      </xs:sequence>
    </xs:complexType>
  </xs:element>
  <xs:element name=""BillingReference"">
    <xs:complexType>
      <xs:sequence>
        <xs:element name=""InvoiceDocumentReference"">
          <xs:complexType>
            <xs:sequence>
              <xs:element xmlns:q5=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q5:ID"" />
              <xs:element xmlns:q6=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q6:IssueDate"" />
            </xs:sequence>
          </xs:complexType>
        </xs:element>
      </xs:sequence>
    </xs:complexType>
  </xs:element>
  <xs:element name=""DespatchDocumentReference"">
    <xs:complexType>
      <xs:sequence>
        <xs:element xmlns:q7=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q7:ID"" />
      </xs:sequence>
    </xs:complexType>
  </xs:element>
  <xs:element name=""ReceiptDocumentReference"">
    <xs:complexType>
      <xs:sequence>
        <xs:element xmlns:q8=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q8:ID"" />
      </xs:sequence>
    </xs:complexType>
  </xs:element>
  <xs:element name=""OriginatorDocumentReference"">
    <xs:complexType>
      <xs:sequence>
        <xs:element xmlns:q9=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q9:ID"" />
      </xs:sequence>
    </xs:complexType>
  </xs:element>
  <xs:element name=""ContractDocumentReference"">
    <xs:complexType>
      <xs:sequence>
        <xs:element xmlns:q10=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q10:ID"" />
      </xs:sequence>
    </xs:complexType>
  </xs:element>
  <xs:element name=""AdditionalDocumentReference"">
    <xs:complexType>
      <xs:sequence>
        <xs:element xmlns:q11=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q11:ID"" />
        <xs:element xmlns:q12=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" minOccurs=""0"" ref=""q12:DocumentTypeCode"" />
        <xs:element xmlns:q13=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" minOccurs=""0"" ref=""q13:DocumentDescription"" />
        <xs:element minOccurs=""0"" name=""Attachment"">
          <xs:complexType>
            <xs:sequence>
              <xs:element xmlns:q14=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" minOccurs=""0"" ref=""q14:EmbeddedDocumentBinaryObject"" />
              <xs:element minOccurs=""0"" name=""ExternalReference"">
                <xs:complexType>
                  <xs:sequence>
                    <xs:element xmlns:q15=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q15:URI"" />
                  </xs:sequence>
                </xs:complexType>
              </xs:element>
            </xs:sequence>
          </xs:complexType>
        </xs:element>
      </xs:sequence>
    </xs:complexType>
  </xs:element>
  <xs:element name=""ProjectReference"">
    <xs:complexType>
      <xs:sequence>
        <xs:element xmlns:q16=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q16:ID"" />
      </xs:sequence>
    </xs:complexType>
  </xs:element>
  <xs:element name=""AccountingSupplierParty"">
    <xs:complexType>
      <xs:sequence>
        <xs:element name=""Party"">
          <xs:complexType>
            <xs:sequence>
              <xs:element xmlns:q17=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q17:EndpointID"" />
              <xs:element name=""PartyIdentification"">
                <xs:complexType>
                  <xs:sequence>
                    <xs:element xmlns:q18=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q18:ID"" />
                  </xs:sequence>
                </xs:complexType>
              </xs:element>
              <xs:element name=""PartyName"">
                <xs:complexType>
                  <xs:sequence>
                    <xs:element xmlns:q19=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q19:Name"" />
                  </xs:sequence>
                </xs:complexType>
              </xs:element>
              <xs:element name=""PostalAddress"">
                <xs:complexType>
                  <xs:sequence>
                    <xs:element xmlns:q20=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q20:StreetName"" />
                    <xs:element xmlns:q21=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q21:AdditionalStreetName"" />
                    <xs:element xmlns:q22=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q22:CityName"" />
                    <xs:element xmlns:q23=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q23:PostalZone"" />
                    <xs:element xmlns:q24=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q24:CountrySubentity"" />
                    <xs:element name=""AddressLine"">
                      <xs:complexType>
                        <xs:sequence>
                          <xs:element xmlns:q25=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q25:Line"" />
                        </xs:sequence>
                      </xs:complexType>
                    </xs:element>
                    <xs:element name=""Country"">
                      <xs:complexType>
                        <xs:sequence>
                          <xs:element xmlns:q26=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q26:IdentificationCode"" />
                        </xs:sequence>
                      </xs:complexType>
                    </xs:element>
                  </xs:sequence>
                </xs:complexType>
              </xs:element>
              <xs:element name=""PartyTaxScheme"">
                <xs:complexType>
                  <xs:sequence>
                    <xs:element xmlns:q27=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q27:CompanyID"" />
                    <xs:element name=""TaxScheme"">
                      <xs:complexType>
                        <xs:sequence>
                          <xs:element xmlns:q28=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q28:ID"" />
                        </xs:sequence>
                      </xs:complexType>
                    </xs:element>
                  </xs:sequence>
                </xs:complexType>
              </xs:element>
              <xs:element name=""PartyLegalEntity"">
                <xs:complexType>
                  <xs:sequence>
                    <xs:element xmlns:q29=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q29:RegistrationName"" />
                    <xs:element xmlns:q30=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q30:CompanyID"" />
                  </xs:sequence>
                </xs:complexType>
              </xs:element>
              <xs:element name=""Contact"">
                <xs:complexType>
                  <xs:sequence>
                    <xs:element xmlns:q31=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q31:Name"" />
                    <xs:element xmlns:q32=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q32:Telephone"" />
                    <xs:element xmlns:q33=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q33:ElectronicMail"" />
                  </xs:sequence>
                </xs:complexType>
              </xs:element>
            </xs:sequence>
          </xs:complexType>
        </xs:element>
      </xs:sequence>
    </xs:complexType>
  </xs:element>
  <xs:element name=""AccountingCustomerParty"">
    <xs:complexType>
      <xs:sequence>
        <xs:element name=""Party"">
          <xs:complexType>
            <xs:sequence>
              <xs:element xmlns:q34=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q34:EndpointID"" />
              <xs:element name=""PartyIdentification"">
                <xs:complexType>
                  <xs:sequence>
                    <xs:element xmlns:q35=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q35:ID"" />
                  </xs:sequence>
                </xs:complexType>
              </xs:element>
              <xs:element name=""PartyName"">
                <xs:complexType>
                  <xs:sequence>
                    <xs:element xmlns:q36=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q36:Name"" />
                  </xs:sequence>
                </xs:complexType>
              </xs:element>
              <xs:element name=""PostalAddress"">
                <xs:complexType>
                  <xs:sequence>
                    <xs:element xmlns:q37=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q37:StreetName"" />
                    <xs:element xmlns:q38=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q38:AdditionalStreetName"" />
                    <xs:element xmlns:q39=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q39:CityName"" />
                    <xs:element xmlns:q40=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q40:PostalZone"" />
                    <xs:element xmlns:q41=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q41:CountrySubentity"" />
                    <xs:element name=""AddressLine"">
                      <xs:complexType>
                        <xs:sequence>
                          <xs:element xmlns:q42=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q42:Line"" />
                        </xs:sequence>
                      </xs:complexType>
                    </xs:element>
                    <xs:element name=""Country"">
                      <xs:complexType>
                        <xs:sequence>
                          <xs:element xmlns:q43=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q43:IdentificationCode"" />
                        </xs:sequence>
                      </xs:complexType>
                    </xs:element>
                  </xs:sequence>
                </xs:complexType>
              </xs:element>
              <xs:element name=""PartyLegalEntity"">
                <xs:complexType>
                  <xs:sequence>
                    <xs:element xmlns:q44=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q44:RegistrationName"" />
                  </xs:sequence>
                </xs:complexType>
              </xs:element>
              <xs:element name=""Contact"">
                <xs:complexType>
                  <xs:sequence>
                    <xs:element xmlns:q45=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q45:Name"" />
                    <xs:element xmlns:q46=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q46:Telephone"" />
                    <xs:element xmlns:q47=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q47:ElectronicMail"" />
                  </xs:sequence>
                </xs:complexType>
              </xs:element>
            </xs:sequence>
          </xs:complexType>
        </xs:element>
      </xs:sequence>
    </xs:complexType>
  </xs:element>
  <xs:element name=""PayeeParty"">
    <xs:complexType>
      <xs:sequence>
        <xs:element name=""PartyIdentification"">
          <xs:complexType>
            <xs:sequence>
              <xs:element xmlns:q48=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q48:ID"" />
            </xs:sequence>
          </xs:complexType>
        </xs:element>
        <xs:element name=""PartyName"">
          <xs:complexType>
            <xs:sequence>
              <xs:element xmlns:q49=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q49:Name"" />
            </xs:sequence>
          </xs:complexType>
        </xs:element>
        <xs:element name=""PartyLegalEntity"">
          <xs:complexType>
            <xs:sequence>
              <xs:element xmlns:q50=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q50:CompanyID"" />
            </xs:sequence>
          </xs:complexType>
        </xs:element>
      </xs:sequence>
    </xs:complexType>
  </xs:element>
  <xs:element name=""TaxRepresentativeParty"">
    <xs:complexType>
      <xs:sequence>
        <xs:element name=""PartyName"">
          <xs:complexType>
            <xs:sequence>
              <xs:element xmlns:q51=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q51:Name"" />
            </xs:sequence>
          </xs:complexType>
        </xs:element>
        <xs:element name=""PostalAddress"">
          <xs:complexType>
            <xs:sequence>
              <xs:element xmlns:q52=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q52:StreetName"" />
              <xs:element xmlns:q53=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q53:AdditionalStreetName"" />
              <xs:element xmlns:q54=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q54:CityName"" />
              <xs:element xmlns:q55=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q55:PostalZone"" />
              <xs:element xmlns:q56=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q56:CountrySubentity"" />
              <xs:element name=""AddressLine"">
                <xs:complexType>
                  <xs:sequence>
                    <xs:element xmlns:q57=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q57:Line"" />
                  </xs:sequence>
                </xs:complexType>
              </xs:element>
              <xs:element name=""Country"">
                <xs:complexType>
                  <xs:sequence>
                    <xs:element xmlns:q58=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q58:IdentificationCode"" />
                  </xs:sequence>
                </xs:complexType>
              </xs:element>
            </xs:sequence>
          </xs:complexType>
        </xs:element>
        <xs:element name=""PartyTaxScheme"">
          <xs:complexType>
            <xs:sequence>
              <xs:element xmlns:q59=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q59:CompanyID"" />
              <xs:element name=""TaxScheme"">
                <xs:complexType>
                  <xs:sequence>
                    <xs:element xmlns:q60=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q60:ID"" />
                  </xs:sequence>
                </xs:complexType>
              </xs:element>
            </xs:sequence>
          </xs:complexType>
        </xs:element>
      </xs:sequence>
    </xs:complexType>
  </xs:element>
  <xs:element name=""Delivery"">
    <xs:complexType>
      <xs:sequence>
        <xs:element xmlns:q61=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q61:ActualDeliveryDate"" />
        <xs:element name=""DeliveryLocation"">
          <xs:complexType>
            <xs:sequence>
              <xs:element xmlns:q62=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q62:ID"" />
              <xs:element name=""Address"">
                <xs:complexType>
                  <xs:sequence>
                    <xs:element xmlns:q63=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q63:StreetName"" />
                    <xs:element xmlns:q64=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q64:AdditionalStreetName"" />
                    <xs:element xmlns:q65=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q65:CityName"" />
                    <xs:element xmlns:q66=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q66:PostalZone"" />
                    <xs:element xmlns:q67=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q67:CountrySubentity"" />
                    <xs:element name=""AddressLine"">
                      <xs:complexType>
                        <xs:sequence>
                          <xs:element xmlns:q68=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q68:Line"" />
                        </xs:sequence>
                      </xs:complexType>
                    </xs:element>
                    <xs:element name=""Country"">
                      <xs:complexType>
                        <xs:sequence>
                          <xs:element xmlns:q69=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q69:IdentificationCode"" />
                        </xs:sequence>
                      </xs:complexType>
                    </xs:element>
                  </xs:sequence>
                </xs:complexType>
              </xs:element>
            </xs:sequence>
          </xs:complexType>
        </xs:element>
        <xs:element name=""DeliveryParty"">
          <xs:complexType>
            <xs:sequence>
              <xs:element name=""PartyName"">
                <xs:complexType>
                  <xs:sequence>
                    <xs:element xmlns:q70=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q70:Name"" />
                  </xs:sequence>
                </xs:complexType>
              </xs:element>
            </xs:sequence>
          </xs:complexType>
        </xs:element>
      </xs:sequence>
    </xs:complexType>
  </xs:element>
  <xs:element name=""PaymentMeans"">
    <xs:complexType>
      <xs:sequence>
        <xs:element xmlns:q71=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q71:PaymentMeansCode"" />
        <xs:element xmlns:q72=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q72:PaymentID"" />
        <xs:element name=""PayeeFinancialAccount"">
          <xs:complexType>
            <xs:sequence>
              <xs:element xmlns:q73=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q73:ID"" />
              <xs:element xmlns:q74=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q74:Name"" />
              <xs:element name=""FinancialInstitutionBranch"">
                <xs:complexType>
                  <xs:sequence>
                    <xs:element xmlns:q75=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q75:ID"" />
                  </xs:sequence>
                </xs:complexType>
              </xs:element>
            </xs:sequence>
          </xs:complexType>
        </xs:element>
      </xs:sequence>
    </xs:complexType>
  </xs:element>
  <xs:element name=""PaymentTerms"">
    <xs:complexType>
      <xs:sequence>
        <xs:element xmlns:q76=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q76:Note"" />
      </xs:sequence>
    </xs:complexType>
  </xs:element>
  <xs:element name=""TaxTotal"">
    <xs:complexType>
      <xs:sequence>
        <xs:element xmlns:q77=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q77:TaxAmount"" />
        <xs:element name=""TaxSubtotal"">
          <xs:complexType>
            <xs:sequence>
              <xs:element xmlns:q78=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q78:TaxableAmount"" />
              <xs:element xmlns:q79=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q79:TaxAmount"" />
              <xs:element name=""TaxCategory"">
                <xs:complexType>
                  <xs:sequence>
                    <xs:element xmlns:q80=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q80:ID"" />
                    <xs:element xmlns:q81=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q81:Percent"" />
                    <xs:element name=""TaxScheme"">
                      <xs:complexType>
                        <xs:sequence>
                          <xs:element xmlns:q82=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q82:ID"" />
                        </xs:sequence>
                      </xs:complexType>
                    </xs:element>
                  </xs:sequence>
                </xs:complexType>
              </xs:element>
            </xs:sequence>
          </xs:complexType>
        </xs:element>
      </xs:sequence>
    </xs:complexType>
  </xs:element>
  <xs:element name=""LegalMonetaryTotal"">
    <xs:complexType>
      <xs:sequence>
        <xs:element xmlns:q83=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q83:LineExtensionAmount"" />
        <xs:element xmlns:q84=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q84:TaxExclusiveAmount"" />
        <xs:element xmlns:q85=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q85:TaxInclusiveAmount"" />
        <xs:element xmlns:q86=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q86:AllowanceTotalAmount"" />
        <xs:element xmlns:q87=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q87:ChargeTotalAmount"" />
        <xs:element xmlns:q88=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q88:PrepaidAmount"" />
        <xs:element xmlns:q89=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q89:PayableRoundingAmount"" />
        <xs:element xmlns:q90=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q90:PayableAmount"" />
      </xs:sequence>
    </xs:complexType>
  </xs:element>
  <xs:element name=""InvoiceLine"">
    <xs:complexType>
      <xs:sequence>
        <xs:element xmlns:q91=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q91:ID"" />
        <xs:element xmlns:q92=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" minOccurs=""0"" ref=""q92:Note"" />
        <xs:element xmlns:q93=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q93:InvoicedQuantity"" />
        <xs:element xmlns:q94=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q94:LineExtensionAmount"" />
        <xs:element xmlns:q95=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" minOccurs=""0"" ref=""q95:AccountingCost"" />
        <xs:element minOccurs=""0"" name=""InvoicePeriod"">
          <xs:complexType>
            <xs:sequence>
              <xs:element xmlns:q96=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q96:StartDate"" />
              <xs:element xmlns:q97=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q97:EndDate"" />
            </xs:sequence>
          </xs:complexType>
        </xs:element>
        <xs:element minOccurs=""0"" name=""OrderLineReference"">
          <xs:complexType>
            <xs:sequence>
              <xs:element xmlns:q98=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q98:LineID"" />
            </xs:sequence>
          </xs:complexType>
        </xs:element>
        <xs:element minOccurs=""0"" name=""DocumentReference"">
          <xs:complexType>
            <xs:sequence>
              <xs:element xmlns:q99=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q99:ID"" />
              <xs:element xmlns:q100=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q100:DocumentTypeCode"" />
            </xs:sequence>
          </xs:complexType>
        </xs:element>
        <xs:element name=""AllowanceCharge"">
          <xs:complexType>
            <xs:sequence>
              <xs:element xmlns:q101=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q101:ChargeIndicator"" />
              <xs:element xmlns:q102=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q102:AllowanceChargeReasonCode"" />
              <xs:element xmlns:q103=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q103:AllowanceChargeReason"" />
              <xs:element xmlns:q104=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q104:MultiplierFactorNumeric"" />
              <xs:element xmlns:q105=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q105:Amount"" />
              <xs:element xmlns:q106=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q106:BaseAmount"" />
            </xs:sequence>
          </xs:complexType>
        </xs:element>
        <xs:element name=""Item"">
          <xs:complexType>
            <xs:sequence>
              <xs:element xmlns:q107=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q107:Name"" />
              <xs:element name=""SellersItemIdentification"">
                <xs:complexType>
                  <xs:sequence>
                    <xs:element xmlns:q108=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q108:ID"" />
                  </xs:sequence>
                </xs:complexType>
              </xs:element>
              <xs:element name=""StandardItemIdentification"">
                <xs:complexType>
                  <xs:sequence>
                    <xs:element xmlns:q109=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q109:ID"" />
                  </xs:sequence>
                </xs:complexType>
              </xs:element>
              <xs:element name=""OriginCountry"">
                <xs:complexType>
                  <xs:sequence>
                    <xs:element xmlns:q110=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q110:IdentificationCode"" />
                  </xs:sequence>
                </xs:complexType>
              </xs:element>
              <xs:element name=""CommodityClassification"">
                <xs:complexType>
                  <xs:sequence>
                    <xs:element xmlns:q111=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q111:ItemClassificationCode"" />
                  </xs:sequence>
                </xs:complexType>
              </xs:element>
              <xs:element name=""ClassifiedTaxCategory"">
                <xs:complexType>
                  <xs:sequence>
                    <xs:element xmlns:q112=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q112:ID"" />
                    <xs:element xmlns:q113=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q113:Percent"" />
                    <xs:element name=""TaxScheme"">
                      <xs:complexType>
                        <xs:sequence>
                          <xs:element xmlns:q114=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q114:ID"" />
                        </xs:sequence>
                      </xs:complexType>
                    </xs:element>
                  </xs:sequence>
                </xs:complexType>
              </xs:element>
              <xs:element minOccurs=""0"" name=""AdditionalItemProperty"">
                <xs:complexType>
                  <xs:sequence>
                    <xs:element xmlns:q115=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q115:Name"" />
                    <xs:element xmlns:q116=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q116:Value"" />
                  </xs:sequence>
                </xs:complexType>
              </xs:element>
            </xs:sequence>
          </xs:complexType>
        </xs:element>
        <xs:element name=""Price"">
          <xs:complexType>
            <xs:sequence>
              <xs:element xmlns:q117=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q117:PriceAmount"" />
              <xs:element xmlns:q118=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" ref=""q118:BaseQuantity"" />
            </xs:sequence>
          </xs:complexType>
        </xs:element>
      </xs:sequence>
    </xs:complexType>
  </xs:element>
</xs:schema>";
        
        public LLTPeppolInvoice2() {
        }
        
        public override string XmlContent {
            get {
                return _strSchema;
            }
        }
        
        public override string[] RootNodes {
            get {
                string[] _RootElements = new string [19];
                _RootElements[0] = "InvoicePeriod";
                _RootElements[1] = "OrderReference";
                _RootElements[2] = "BillingReference";
                _RootElements[3] = "DespatchDocumentReference";
                _RootElements[4] = "ReceiptDocumentReference";
                _RootElements[5] = "OriginatorDocumentReference";
                _RootElements[6] = "ContractDocumentReference";
                _RootElements[7] = "AdditionalDocumentReference";
                _RootElements[8] = "ProjectReference";
                _RootElements[9] = "AccountingSupplierParty";
                _RootElements[10] = "AccountingCustomerParty";
                _RootElements[11] = "PayeeParty";
                _RootElements[12] = "TaxRepresentativeParty";
                _RootElements[13] = "Delivery";
                _RootElements[14] = "PaymentMeans";
                _RootElements[15] = "PaymentTerms";
                _RootElements[16] = "TaxTotal";
                _RootElements[17] = "LegalMonetaryTotal";
                _RootElements[18] = "InvoiceLine";
                return _RootElements;
            }
        }
        
        protected override object RawSchema {
            get {
                return _rawSchema;
            }
            set {
                _rawSchema = value;
            }
        }
        
        [Schema(@"urn:oasis:names:specification:ubl:schema:xsd:CommonAggregateComponents-2",@"InvoicePeriod")]
        [System.SerializableAttribute()]
        [SchemaRoots(new string[] {@"InvoicePeriod"})]
        public sealed class InvoicePeriod : Microsoft.XLANGs.BaseTypes.SchemaBase {
            
            [System.NonSerializedAttribute()]
            private static object _rawSchema;
            
            public InvoicePeriod() {
            }
            
            public override string XmlContent {
                get {
                    return _strSchema;
                }
            }
            
            public override string[] RootNodes {
                get {
                    string[] _RootElements = new string [1];
                    _RootElements[0] = "InvoicePeriod";
                    return _RootElements;
                }
            }
            
            protected override object RawSchema {
                get {
                    return _rawSchema;
                }
                set {
                    _rawSchema = value;
                }
            }
        }
        
        [Schema(@"urn:oasis:names:specification:ubl:schema:xsd:CommonAggregateComponents-2",@"OrderReference")]
        [System.SerializableAttribute()]
        [SchemaRoots(new string[] {@"OrderReference"})]
        public sealed class OrderReference : Microsoft.XLANGs.BaseTypes.SchemaBase {
            
            [System.NonSerializedAttribute()]
            private static object _rawSchema;
            
            public OrderReference() {
            }
            
            public override string XmlContent {
                get {
                    return _strSchema;
                }
            }
            
            public override string[] RootNodes {
                get {
                    string[] _RootElements = new string [1];
                    _RootElements[0] = "OrderReference";
                    return _RootElements;
                }
            }
            
            protected override object RawSchema {
                get {
                    return _rawSchema;
                }
                set {
                    _rawSchema = value;
                }
            }
        }
        
        [Schema(@"urn:oasis:names:specification:ubl:schema:xsd:CommonAggregateComponents-2",@"BillingReference")]
        [System.SerializableAttribute()]
        [SchemaRoots(new string[] {@"BillingReference"})]
        public sealed class BillingReference : Microsoft.XLANGs.BaseTypes.SchemaBase {
            
            [System.NonSerializedAttribute()]
            private static object _rawSchema;
            
            public BillingReference() {
            }
            
            public override string XmlContent {
                get {
                    return _strSchema;
                }
            }
            
            public override string[] RootNodes {
                get {
                    string[] _RootElements = new string [1];
                    _RootElements[0] = "BillingReference";
                    return _RootElements;
                }
            }
            
            protected override object RawSchema {
                get {
                    return _rawSchema;
                }
                set {
                    _rawSchema = value;
                }
            }
        }
        
        [Schema(@"urn:oasis:names:specification:ubl:schema:xsd:CommonAggregateComponents-2",@"DespatchDocumentReference")]
        [System.SerializableAttribute()]
        [SchemaRoots(new string[] {@"DespatchDocumentReference"})]
        public sealed class DespatchDocumentReference : Microsoft.XLANGs.BaseTypes.SchemaBase {
            
            [System.NonSerializedAttribute()]
            private static object _rawSchema;
            
            public DespatchDocumentReference() {
            }
            
            public override string XmlContent {
                get {
                    return _strSchema;
                }
            }
            
            public override string[] RootNodes {
                get {
                    string[] _RootElements = new string [1];
                    _RootElements[0] = "DespatchDocumentReference";
                    return _RootElements;
                }
            }
            
            protected override object RawSchema {
                get {
                    return _rawSchema;
                }
                set {
                    _rawSchema = value;
                }
            }
        }
        
        [Schema(@"urn:oasis:names:specification:ubl:schema:xsd:CommonAggregateComponents-2",@"ReceiptDocumentReference")]
        [System.SerializableAttribute()]
        [SchemaRoots(new string[] {@"ReceiptDocumentReference"})]
        public sealed class ReceiptDocumentReference : Microsoft.XLANGs.BaseTypes.SchemaBase {
            
            [System.NonSerializedAttribute()]
            private static object _rawSchema;
            
            public ReceiptDocumentReference() {
            }
            
            public override string XmlContent {
                get {
                    return _strSchema;
                }
            }
            
            public override string[] RootNodes {
                get {
                    string[] _RootElements = new string [1];
                    _RootElements[0] = "ReceiptDocumentReference";
                    return _RootElements;
                }
            }
            
            protected override object RawSchema {
                get {
                    return _rawSchema;
                }
                set {
                    _rawSchema = value;
                }
            }
        }
        
        [Schema(@"urn:oasis:names:specification:ubl:schema:xsd:CommonAggregateComponents-2",@"OriginatorDocumentReference")]
        [System.SerializableAttribute()]
        [SchemaRoots(new string[] {@"OriginatorDocumentReference"})]
        public sealed class OriginatorDocumentReference : Microsoft.XLANGs.BaseTypes.SchemaBase {
            
            [System.NonSerializedAttribute()]
            private static object _rawSchema;
            
            public OriginatorDocumentReference() {
            }
            
            public override string XmlContent {
                get {
                    return _strSchema;
                }
            }
            
            public override string[] RootNodes {
                get {
                    string[] _RootElements = new string [1];
                    _RootElements[0] = "OriginatorDocumentReference";
                    return _RootElements;
                }
            }
            
            protected override object RawSchema {
                get {
                    return _rawSchema;
                }
                set {
                    _rawSchema = value;
                }
            }
        }
        
        [Schema(@"urn:oasis:names:specification:ubl:schema:xsd:CommonAggregateComponents-2",@"ContractDocumentReference")]
        [System.SerializableAttribute()]
        [SchemaRoots(new string[] {@"ContractDocumentReference"})]
        public sealed class ContractDocumentReference : Microsoft.XLANGs.BaseTypes.SchemaBase {
            
            [System.NonSerializedAttribute()]
            private static object _rawSchema;
            
            public ContractDocumentReference() {
            }
            
            public override string XmlContent {
                get {
                    return _strSchema;
                }
            }
            
            public override string[] RootNodes {
                get {
                    string[] _RootElements = new string [1];
                    _RootElements[0] = "ContractDocumentReference";
                    return _RootElements;
                }
            }
            
            protected override object RawSchema {
                get {
                    return _rawSchema;
                }
                set {
                    _rawSchema = value;
                }
            }
        }
        
        [Schema(@"urn:oasis:names:specification:ubl:schema:xsd:CommonAggregateComponents-2",@"AdditionalDocumentReference")]
        [System.SerializableAttribute()]
        [SchemaRoots(new string[] {@"AdditionalDocumentReference"})]
        public sealed class AdditionalDocumentReference : Microsoft.XLANGs.BaseTypes.SchemaBase {
            
            [System.NonSerializedAttribute()]
            private static object _rawSchema;
            
            public AdditionalDocumentReference() {
            }
            
            public override string XmlContent {
                get {
                    return _strSchema;
                }
            }
            
            public override string[] RootNodes {
                get {
                    string[] _RootElements = new string [1];
                    _RootElements[0] = "AdditionalDocumentReference";
                    return _RootElements;
                }
            }
            
            protected override object RawSchema {
                get {
                    return _rawSchema;
                }
                set {
                    _rawSchema = value;
                }
            }
        }
        
        [Schema(@"urn:oasis:names:specification:ubl:schema:xsd:CommonAggregateComponents-2",@"ProjectReference")]
        [System.SerializableAttribute()]
        [SchemaRoots(new string[] {@"ProjectReference"})]
        public sealed class ProjectReference : Microsoft.XLANGs.BaseTypes.SchemaBase {
            
            [System.NonSerializedAttribute()]
            private static object _rawSchema;
            
            public ProjectReference() {
            }
            
            public override string XmlContent {
                get {
                    return _strSchema;
                }
            }
            
            public override string[] RootNodes {
                get {
                    string[] _RootElements = new string [1];
                    _RootElements[0] = "ProjectReference";
                    return _RootElements;
                }
            }
            
            protected override object RawSchema {
                get {
                    return _rawSchema;
                }
                set {
                    _rawSchema = value;
                }
            }
        }
        
        [Schema(@"urn:oasis:names:specification:ubl:schema:xsd:CommonAggregateComponents-2",@"AccountingSupplierParty")]
        [System.SerializableAttribute()]
        [SchemaRoots(new string[] {@"AccountingSupplierParty"})]
        public sealed class AccountingSupplierParty : Microsoft.XLANGs.BaseTypes.SchemaBase {
            
            [System.NonSerializedAttribute()]
            private static object _rawSchema;
            
            public AccountingSupplierParty() {
            }
            
            public override string XmlContent {
                get {
                    return _strSchema;
                }
            }
            
            public override string[] RootNodes {
                get {
                    string[] _RootElements = new string [1];
                    _RootElements[0] = "AccountingSupplierParty";
                    return _RootElements;
                }
            }
            
            protected override object RawSchema {
                get {
                    return _rawSchema;
                }
                set {
                    _rawSchema = value;
                }
            }
        }
        
        [Schema(@"urn:oasis:names:specification:ubl:schema:xsd:CommonAggregateComponents-2",@"AccountingCustomerParty")]
        [System.SerializableAttribute()]
        [SchemaRoots(new string[] {@"AccountingCustomerParty"})]
        public sealed class AccountingCustomerParty : Microsoft.XLANGs.BaseTypes.SchemaBase {
            
            [System.NonSerializedAttribute()]
            private static object _rawSchema;
            
            public AccountingCustomerParty() {
            }
            
            public override string XmlContent {
                get {
                    return _strSchema;
                }
            }
            
            public override string[] RootNodes {
                get {
                    string[] _RootElements = new string [1];
                    _RootElements[0] = "AccountingCustomerParty";
                    return _RootElements;
                }
            }
            
            protected override object RawSchema {
                get {
                    return _rawSchema;
                }
                set {
                    _rawSchema = value;
                }
            }
        }
        
        [Schema(@"urn:oasis:names:specification:ubl:schema:xsd:CommonAggregateComponents-2",@"PayeeParty")]
        [System.SerializableAttribute()]
        [SchemaRoots(new string[] {@"PayeeParty"})]
        public sealed class PayeeParty : Microsoft.XLANGs.BaseTypes.SchemaBase {
            
            [System.NonSerializedAttribute()]
            private static object _rawSchema;
            
            public PayeeParty() {
            }
            
            public override string XmlContent {
                get {
                    return _strSchema;
                }
            }
            
            public override string[] RootNodes {
                get {
                    string[] _RootElements = new string [1];
                    _RootElements[0] = "PayeeParty";
                    return _RootElements;
                }
            }
            
            protected override object RawSchema {
                get {
                    return _rawSchema;
                }
                set {
                    _rawSchema = value;
                }
            }
        }
        
        [Schema(@"urn:oasis:names:specification:ubl:schema:xsd:CommonAggregateComponents-2",@"TaxRepresentativeParty")]
        [System.SerializableAttribute()]
        [SchemaRoots(new string[] {@"TaxRepresentativeParty"})]
        public sealed class TaxRepresentativeParty : Microsoft.XLANGs.BaseTypes.SchemaBase {
            
            [System.NonSerializedAttribute()]
            private static object _rawSchema;
            
            public TaxRepresentativeParty() {
            }
            
            public override string XmlContent {
                get {
                    return _strSchema;
                }
            }
            
            public override string[] RootNodes {
                get {
                    string[] _RootElements = new string [1];
                    _RootElements[0] = "TaxRepresentativeParty";
                    return _RootElements;
                }
            }
            
            protected override object RawSchema {
                get {
                    return _rawSchema;
                }
                set {
                    _rawSchema = value;
                }
            }
        }
        
        [Schema(@"urn:oasis:names:specification:ubl:schema:xsd:CommonAggregateComponents-2",@"Delivery")]
        [System.SerializableAttribute()]
        [SchemaRoots(new string[] {@"Delivery"})]
        public sealed class Delivery : Microsoft.XLANGs.BaseTypes.SchemaBase {
            
            [System.NonSerializedAttribute()]
            private static object _rawSchema;
            
            public Delivery() {
            }
            
            public override string XmlContent {
                get {
                    return _strSchema;
                }
            }
            
            public override string[] RootNodes {
                get {
                    string[] _RootElements = new string [1];
                    _RootElements[0] = "Delivery";
                    return _RootElements;
                }
            }
            
            protected override object RawSchema {
                get {
                    return _rawSchema;
                }
                set {
                    _rawSchema = value;
                }
            }
        }
        
        [Schema(@"urn:oasis:names:specification:ubl:schema:xsd:CommonAggregateComponents-2",@"PaymentMeans")]
        [System.SerializableAttribute()]
        [SchemaRoots(new string[] {@"PaymentMeans"})]
        public sealed class PaymentMeans : Microsoft.XLANGs.BaseTypes.SchemaBase {
            
            [System.NonSerializedAttribute()]
            private static object _rawSchema;
            
            public PaymentMeans() {
            }
            
            public override string XmlContent {
                get {
                    return _strSchema;
                }
            }
            
            public override string[] RootNodes {
                get {
                    string[] _RootElements = new string [1];
                    _RootElements[0] = "PaymentMeans";
                    return _RootElements;
                }
            }
            
            protected override object RawSchema {
                get {
                    return _rawSchema;
                }
                set {
                    _rawSchema = value;
                }
            }
        }
        
        [Schema(@"urn:oasis:names:specification:ubl:schema:xsd:CommonAggregateComponents-2",@"PaymentTerms")]
        [System.SerializableAttribute()]
        [SchemaRoots(new string[] {@"PaymentTerms"})]
        public sealed class PaymentTerms : Microsoft.XLANGs.BaseTypes.SchemaBase {
            
            [System.NonSerializedAttribute()]
            private static object _rawSchema;
            
            public PaymentTerms() {
            }
            
            public override string XmlContent {
                get {
                    return _strSchema;
                }
            }
            
            public override string[] RootNodes {
                get {
                    string[] _RootElements = new string [1];
                    _RootElements[0] = "PaymentTerms";
                    return _RootElements;
                }
            }
            
            protected override object RawSchema {
                get {
                    return _rawSchema;
                }
                set {
                    _rawSchema = value;
                }
            }
        }
        
        [Schema(@"urn:oasis:names:specification:ubl:schema:xsd:CommonAggregateComponents-2",@"TaxTotal")]
        [System.SerializableAttribute()]
        [SchemaRoots(new string[] {@"TaxTotal"})]
        public sealed class TaxTotal : Microsoft.XLANGs.BaseTypes.SchemaBase {
            
            [System.NonSerializedAttribute()]
            private static object _rawSchema;
            
            public TaxTotal() {
            }
            
            public override string XmlContent {
                get {
                    return _strSchema;
                }
            }
            
            public override string[] RootNodes {
                get {
                    string[] _RootElements = new string [1];
                    _RootElements[0] = "TaxTotal";
                    return _RootElements;
                }
            }
            
            protected override object RawSchema {
                get {
                    return _rawSchema;
                }
                set {
                    _rawSchema = value;
                }
            }
        }
        
        [Schema(@"urn:oasis:names:specification:ubl:schema:xsd:CommonAggregateComponents-2",@"LegalMonetaryTotal")]
        [System.SerializableAttribute()]
        [SchemaRoots(new string[] {@"LegalMonetaryTotal"})]
        public sealed class LegalMonetaryTotal : Microsoft.XLANGs.BaseTypes.SchemaBase {
            
            [System.NonSerializedAttribute()]
            private static object _rawSchema;
            
            public LegalMonetaryTotal() {
            }
            
            public override string XmlContent {
                get {
                    return _strSchema;
                }
            }
            
            public override string[] RootNodes {
                get {
                    string[] _RootElements = new string [1];
                    _RootElements[0] = "LegalMonetaryTotal";
                    return _RootElements;
                }
            }
            
            protected override object RawSchema {
                get {
                    return _rawSchema;
                }
                set {
                    _rawSchema = value;
                }
            }
        }
        
        [Schema(@"urn:oasis:names:specification:ubl:schema:xsd:CommonAggregateComponents-2",@"InvoiceLine")]
        [System.SerializableAttribute()]
        [SchemaRoots(new string[] {@"InvoiceLine"})]
        public sealed class InvoiceLine : Microsoft.XLANGs.BaseTypes.SchemaBase {
            
            [System.NonSerializedAttribute()]
            private static object _rawSchema;
            
            public InvoiceLine() {
            }
            
            public override string XmlContent {
                get {
                    return _strSchema;
                }
            }
            
            public override string[] RootNodes {
                get {
                    string[] _RootElements = new string [1];
                    _RootElements[0] = "InvoiceLine";
                    return _RootElements;
                }
            }
            
            protected override object RawSchema {
                get {
                    return _rawSchema;
                }
                set {
                    _rawSchema = value;
                }
            }
        }
    }
}
