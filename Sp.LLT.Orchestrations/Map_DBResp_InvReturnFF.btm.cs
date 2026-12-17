namespace Sp.LLT.Orchestrations {
    
    
    [Microsoft.XLANGs.BaseTypes.SchemaReference(@"Sp.LLT.Schemas.LLTReturnFF", typeof(global::Sp.LLT.Schemas.LLTReturnFF))]
    [Microsoft.XLANGs.BaseTypes.SchemaReference(@"Sp.LLT.Schemas.uspReturnFileInv_TypedPolling_InterfaceLLTPollReturnFileINV+TypedPollingResultSet0", typeof(global::Sp.LLT.Schemas.uspReturnFileInv_TypedPolling_InterfaceLLTPollReturnFileINV.TypedPollingResultSet0))]
    [Microsoft.XLANGs.BaseTypes.SchemaReference(@"Sp.LLT.Schemas.LLTReturnFF", typeof(global::Sp.LLT.Schemas.LLTReturnFF))]
    public sealed class Map_DBResp_InvReturnFF : global::Microsoft.XLANGs.BaseTypes.TransformBase {
        
        private const string _strMap = @"<?xml version=""1.0"" encoding=""UTF-16""?>
<xsl:stylesheet xmlns:xsl=""http://www.w3.org/1999/XSL/Transform"" xmlns:msxsl=""urn:schemas-microsoft-com:xslt"" xmlns:var=""http://schemas.microsoft.com/BizTalk/2003/var"" exclude-result-prefixes=""msxsl var s0 s1 userCSharp"" version=""1.0"" xmlns:s0=""http://schemas.microsoft.com/Sql/2008/05/TypedPolling/InterfaceLLTPollReturnFileINV"" xmlns:ns0=""http://Sp.LLT.Schemas.LLTReturnFF"" xmlns:s1=""http://schemas.microsoft.com/BizTalk/2003/aggschema"" xmlns:userCSharp=""http://schemas.microsoft.com/BizTalk/2003/userCSharp"">
  <xsl:output omit-xml-declaration=""yes"" method=""xml"" version=""1.0"" />
  <xsl:template match=""/"">
    <xsl:apply-templates select=""/s1:Root"" />
  </xsl:template>
  <xsl:template match=""/s1:Root"">
    <ns0:LLTReturnFF>
      <xsl:for-each select=""InputMessagePart_0/ns0:LLTReturnFF/Invoices"">
        <Invoices>
          <DocType>
            <xsl:value-of select=""DocType/text()"" />
          </DocType>
          <DocNo>
            <xsl:value-of select=""DocNo/text()"" />
          </DocNo>
          <PostingDate>
            <xsl:value-of select=""PostingDate/text()"" />
          </PostingDate>
          <BuyerUEN>
            <xsl:value-of select=""BuyerUEN/text()"" />
          </BuyerUEN>
          <Currency>
            <xsl:value-of select=""Currency/text()"" />
          </Currency>
          <Amount>
            <xsl:value-of select=""Amount/text()"" />
          </Amount>
          <Status>
            <xsl:value-of select=""Status/text()"" />
          </Status>
          <StatusCode>
            <xsl:value-of select=""StatusCode/text()"" />
          </StatusCode>
          <StatusMessage>
            <xsl:value-of select=""StatusMessage/text()"" />
          </StatusMessage>
          <SesamiRef>
            <xsl:value-of select=""SesamiRef/text()"" />
          </SesamiRef>
          <ProcessedAt>
            <xsl:value-of select=""ProcessedAt/text()"" />
          </ProcessedAt>
        </Invoices>
      </xsl:for-each>
      <!-- Current record -->
        <Invoices>
          <xsl:if test=""InputMessagePart_1/s0:TypedPollingResultSet0/s0:DocType"">
            <DocType>
              <xsl:value-of select=""InputMessagePart_1/s0:TypedPollingResultSet0/s0:DocType/text()"" />
            </DocType>
          </xsl:if>
          <xsl:if test=""InputMessagePart_1/s0:TypedPollingResultSet0/s0:DocNo"">
            <DocNo>
              <xsl:value-of select=""InputMessagePart_1/s0:TypedPollingResultSet0/s0:DocNo/text()"" />
            </DocNo>
          </xsl:if>
          <xsl:if test=""InputMessagePart_1/s0:TypedPollingResultSet0/s0:PostingDate"">
            <PostingDate>
              <xsl:value-of select=""InputMessagePart_1/s0:TypedPollingResultSet0/s0:PostingDate/text()"" />
            </PostingDate>
          </xsl:if>
          <xsl:if test=""InputMessagePart_1/s0:TypedPollingResultSet0/s0:BuyerUEN"">
            <BuyerUEN>
              <xsl:value-of select=""InputMessagePart_1/s0:TypedPollingResultSet0/s0:BuyerUEN/text()"" />
            </BuyerUEN>
          </xsl:if>
          <xsl:if test=""InputMessagePart_1/s0:TypedPollingResultSet0/s0:Currency"">
            <Currency>
              <xsl:value-of select=""InputMessagePart_1/s0:TypedPollingResultSet0/s0:Currency/text()"" />
            </Currency>
          </xsl:if>
          <xsl:if test=""InputMessagePart_1/s0:TypedPollingResultSet0/s0:Amount"">
            <Amount>
              <xsl:value-of select=""InputMessagePart_1/s0:TypedPollingResultSet0/s0:Amount/text()"" />
            </Amount>
          </xsl:if>
          <xsl:if test=""InputMessagePart_1/s0:TypedPollingResultSet0/s0:Status"">
            <Status>
              <xsl:value-of select=""InputMessagePart_1/s0:TypedPollingResultSet0/s0:Status/text()"" />
            </Status>
          </xsl:if>
          <xsl:if test=""InputMessagePart_1/s0:TypedPollingResultSet0/s0:StatusCode"">
            <StatusCode>
              <xsl:value-of select=""InputMessagePart_1/s0:TypedPollingResultSet0/s0:StatusCode/text()"" />
            </StatusCode>
          </xsl:if>
          <xsl:if test=""InputMessagePart_1/s0:TypedPollingResultSet0/s0:StatusMessage"">
            <StatusMessage>
              <xsl:value-of select=""InputMessagePart_1/s0:TypedPollingResultSet0/s0:StatusMessage/text()"" />
            </StatusMessage>
          </xsl:if>
          <xsl:if test=""InputMessagePart_1/s0:TypedPollingResultSet0/s0:SesamiRef"">
            <SesamiRef>
              <xsl:value-of select=""InputMessagePart_1/s0:TypedPollingResultSet0/s0:SesamiRef/text()"" />
            </SesamiRef>
          </xsl:if>
          <xsl:if test=""InputMessagePart_1/s0:TypedPollingResultSet0/s0:ProcessedAt"">
            <ProcessedAt>
              <xsl:value-of select=""InputMessagePart_1/s0:TypedPollingResultSet0/s0:ProcessedAt/text()"" />
            </ProcessedAt>
          </xsl:if>
        </Invoices>
    </ns0:LLTReturnFF>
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
        
        private const string _strSrcSchemasList0 = @"Sp.LLT.Schemas.LLTReturnFF";
        
        private const global::Sp.LLT.Schemas.LLTReturnFF _srcSchemaTypeReference0 = null;
        
        private const string _strSrcSchemasList1 = @"Sp.LLT.Schemas.uspReturnFileInv_TypedPolling_InterfaceLLTPollReturnFileINV+TypedPollingResultSet0";
        
        private const global::Sp.LLT.Schemas.uspReturnFileInv_TypedPolling_InterfaceLLTPollReturnFileINV.TypedPollingResultSet0 _srcSchemaTypeReference1 = null;
        
        private const string _strTrgSchemasList0 = @"Sp.LLT.Schemas.LLTReturnFF";
        
        private const global::Sp.LLT.Schemas.LLTReturnFF _trgSchemaTypeReference0 = null;
        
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
                string[] _SrcSchemas = new string [2];
                _SrcSchemas[0] = @"Sp.LLT.Schemas.LLTReturnFF";
                _SrcSchemas[1] = @"Sp.LLT.Schemas.uspReturnFileInv_TypedPolling_InterfaceLLTPollReturnFileINV+TypedPollingResultSet0";
                return _SrcSchemas;
            }
        }
        
        public override string[] TargetSchemas {
            get {
                string[] _TrgSchemas = new string [1];
                _TrgSchemas[0] = @"Sp.LLT.Schemas.LLTReturnFF";
                return _TrgSchemas;
            }
        }
    }
}
