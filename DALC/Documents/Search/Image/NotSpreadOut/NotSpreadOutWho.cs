using System.Xml;
using Kesco.Lib.Win.Data.DALC.Documents.Search.Patterns;

namespace Kesco.Lib.Win.Data.DALC.Documents.Search.Image.NotSpreadOut
{
	/// <summary>
	/// Summary description for Субъект не распространения изображения документа.
	/// </summary>
	[Option("Image.NotSpreadOutWho", typeof(NotSpreadOutWho), typeof(NotSpreadOut), 1)]
	public class NotSpreadOutWho : EmployeeListOption
	{
		protected NotSpreadOutWho(XmlElement el) : base(el)
		{
			shortTextPrefix = Resources.GetString("shortTextPrefix");
			htmlPrefix = Resources.GetString("htmlPrefix");
			htmlPrefix2 = Resources.GetString("htmlPrefix2");
		}

		public override string GetSQL(bool throwOnError)
		{
			return null;
		}

		public override string GetText()
		{
			return string.Empty;
		}

		public override string GetSubText()
		{
			return base.GetSubText();
		}

		public override string GetShortText()
		{
			return string.Empty;
		}
	}
}