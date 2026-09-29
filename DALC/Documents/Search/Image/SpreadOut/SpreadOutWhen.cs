using System;
using System.Xml;
using Kesco.Lib.Win.Data.DALC.Documents.Search.Patterns;

namespace Kesco.Lib.Win.Data.DALC.Documents.Search.Image.SpreadOut
{
	/// <summary>
	/// Summary description for дата распространения изображения документа.
	/// </summary>
	[Option("Image.SpreadOutWhen", typeof(SpreadOutWhen), typeof(SpreadOut), 2)]
	public class SpreadOutWhen : DateOption
	{
		protected SpreadOutWhen(XmlElement el) : base(el)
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