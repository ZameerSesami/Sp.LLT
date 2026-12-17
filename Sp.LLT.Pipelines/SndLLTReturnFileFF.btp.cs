namespace Sp.LLT.Pipelines
{
    using System;
    using System.Collections.Generic;
    using Microsoft.BizTalk.PipelineOM;
    using Microsoft.BizTalk.Component;
    using Microsoft.BizTalk.Component.Interop;
    
    
    public sealed class SndLLTReturnFileFF : Microsoft.BizTalk.PipelineOM.SendPipeline
    {
        
        private const string _strPipeline = "<?xml version=\"1.0\" encoding=\"utf-16\"?><Document xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instanc"+
"e\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" MajorVersion=\"1\" MinorVersion=\"0\">  <Description /> "+
" <CategoryId>8c6b051c-0ff5-4fc2-9ae5-5016cb726282</CategoryId>  <FriendlyName>Transmit</FriendlyName"+
">  <Stages>    <Stage>      <PolicyFileStage _locAttrData=\"Name\" _locID=\"1\" Name=\"Pre-Assemble\" minO"+
"ccurs=\"0\" maxOccurs=\"-1\" execMethod=\"All\" stageId=\"9d0e4101-4cce-4536-83fa-4a5040674ad6\" />      <Co"+
"mponents>        <Component>          <Name>Sp.LLT.LLTArchiveMessage.LLTArchivePipelineComponent,Sp."+
"LLT.LLTArchiveMessage, Version=1.0.0.0, Culture=neutral, PublicKeyToken=1abac7d90afc9f5b</Name>     "+
"     <ComponentName>LLT Archive Message</ComponentName>          <Description>LLT Archive Message Pi"+
"peline Component</Description>          <Version>1.0</Version>          <Properties>            <Pro"+
"perty Name=\"ArchivePath\">              <Value xsi:type=\"xsd:string\" />            </Property>       "+
"     <Property Name=\"CreateDateFolder\">              <Value xsi:type=\"xsd:boolean\">false</Value>    "+
"        </Property>            <Property Name=\"ArchivePath2\">              <Value xsi:type=\"xsd:stri"+
"ng\" />            </Property>            <Property Name=\"CreateDateFolder2\">              <Value xsi"+
":type=\"xsd:boolean\">false</Value>            </Property>            <Property Name=\"ArchiveFileExt\">"+
"              <Value xsi:type=\"xsd:string\" />            </Property>            <Property Name=\"Arch"+
"iveFileDomain\">              <Value xsi:type=\"xsd:string\" />            </Property>            <Prop"+
"erty Name=\"ArchiveFileUsername\">              <Value xsi:type=\"xsd:string\" />            </Property>"+
"            <Property Name=\"ArchiveFilePassword\">              <Value xsi:type=\"xsd:string\" />      "+
"      </Property>          </Properties>          <CachedDisplayName>LLT Archive Message</CachedDisp"+
"layName>          <CachedIsManaged>true</CachedIsManaged>        </Component>      </Components>    "+
"</Stage>    <Stage>      <PolicyFileStage _locAttrData=\"Name\" _locID=\"2\" Name=\"Assemble\" minOccurs=\""+
"0\" maxOccurs=\"1\" execMethod=\"All\" stageId=\"9d0e4107-4cce-4536-83fa-4a5040674ad6\" />      <Components"+
">        <Component>          <Name>Microsoft.BizTalk.Component.FFAsmComp,Microsoft.BizTalk.Pipeline"+
".Components, Version=3.0.1.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35</Name>          <Comp"+
"onentName>Flat file assembler</ComponentName>          <Description>Flat file assembler component.</"+
"Description>          <Version>1.0</Version>          <Properties>            <Property Name=\"Header"+
"SpecName\" />            <Property Name=\"DocumentSpecName\">              <Value xsi:type=\"xsd:string\""+
">Sp.LLT.Schemas.LLTReturnFF, Sp.LLT.Schemas, Version=1.0.0.0, Culture=neutral, PublicKeyToken=1abac7"+
"d90afc9f5b</Value>            </Property>            <Property Name=\"TrailerSpecName\" />            "+
"<Property Name=\"TargetCharset\">              <Value xsi:type=\"xsd:string\" />            </Property> "+
"           <Property Name=\"TargetCodePage\">              <Value xsi:type=\"xsd:int\">0</Value>        "+
"    </Property>            <Property Name=\"PreserveBom\">              <Value xsi:type=\"xsd:boolean\">"+
"false</Value>            </Property>            <Property Name=\"HiddenProperties\">              <Val"+
"ue xsi:type=\"xsd:string\">TargetCodePage</Value>            </Property>          </Properties>       "+
"   <CachedDisplayName>Flat file assembler</CachedDisplayName>          <CachedIsManaged>true</Cached"+
"IsManaged>        </Component>      </Components>    </Stage>    <Stage>      <PolicyFileStage _locA"+
"ttrData=\"Name\" _locID=\"3\" Name=\"Encode\" minOccurs=\"0\" maxOccurs=\"-1\" execMethod=\"All\" stageId=\"9d0e4"+
"108-4cce-4536-83fa-4a5040674ad6\" />      <Components />    </Stage>  </Stages></Document>";
        
        private const string _versionDependentGuid = "630c10a9-ef4c-419e-b3f4-8393582dc487";
        
        public SndLLTReturnFileFF()
        {
            Microsoft.BizTalk.PipelineOM.Stage stage = this.AddStage(new System.Guid("9d0e4101-4cce-4536-83fa-4a5040674ad6"), Microsoft.BizTalk.PipelineOM.ExecutionMode.all);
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
            stage = this.AddStage(new System.Guid("9d0e4107-4cce-4536-83fa-4a5040674ad6"), Microsoft.BizTalk.PipelineOM.ExecutionMode.all);
            IBaseComponent comp1 = Microsoft.BizTalk.PipelineOM.PipelineManager.CreateComponent("Microsoft.BizTalk.Component.FFAsmComp,Microsoft.BizTalk.Pipeline.Components, Version=3.0.1.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35");;
            if (comp1 is IPersistPropertyBag)
            {
                string comp1XmlProperties = "<?xml version=\"1.0\" encoding=\"utf-16\"?><PropertyBag xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-inst"+
"ance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\">  <Properties>    <Property Name=\"HeaderSpecName\""+
" />    <Property Name=\"DocumentSpecName\">      <Value xsi:type=\"xsd:string\">Sp.LLT.Schemas.LLTReturn"+
"FF, Sp.LLT.Schemas, Version=1.0.0.0, Culture=neutral, PublicKeyToken=1abac7d90afc9f5b</Value>    </P"+
"roperty>    <Property Name=\"TrailerSpecName\" />    <Property Name=\"TargetCharset\">      <Value xsi:t"+
"ype=\"xsd:string\" />    </Property>    <Property Name=\"TargetCodePage\">      <Value xsi:type=\"xsd:int"+
"\">0</Value>    </Property>    <Property Name=\"PreserveBom\">      <Value xsi:type=\"xsd:boolean\">false"+
"</Value>    </Property>    <Property Name=\"HiddenProperties\">      <Value xsi:type=\"xsd:string\">Targ"+
"etCodePage</Value>    </Property>  </Properties></PropertyBag>";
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
