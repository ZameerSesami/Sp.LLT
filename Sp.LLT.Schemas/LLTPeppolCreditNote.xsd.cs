namespace Sp.LLT.Schemas {
    using Microsoft.XLANGs.BaseTypes;
    
    
    [global::System.CodeDom.Compiler.GeneratedCodeAttribute("Microsoft.BizTalk.Schema.Compiler", "3.0.1.0")]
    [global::System.Diagnostics.DebuggerNonUserCodeAttribute()]
    [global::System.Runtime.CompilerServices.CompilerGeneratedAttribute()]
    [SchemaType(SchemaTypeEnum.Document)]
    [Schema(@"urn:oasis:names:specification:ubl:schema:xsd:CreditNote-2",@"CreditNote")]
    [System.SerializableAttribute()]
    [SchemaRoots(new string[] {@"CreditNote"})]
    [Microsoft.XLANGs.BaseTypes.SchemaReference(@"Sp.LLT.Schemas.LLTPeppolCreditNote1", typeof(global::Sp.LLT.Schemas.LLTPeppolCreditNote1))]
    [Microsoft.XLANGs.BaseTypes.SchemaReference(@"Sp.LLT.Schemas.LLTPeppolCreditNote2", typeof(global::Sp.LLT.Schemas.LLTPeppolCreditNote2))]
    public sealed class LLTPeppolCreditNote : Microsoft.XLANGs.BaseTypes.SchemaBase {
        
        [System.NonSerializedAttribute()]
        private static object _rawSchema;
        
        [System.NonSerializedAttribute()]
        private const string _strSchema = @"<?xml version=""1.0"" encoding=""utf-16""?>
<xs:schema xmlns:b=""http://schemas.microsoft.com/BizTalk/2003"" xmlns:cdn=""urn:oasis:names:specification:ubl:schema:xsd:CreditNote-2"" xmlns:cac=""urn:oasis:names:specification:ubl:schema:xsd:CommonAggregateComponents-2"" xmlns:cbc=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" attributeFormDefault=""unqualified"" elementFormDefault=""qualified"" targetNamespace=""urn:oasis:names:specification:ubl:schema:xsd:CreditNote-2"" xmlns:xs=""http://www.w3.org/2001/XMLSchema"">
  <xs:import schemaLocation=""Sp.LLT.Schemas.LLTPeppolCreditNote1"" namespace=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" />
  <xs:import schemaLocation=""Sp.LLT.Schemas.LLTPeppolCreditNote2"" namespace=""urn:oasis:names:specification:ubl:schema:xsd:CommonAggregateComponents-2"" />
  <xs:annotation>
    <xs:appinfo>
      <references xmlns=""http://schemas.microsoft.com/BizTalk/2003"">
        <reference targetNamespace=""urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2"" />
        <reference targetNamespace=""urn:oasis:names:specification:ubl:schema:xsd:CommonAggregateComponents-2"" />
      </references>
    </xs:appinfo>
  </xs:annotation>
  <xs:element name=""CreditNote"">
    <xs:complexType>
      <xs:sequence>
        <xs:element ref=""cbc:UBLVersionID"" />
        <xs:element ref=""cbc:CustomizationID"" />
        <xs:element ref=""cbc:ProfileID"" />
        <xs:element ref=""cbc:ID"" />
        <xs:element ref=""cbc:UUID"" />
        <xs:element ref=""cbc:IssueDate"" />
        <xs:element ref=""cbc:CreditNoteTypeCode"" />
        <xs:element ref=""cbc:Note"" />
        <xs:element ref=""cbc:DocumentCurrencyCode"" />
        <xs:element ref=""cbc:BuyerReference"" />
        <xs:element ref=""cac:BillingReference"" />
        <xs:element ref=""cac:AccountingSupplierParty"" />
        <xs:element ref=""cac:AccountingCustomerParty"" />
        <xs:element ref=""cac:PaymentTerms"" />
        <xs:element ref=""cac:AllowanceCharge"" />
        <xs:element ref=""cac:TaxTotal"" />
        <xs:element ref=""cac:LegalMonetaryTotal"" />
        <xs:element ref=""cac:CreditNoteLine"" />
      </xs:sequence>
    </xs:complexType>
  </xs:element>
</xs:schema>";
        
        public LLTPeppolCreditNote() {
        }
        
        public override string XmlContent {
            get {
                return _strSchema;
            }
        }
        
        public override string[] RootNodes {
            get {
                string[] _RootElements = new string [1];
                _RootElements[0] = "CreditNote";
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
