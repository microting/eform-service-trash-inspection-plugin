// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System.Linq;
using System.Xml.Linq;

namespace ServiceTrashInspectionPlugin.Infrastructure.Helpers;

/// <summary>
/// Builds and parses the SOAP messages for the NAV MicrotingWS codeunit, matching the
/// generated service reference (see Connected Services/ServiceReference1).
/// </summary>
public static class NavSoap
{
    /// <summary>urn/namespace of the NAV MicrotingWS codeunit.</summary>
    public const string MicrotingWsNamespace = "urn:microsoft-dynamics-schemas/codeunit/MicrotingWS";

    /// <summary>SOAPAction for the WeighingFromMicroting2 operation.</summary>
    public const string WeighingFromMicroting2Action = MicrotingWsNamespace + ":WeighingFromMicroting2";

    /// <summary>
    /// Builds the SOAP 1.1 request body for the WeighingFromMicroting2 operation.
    /// </summary>
    public static string BuildWeighingFromMicroting2Envelope(string weighingNo, bool approved)
    {
        XNamespace soapNs = "http://schemas.xmlsoap.org/soap/envelope/";
        XNamespace svcNs = MicrotingWsNamespace;

        XDocument envelope = new XDocument(
            new XDeclaration("1.0", "utf-8", null),
            new XElement(soapNs + "Envelope",
                new XAttribute(XNamespace.Xmlns + "soap", soapNs.NamespaceName),
                new XAttribute(XNamespace.Xmlns + "ns", svcNs.NamespaceName),
                new XElement(soapNs + "Body",
                    new XElement(svcNs + "WeighingFromMicroting2",
                        new XElement(svcNs + "_WeighingNo", weighingNo),
                        new XElement(svcNs + "_Approved", approved)))));

        return envelope.Declaration + envelope.ToString(SaveOptions.DisableFormatting);
    }

    /// <summary>
    /// Extracts the &lt;return_value&gt; text from a WeighingFromMicroting2 SOAP response,
    /// or null when absent.
    /// </summary>
    public static string ParseReturnValue(string responseBody)
    {
        return XDocument.Parse(responseBody).Descendants()
            .FirstOrDefault(x => x.Name.LocalName == "return_value")?.Value;
    }
}
