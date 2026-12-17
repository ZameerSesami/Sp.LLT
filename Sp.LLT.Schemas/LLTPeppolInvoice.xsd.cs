namespace Sp.LLT.Schemas {
    using Microsoft.XLANGs.BaseTypes;
    
    
    [global::System.CodeDom.Compiler.GeneratedCodeAttribute("Microsoft.BizTalk.Schema.Compiler", "3.0.1.0")]
    [global::System.Diagnostics.DebuggerNonUserCodeAttribute()]
    [global::System.Runtime.CompilerServices.CompilerGeneratedAttribute()]
    [SchemaType(SchemaTypeEnum.Document)]
    [Schema(@"urn:oasis:names:specification:ubl:schema:xsd:Invoice-2",@"Invoice")]
    [System.SerializableAttribute()]
    [SchemaRoots(new string[] {@"Invoice"})]
    [Microsoft.XLANGs.BaseTypes.SchemaReference(@"Sp.LLT.Schemas.LLTPeppolInvoice1", typeof(global::Sp.LLT.Schemas.LLTPeppolInvoice1))]
    [Microsoft.XLANGs.BaseTypes.SchemaReference(@"Sp.LLT.Schemas.LLTPeppolInvoice2", typeof(global::Sp.LLT.Schemas.LLTPeppolInvoice2))]
    public sealed class LLTPeppolInvoice : Microsoft.XLANGs.BaseTypes.SchemaBase {
        
        [System.NonSerializedAttribute()]
        private static object _rawSchema;
        
        [System.NonSerializedAttribute()]
        private const string _strSchema = @"<?xml version=""1.0"" encoding=""utf-16""?>
<xs:schema xmlns:qdt=""urn:oasis:names:specification:ubl:schema:xsd:QualifiedDatatypes-2"" xmlns:cac=""urn:oasis:names:specification:ubl:schema:xsd:CommonAggregateComponents-2"" xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xmlns:udt=""urn:un:unece:uncefact:data:specification:UnqualifiedDataTypesSchemaModule:2"" xmlns:b=""http://schemas.microsoft.com/BizTalk/2003"" xmlns:ext=""urn:oasis:names:specification:ubl:schema:xsd:CommonExtensionComponents-2"" xmlns:cbc=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" xmlns:ccts=""urn:un:unece:uncefact:documentation:2"" attributeFormDefault=""unqualified"" elementFormDefault=""qualified"" targetNamespace=""urn:oasis:names:specification:ubl:schema:xsd:Invoice-2"" xmlns:xs=""http://www.w3.org/2001/XMLSchema"">
  <xs:import schemaLocation=""Sp.LLT.Schemas.LLTPeppolInvoice1"" namespace=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" />
  <xs:import schemaLocation=""Sp.LLT.Schemas.LLTPeppolInvoice2"" namespace=""urn:oasis:names:specification:ubl:schema:xsd:CommonAggregateComponents-2"" />
  <xs:annotation>
    <xs:appinfo>
      <references xmlns=""http://schemas.microsoft.com/BizTalk/2003"">
        <reference targetNamespace=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" />
        <reference targetNamespace=""urn:oasis:names:specification:ubl:schema:xsd:CommonAggregateComponents-2"" />
      </references>
    </xs:appinfo>
  </xs:annotation>
  <xs:element name=""Invoice"">
    <xs:complexType>
      <xs:sequence>
        <xs:element ref=""cbc:UBLVersionID"" />
        <xs:element ref=""cbc:CustomizationID"" />
        <xs:element ref=""cbc:ProfileID"" />
        <xs:element ref=""cbc:ID"" />
        <xs:element ref=""cbc:UUID"" />
        <xs:element ref=""cbc:IssueDate"" />
        <xs:element ref=""cbc:DueDate"" />
        <xs:element ref=""cbc:InvoiceTypeCode"" />
        <xs:element ref=""cbc:Note"" />
        <xs:element ref=""cbc:DocumentCurrencyCode"" />
        <xs:element ref=""cbc:AccountingCost"" />
        <xs:element ref=""cbc:BuyerReference"" />
        <xs:element ref=""cac:InvoicePeriod"" />
        <xs:element ref=""cac:OrderReference"" />
        <xs:element ref=""cac:BillingReference"" />
        <xs:element ref=""cac:DespatchDocumentReference"" />
        <xs:element ref=""cac:ReceiptDocumentReference"" />
        <xs:element ref=""cac:OriginatorDocumentReference"" />
        <xs:element ref=""cac:ContractDocumentReference"" />
        <xs:element maxOccurs=""unbounded"" ref=""cac:AdditionalDocumentReference"" />
        <xs:element ref=""cac:ProjectReference"" />
        <xs:element ref=""cac:AccountingSupplierParty"" />
        <xs:element ref=""cac:AccountingCustomerParty"" />
        <xs:element ref=""cac:PayeeParty"" />
        <xs:element ref=""cac:TaxRepresentativeParty"" />
        <xs:element ref=""cac:Delivery"" />
        <xs:element ref=""cac:PaymentMeans"" />
        <xs:element ref=""cac:PaymentTerms"" />
        <xs:element ref=""cac:TaxTotal"" />
        <xs:element ref=""cac:LegalMonetaryTotal"" />
        <xs:element maxOccurs=""unbounded"" ref=""cac:InvoiceLine"" />
      </xs:sequence>
    </xs:complexType>
  </xs:element>
</xs:schema>";
        
        public LLTPeppolInvoice() {
        }
        
        public override string XmlContent {
            get {
                return _strSchema;
            }
        }
        
        public override string[] RootNodes {
            get {
                string[] _RootElements = new string [1];
                _RootElements[0] = "Invoice";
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
