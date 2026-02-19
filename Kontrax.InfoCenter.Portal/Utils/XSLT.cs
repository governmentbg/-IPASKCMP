using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Xml;
using System.Xml.XPath;
using System.Xml.Xsl;

namespace Kontrax.InfoCenter.Portal.Utils
{
    public static class XsltTransformation
    {
        public static void Transform(string xmlFile, string xsltFile, string outputFile)
        {
            XPathDocument xmlDocument = new XPathDocument(xmlFile);
            XslCompiledTransform xslTransform = new XslCompiledTransform();
            xslTransform.Load(xsltFile);
            XmlTextWriter writer = new XmlTextWriter(outputFile, Encoding.UTF8);
            xslTransform.Transform(xmlDocument, writer);
            writer.Close();
        }

        public static string Transform(string xml, string xslt)
        {
            //read the xml content
            StringReader xmlStringReader = new StringReader(xml);
            XPathDocument xmlDocument = new XPathDocument(xmlStringReader);
            xmlStringReader.Close();

            //read the xslt content
            StringReader xsltReader = new StringReader(xslt);
            XmlReader xsltXmlReader = XmlReader.Create(xsltReader);
            XslCompiledTransform xslTransform = new XslCompiledTransform();
            xslTransform.Load(xsltXmlReader);
            xsltReader.Close();
            xsltXmlReader.Close();

            //make the transformation
            StringWriter resultWriter = new StringWriterWithEncoding(Encoding.UTF8);
            XmlWriterSettings writerSettings = new XmlWriterSettings();
            writerSettings.OmitXmlDeclaration = true;
            XmlWriter resultXmlWriter = XmlWriter.Create(resultWriter, writerSettings);
            xslTransform.Transform(xmlDocument, resultXmlWriter);

            string result = resultWriter.ToString();
            resultXmlWriter.Close();
            resultWriter.Close();

            return result;
        }
    }

    public class StringWriterWithEncoding : StringWriter
    {
        private Encoding _encoding;
        public StringWriterWithEncoding(Encoding encoding)
            : base()
        {
            _encoding = encoding;
        }
        public override Encoding Encoding
        {
            get
            {
                return _encoding;
            }
        }
    }

}