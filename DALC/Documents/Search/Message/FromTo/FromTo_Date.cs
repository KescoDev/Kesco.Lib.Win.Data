using System.Xml;
using Kesco.Lib.Win.Data.DALC.Documents.Search.Patterns;

namespace Kesco.Lib.Win.Data.DALC.Documents.Search.Message.FromTo
{
	/// <summary>
	/// Summary description for ДатаОтправкиСообщения.
	/// </summary>
	[Option("Message.FromTo.Date", typeof(FromTo_Date), typeof(FromTo), 2)]
	public class FromTo_Date : DateOption
	{
		protected FromTo_Date(XmlElement el) : base(el)
		{
			htmlPrefix = shortTextPrefix = shortTextPostfix = htmlPostfix = string.Empty;
		}

		public override string GetSQL(bool throwOnError)
		{
			return null;
		}

		public override string GetText()
		{
			return string.Empty;
		}

		public override string GetShortText()
		{
			return string.Empty;
		}

		public override string GetSubText()
		{
			return base.GetSubText();
		}
	}
}