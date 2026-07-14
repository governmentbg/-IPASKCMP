using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

public class Localized : Attribute, IMetadataAware
{
    private readonly bool _value;
    public Localized(bool value)
    {
        _value = value;
    }

    public void OnMetadataCreated(ModelMetadata metadata)
    {
        metadata.TemplateHint = "Localized";
        metadata.AdditionalValues["localized"] = _value;
    }
}