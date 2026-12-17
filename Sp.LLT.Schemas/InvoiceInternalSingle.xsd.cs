namespace Sp.LLT.Schemas {
    using Microsoft.XLANGs.BaseTypes;
    
    
    [global::System.CodeDom.Compiler.GeneratedCodeAttribute("Microsoft.BizTalk.Schema.Compiler", "3.0.1.0")]
    [global::System.Diagnostics.DebuggerNonUserCodeAttribute()]
    [global::System.Runtime.CompilerServices.CompilerGeneratedAttribute()]
    [SchemaType(SchemaTypeEnum.Document)]
    [Schema(@"",@"Invoice")]
    [Microsoft.XLANGs.BaseTypes.DistinguishedFieldAttribute(typeof(System.String), "InterfaceFileName", XPath = @"/*[local-name()='Invoice' and namespace-uri()='']/*[local-name()='InterfaceFileName' and namespace-uri()='']", XsdType = @"string")]
    [Microsoft.XLANGs.BaseTypes.DistinguishedFieldAttribute(typeof(System.String), "InterfaceStatus", XPath = @"/*[local-name()='Invoice' and namespace-uri()='']/*[local-name()='InterfaceStatus' and namespace-uri()='']", XsdType = @"string")]
    [Microsoft.XLANGs.BaseTypes.DistinguishedFieldAttribute(typeof(System.String), "InterfaceMessage", XPath = @"/*[local-name()='Invoice' and namespace-uri()='']/*[local-name()='InterfaceMessage' and namespace-uri()='']", XsdType = @"string")]
    [System.SerializableAttribute()]
    [SchemaRoots(new string[] {@"Invoice"})]
    public sealed class InvoiceInternalSingle : Microsoft.XLANGs.BaseTypes.SchemaBase {
        
        [System.NonSerializedAttribute()]
        private static object _rawSchema;
        
        [System.NonSerializedAttribute()]
        private const string _strSchema = @"<?xml version=""1.0"" encoding=""utf-16""?>
<xs:schema xmlns:b=""http://schemas.microsoft.com/BizTalk/2003"" xmlns:xs=""http://www.w3.org/2001/XMLSchema"">
  <xs:element name=""Invoice"">
    <xs:annotation>
      <xs:appinfo>
        <b:properties>
          <b:property distinguished=""true"" xpath=""/*[local-name()='Invoice' and namespace-uri()='']/*[local-name()='InterfaceFileName' and namespace-uri()='']"" />
          <b:property distinguished=""true"" xpath=""/*[local-name()='Invoice' and namespace-uri()='']/*[local-name()='InterfaceStatus' and namespace-uri()='']"" />
          <b:property distinguished=""true"" xpath=""/*[local-name()='Invoice' and namespace-uri()='']/*[local-name()='InterfaceMessage' and namespace-uri()='']"" />
        </b:properties>
      </xs:appinfo>
    </xs:annotation>
    <xs:complexType>
      <xs:sequence>
        <xs:element name=""SellerName"" type=""xs:string"" />
        <xs:element name=""SellerUEN"" type=""xs:string"" />
        <xs:element name=""SellerGSTRegNo"" type=""xs:string"" />
        <xs:element name=""InvoiceNumber"" type=""xs:string"" />
        <xs:element name=""IssueDate"" type=""xs:string"" />
        <xs:element name=""DocumentDate"" type=""xs:string"" />
        <xs:element name=""DueDate"" type=""xs:string"" />
        <xs:element name=""PaymentTermsCode"" type=""xs:string"" />
        <xs:element name=""InvoiceNote"" type=""xs:string"" />
        <xs:element name=""BuyerContactName"" type=""xs:string"" />
        <xs:element name=""BuyerContactEmail"" type=""xs:string"" />
        <xs:element name=""SupplierContactName"" type=""xs:string"" />
        <xs:element name=""SupplierContactEmail"" type=""xs:string"" />
        <xs:element name=""CustomerName"" type=""xs:string"" />
        <xs:element name=""CustomerAddress"" type=""xs:string"" />
        <xs:element name=""CustomerUEN"" type=""xs:string"" />
        <xs:element name=""CustomerGSTRegNo"" type=""xs:string"" />
        <xs:element name=""CustomerGroup"" type=""xs:string"" />
        <xs:element name=""ExternalDocumentRef"" type=""xs:string"" />
        <xs:element name=""PaymentMeans"" type=""xs:string"" />
        <xs:element name=""Currency"" type=""xs:string"" />
        <xs:element name=""TotalExclGST"" type=""xs:string"" />
        <xs:element name=""TotalInclGST"" type=""xs:string"" />
        <xs:element name=""TaxTotalAmount"" type=""xs:string"" />
        <xs:element name=""PayableAmount"" type=""xs:string"" />
        <xs:element name=""InterfaceFileName"" type=""xs:string"" />
        <xs:element name=""InterfaceStatus"" type=""xs:string"" />
        <xs:element name=""InterfaceMessage"" type=""xs:string"" />
        <xs:element name=""Lines"">
          <xs:complexType>
            <xs:sequence>
              <xs:element maxOccurs=""unbounded"" name=""Line"">
                <xs:complexType>
                  <xs:sequence>
                    <xs:element name=""LineNumber"" type=""xs:string"" />
                    <xs:element name=""ItemDescription"" type=""xs:string"" />
                    <xs:element name=""Quantity"" type=""xs:string"" />
                    <xs:element name=""UOM"" type=""xs:string"" />
                    <xs:element name=""UnitPrice"" type=""xs:string"" />
                    <xs:element name=""LineExtensionAmount"" type=""xs:string"" />
                    <xs:element name=""LineAmountInclGST"" type=""xs:string"" />
                    <xs:element name=""GSTAmount"" type=""xs:string"" />
                    <xs:element name=""GSTPercent"" type=""xs:string"" />
                    <xs:element name=""TaxCategoryCode"" type=""xs:string"" />
                  </xs:sequence>
                </xs:complexType>
              </xs:element>
            </xs:sequence>
          </xs:complexType>
        </xs:element>
      </xs:sequence>
    </xs:complexType>
  </xs:element>
</xs:schema>";
        
        public InvoiceInternalSingle() {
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
