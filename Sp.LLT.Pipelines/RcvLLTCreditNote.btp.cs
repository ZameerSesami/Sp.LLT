namespace Sp.LLT.Pipelines
{
    using System;
    using System.Collections.Generic;
    using Microsoft.BizTalk.PipelineOM;
    using Microsoft.BizTalk.Component;
    using Microsoft.BizTalk.Component.Interop;
    
    
    public sealed class RcvLLTCreditNote : Microsoft.BizTalk.PipelineOM.ReceivePipeline
    {
        
        private const string _strPipeline = "<?xml version=\"1.0\" encoding=\"utf-16\"?><Document xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instanc"+
"e\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" MajorVersion=\"1\" MinorVersion=\"0\">  <Description /> "+
" <CategoryId>f66b9f5e-43ff-4f5f-ba46-885348ae1b4e</CategoryId>  <FriendlyName>Receive</FriendlyName>"+
"  <Stages>    <Stage>      <PolicyFileStage _locAttrData=\"Name\" _locID=\"1\" Name=\"Decode\" minOccurs=\""+
"0\" maxOccurs=\"-1\" execMethod=\"All\" stageId=\"9d0e4103-4cce-4536-83fa-4a5040674ad6\" />      <Component"+
"s>        <Component>          <Name>Sp.LLT.LLTArchiveMessage.LLTArchivePipelineComponent,Sp.LLT.LLT"+
"ArchiveMessage, Version=1.0.0.0, Culture=neutral, PublicKeyToken=1abac7d90afc9f5b</Name>          <C"+
"omponentName>LLT Archive Message</ComponentName>          <Description>LLT Archive Message Pipeline "+
"Component</Description>          <Version>1.0</Version>          <Properties>            <Property N"+
"ame=\"ArchivePath\">              <Value xsi:type=\"xsd:string\" />            </Property>            <P"+
"roperty Name=\"CreateDateFolder\">              <Value xsi:type=\"xsd:boolean\">false</Value>           "+
" </Property>            <Property Name=\"ArchivePath2\">              <Value xsi:type=\"xsd:string\" /> "+
"           </Property>            <Property Name=\"CreateDateFolder2\">              <Value xsi:type=\""+
"xsd:boolean\">false</Value>            </Property>            <Property Name=\"ArchiveFileExt\">       "+
"       <Value xsi:type=\"xsd:string\" />            </Property>            <Property Name=\"ArchiveFile"+
"Domain\">              <Value xsi:type=\"xsd:string\" />            </Property>            <Property Na"+
"me=\"ArchiveFileUsername\">              <Value xsi:type=\"xsd:string\" />            </Property>       "+
"     <Property Name=\"ArchiveFilePassword\">              <Value xsi:type=\"xsd:string\" />            <"+
"/Property>          </Properties>          <CachedDisplayName>LLT Archive Message</CachedDisplayName"+
">          <CachedIsManaged>true</CachedIsManaged>        </Component>      </Components>    </Stage"+
">    <Stage>      <PolicyFileStage _locAttrData=\"Name\" _locID=\"2\" Name=\"Disassemble\" minOccurs=\"0\" m"+
"axOccurs=\"-1\" execMethod=\"FirstMatch\" stageId=\"9d0e4105-4cce-4536-83fa-4a5040674ad6\" />      <Compon"+
"ents>        <Component>          <Name>Microsoft.BizTalk.Component.FFDasmComp,Microsoft.BizTalk.Pip"+
"eline.Components, Version=3.0.1.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35</Name>          "+
"<ComponentName>Flat file disassembler</ComponentName>          <Description>Streaming flat file disa"+
"ssembler component</Description>          <Version>1.0</Version>          <Properties>            <P"+
"roperty Name=\"HeaderSpecName\">              <Value xsi:type=\"xsd:string\">Sp.LLT.Schemas.CreditNoteHe"+
"aderFF, Sp.LLT.Schemas, Version=1.0.0.0, Culture=neutral, PublicKeyToken=1abac7d90afc9f5b</Value>   "+
"         </Property>            <Property Name=\"DocumentSpecName\">              <Value xsi:type=\"xsd"+
":string\">Sp.LLT.Schemas.CreditNoteFF, Sp.LLT.Schemas, Version=1.0.0.0, Culture=neutral, PublicKeyTok"+
"en=1abac7d90afc9f5b</Value>            </Property>            <Property Name=\"TrailerSpecName\" />   "+
"         <Property Name=\"PreserveHeader\">              <Value xsi:type=\"xsd:boolean\">false</Value>  "+
"          </Property>            <Property Name=\"ValidateDocumentStructure\">              <Value xsi"+
":type=\"xsd:boolean\">false</Value>            </Property>            <Property Name=\"RecoverableInter"+
"changeProcessing\">              <Value xsi:type=\"xsd:boolean\">false</Value>            </Property>  "+
"        </Properties>          <CachedDisplayName>Flat file disassembler</CachedDisplayName>        "+
"  <CachedIsManaged>true</CachedIsManaged>        </Component>      </Components>    </Stage>    <Sta"+
"ge>      <PolicyFileStage _locAttrData=\"Name\" _locID=\"3\" Name=\"Validate\" minOccurs=\"0\" maxOccurs=\"-1"+
"\" execMethod=\"All\" stageId=\"9d0e410d-4cce-4536-83fa-4a5040674ad6\" />      <Components />    </Stage>"+
"    <Stage>      <PolicyFileStage _locAttrData=\"Name\" _locID=\"4\" Name=\"ResolveParty\" minOccurs=\"0\" m"+
"axOccurs=\"-1\" execMethod=\"All\" stageId=\"9d0e410e-4cce-4536-83fa-4a5040674ad6\" />      <Components />"+
"    </Stage>  </Stages></Document>";
        
        private const string _versionDependentGuid = "69cb0dfd-49d2-4698-a5a8-0afed2b6cd11";
        
        public RcvLLTCreditNote()
        {
            Microsoft.BizTalk.PipelineOM.Stage stage = this.AddStage(new System.Guid("9d0e4103-4cce-4536-83fa-4a5040674ad6"), Microsoft.BizTalk.PipelineOM.ExecutionMode.all);
            IBaseComponent comp0 = Microsoft.BizTalk.PipelineOM.PipelineManager.CreateComponent("Sp.LLT.LLTArchiveMessage.LLTArchivePipelineComponent,Sp.LLT.LLTArchiveMessage, Version=1.0.0.0, Culture=neutral, PublicKeyToken=1abac7d90afc9f5b");;
            if (comp0 is IPersistPropertyBag)
            {
                string comp0XmlProperties = "<?xml version=\"1.0\" encoding=\"utf-16\"?><PropertyBag xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-inst"+
"ance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\">  <Properties>    <Property Name=\"ArchivePath\">  "+
"    <Value xsi:type=\"xsd:string\" />    </Property>    <Property Name=\"CreateDateFolder\">      <Value"+
" xsi:type=\"xsd:boolean\">false</Value>    </Property>    <Property Name=\"ArchivePath2\">      <Value x"+
"si:type=\"xsd:string\" />    </Property>    <Property Name=\"CreateDateFolder2\">      <Value xsi:type=\""+
"xsd:boolean\">false</Value>    </Property>    <Property Name=\"ArchiveFileExt\">      <Value xsi:type=\""+
"xsd:string\" />    </Property>    <Property Name=\"ArchiveFileDomain\">      <Value xsi:type=\"xsd:strin"+
"g\" />    </Property>    <Property Name=\"ArchiveFileUsername\">      <Value xsi:type=\"xsd:string\" />  "+
"  </Property>    <Property Name=\"ArchiveFilePassword\">      <Value xsi:type=\"xsd:string\" />    </Pro"+
"perty>  </Properties></PropertyBag>";
                PropertyBag pb = PropertyBag.DeserializeFromXml(comp0XmlProperties);;
                ((IPersistPropertyBag)(comp0)).Load(pb, 0);
            }
            this.AddComponent(stage, comp0);
            stage = this.AddStage(new System.Guid("9d0e4105-4cce-4536-83fa-4a5040674ad6"), Microsoft.BizTalk.PipelineOM.ExecutionMode.firstRecognized);
            IBaseComponent comp1 = Microsoft.BizTalk.PipelineOM.PipelineManager.CreateComponent("Microsoft.BizTalk.Component.FFDasmComp,Microsoft.BizTalk.Pipeline.Components, Version=3.0.1.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35");;
            if (comp1 is IPersistPropertyBag)
            {
                string comp1XmlProperties = "<?xml version=\"1.0\" encoding=\"utf-16\"?><PropertyBag xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-inst"+
"ance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\">  <Properties>    <Property Name=\"HeaderSpecName\""+
">      <Value xsi:type=\"xsd:string\">Sp.LLT.Schemas.CreditNoteHeaderFF, Sp.LLT.Schemas, Version=1.0.0"+
".0, Culture=neutral, PublicKeyToken=1abac7d90afc9f5b</Value>    </Property>    <Property Name=\"Docum"+
"entSpecName\">      <Value xsi:type=\"xsd:string\">Sp.LLT.Schemas.CreditNoteFF, Sp.LLT.Schemas, Version"+
"=1.0.0.0, Culture=neutral, PublicKeyToken=1abac7d90afc9f5b</Value>    </Property>    <Property Name="+
"\"TrailerSpecName\" />    <Property Name=\"PreserveHeader\">      <Value xsi:type=\"xsd:boolean\">false</V"+
"alue>    </Property>    <Property Name=\"ValidateDocumentStructure\">      <Value xsi:type=\"xsd:boolea"+
"n\">false</Value>    </Property>    <Property Name=\"RecoverableInterchangeProcessing\">      <Value xs"+
"i:type=\"xsd:boolean\">false</Value>    </Property>  </Properties></PropertyBag>";
                PropertyBag pb = PropertyBag.DeserializeFromXml(comp1XmlProperties);;
                ((IPersistPropertyBag)(comp1)).Load(pb, 0);
            }
            this.AddComponent(stage, comp1);
        }
        
        public override string XmlContent
        {
            get
            {
                return _strPipeline;
            }
        }
        
        public override System.Guid VersionDependentGuid
        {
            get
            {
                return new System.Guid(_versionDependentGuid);
            }
        }
    }
}
