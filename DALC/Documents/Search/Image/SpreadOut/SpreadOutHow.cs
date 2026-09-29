using System;
using System.ComponentModel;
using System.Linq;
using System.Resources;
using System.Text.RegularExpressions;
using System.Xml;
using Kesco.Lib.Win.Data.DALC.Documents.Search.Patterns;

namespace Kesco.Lib.Win.Data.DALC.Documents.Search.Image.SpreadOut
{
	[Flags]
	public enum Transport : uint
	{
		None = 0,
		Emailed = 1,
		Downloaded = 2,
		Printed = 4,
		Faxed = 8,
	}

	/// <summary>
	/// Summary description for способ распространения изображения документа.
	/// </summary>
	[Option("Image.SpreadOutHow", typeof(SpreadOutHow), typeof(SpreadOut), 3)]
	public class SpreadOutHow : ValueOption
	{
		private bool emailed;
		private bool downloaded;
		private bool printed;
		private bool faxed;
		private Transport transport;

		protected SpreadOutHow(XmlElement el) : base(el)
		{
			emptyValueText = Resources.GetString("emptyValueText");

			shortTextPrefix = Resources.GetString("shortTextPrefix");
			shortTextPostfix = string.Empty;

			htmlPrefix = Resources.GetString("htmlPrefix");
			htmlPostfix = string.Empty;

			textItemPrefix = "[";
			textItemPostfix = "]";
		}

		public bool Emailed => emailed;
		public bool Downloaded => downloaded;
		public bool Printed => printed;
		public bool Faxed => faxed;

		public void SetTransportValues()
		{
			int.TryParse(Value, out int val);
			transport = (Transport)val;
			
			emailed = transport == Transport.None || transport.HasFlag(Transport.Emailed);
			downloaded = transport == Transport.None || transport.HasFlag(Transport.Downloaded);
			printed = transport == Transport.None || transport.HasFlag(Transport.Printed);
			faxed = transport == Transport.None || transport.HasFlag(Transport.Faxed);
		}

		public override string GetItemText(string key)
		{
			if (!Regex.IsMatch(key, "^\\d{0,9}$"))
			{
				return emptyValueText;
			}

			int.TryParse(key, out int val);

			if (val == 0 || val == 15)
			{
				return emptyValueText;
			}

			var transport = (Transport)val;
			var resources = new ComponentResourceManager(typeof(SpreadOutHow));

			var emailed = transport.HasFlag(Transport.Emailed) ? resources.GetString($"{Transport.Emailed}") : string.Empty;
			var downloaded = transport.HasFlag(Transport.Downloaded) ? resources.GetString($"{Transport.Downloaded}") : string.Empty;
			var printed = transport.HasFlag(Transport.Printed) ? resources.GetString($"{Transport.Printed}") : string.Empty;
			var faxed = transport.HasFlag(Transport.Faxed) ? resources.GetString($"{Transport.Faxed}") : string.Empty;

			var transports = new string[] { emailed, downloaded, printed, faxed };
			var res = transports
				.Where(x => !string.IsNullOrEmpty(x))
				.Aggregate((acc, current) => $"{acc}, {current}");

			return res;
		}

		public override string GetHTML()
		{
			var res = string.IsNullOrEmpty(Value) ? emptyValueText : GetItemText(Value);
			res = $"{htmlPrefix} {htmlLinkPrefix}{htmlItemPrefix}{res}{htmlItemPostfix}{htmlLinkPostfix}{htmlPostfix}";
			return res;
		}

		public override string GetSQL(bool throwOnError)
		{
			return null;
		}

		public override string GetText()
		{
			return string.Empty;
		}

		public string GetSubText()
		{
			var res = string.IsNullOrEmpty(Value) ? emptyValueText : GetItemText(Value);
			res = $"{shortTextPrefix} {res}";
			return res;
		}

		public override string GetShortText()
		{
			return string.Empty;
		}
	}
}