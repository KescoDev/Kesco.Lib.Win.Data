using System.Text.RegularExpressions;
using System.Xml;

namespace Kesco.Lib.Win.Data.DALC.Documents.Search.Patterns
{
	public class ValueOption : MyOption
	{
		protected string mask;

		protected ValueOption(XmlElement el) : base(el)
		{
		}

		public override string GetHTML()
		{
			var res = Value.Length == 0 ? emptyValueText : GetItemText(Value);
			res = Regex.Replace(htmlPrefix, "[ ]$", ": ") +
			       htmlLinkPrefix +
			       htmlItemPrefix +
			       res +
			       htmlItemPostfix +
			       htmlLinkPostfix +
			       htmlPostfix;

			return res;
		}

		public override string GetText()
		{
			var res = string.IsNullOrEmpty(Value)
				   ? string.Empty
				   : htmlPrefix + textItemPrefix + GetItemText(Value) + textItemPostfix + htmlPostfix;

			return res;
		}

		public override string GetShortText()
		{
			var res = string.IsNullOrEmpty(Value)
				   ? string.Empty
				   : shortTextPrefix + textItemPrefix + GetItemText(Value) + textItemPostfix + shortTextPostfix;

			return res;
		}
	}
}