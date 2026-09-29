using System.Xml;
using Kesco.Lib.Win.Data.DALC.Documents.Search.Patterns;

namespace Kesco.Lib.Win.Data.DALC.Documents.Search.Image.NotSpreadOut
{
	/// <summary>
	/// Summary description for дата не распространения изображения документа.
	/// </summary>
	[Option("Image.NotSpreadOutWhen", typeof(NotSpreadOutWhen), typeof(NotSpreadOut), 2)]
	public class NotSpreadOutWhen : DateOption
	{
		protected NotSpreadOutWhen(XmlElement el) : base(el)
		{
			shortTextPrefix = shortTextPostfix = htmlPostfix = string.Empty;
			htmlPrefix = Resources.GetString("htmlPrefix");
		}

		public override bool HasEmpty()
		{
			return true;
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