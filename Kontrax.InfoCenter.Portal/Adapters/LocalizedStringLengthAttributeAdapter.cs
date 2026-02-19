using Resources;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Kontrax.InfoCenter.Portal.Adapters
{
    public class LocalizedStringLengthAttributeAdapter : StringLengthAttributeAdapter
    {
        public LocalizedStringLengthAttributeAdapter(
            ModelMetadata metadata,
            ControllerContext context,
            StringLengthAttribute attribute
        )
            : base(metadata, context, attribute)
        {
            if (attribute.ErrorMessage == null)
            {
                if (attribute.ErrorMessageResourceType == null)
                    attribute.ErrorMessageResourceType = typeof(General);
                if (attribute.ErrorMessageResourceName == null)
                    attribute.ErrorMessageResourceName = "StringLengthAttribute_ValidationError";
            }
        }
    }
}
