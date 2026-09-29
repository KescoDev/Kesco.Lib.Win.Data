using System;
using System.Globalization;
using System.Resources;
using System.Xml;

namespace Kesco.Lib.Win.Data.DALC.Documents.Search.Patterns
{
	public class DateOption : MinMaxOption
	{

		protected DateOption(XmlElement el) : base(el)
		{
			var resources = new ResourceManager(typeof(DateOption));
			emptyValueText = resources.GetString("emptyValueText");
		}

		public new string GetSQLCondition2(string pattern)
		{
			return GetSQLCondition(pattern);
		}

		protected override string GetSQLCondition(string field)
		{
			DateTime min, max;
			switch (Mode)
			{
				case Modes.More:
					min = base.Min.Equals("Today") ? DateTime.Today : DateTime.ParseExact(Min, "dd.MM.yyyy", CultureInfo.InvariantCulture);
					return field + ">='" + min.ToString("yyyyMMdd") + "'";

				case Modes.Less:
					max = base.Max.Equals("Today") ? DateTime.Today : DateTime.ParseExact(Max, "dd.MM.yyyy", CultureInfo.InvariantCulture); ;
					return field + "<'" + max.AddDays(1).ToString("yyyyMMdd") + "'";

				case Modes.Equals:
					min = base.Min.Equals("Today") ? DateTime.Today : DateTime.ParseExact(Min, "dd.MM.yyyy", CultureInfo.InvariantCulture); ;
					return field + ">='" + min.ToString("yyyyMMdd") + "' AND " +
					       field + "<'" + min.AddDays(1).ToString("yyyyMMdd") + "'";

				case Modes.Interval:
					min = DateTime.ParseExact(Min, "dd.MM.yyyy", CultureInfo.InvariantCulture); ;
					max = DateTime.ParseExact(Max, "dd.MM.yyyy", CultureInfo.InvariantCulture);
					return field + ">='" + min.ToString("yyyyMMdd") + "' AND " +
					       field + "<'" + max.AddDays(1).ToString("yyyyMMdd") + "'";

				default:
					if (HasEmpty())
						return field + " IS NULL";
					else
					{
						var resources = new ResourceManager(typeof(DateOption));
						throw new Exception(resources.GetString("GetSQLCondition.Error1") + Meta.Description +
											resources.GetString("GetSQLCondition.Error2"));
					}
			}
		}

		public override string Min
		{
			get
			{
				string res = base.Min;
				if (!string.IsNullOrEmpty(res) && res.Equals("Today"))
				{
					var resources = new ResourceManager(typeof(DateOption));
					return resources.GetString("Today");
				}
				return res;
			}
		}

		public override string Max
		{
			get
			{
				string res = base.Max;
				if (!string.IsNullOrEmpty(res) && res.Equals("Today"))
				{
					var resources = new ResourceManager(typeof(DateOption));
					return resources.GetString("Today");
				}
				return res;
			}
		}

		public virtual string GetSubText()
		{
			var resources = new ResourceManager(typeof(DateOption));
			var notBefor = resources.GetString("NotBefore");
			var notAfter = resources.GetString("NotAfter");
			var between = resources.GetString("Between");
			var to = resources.GetString("To");

			switch (Mode)
			{
				case Modes.More:
					return $"{notBefor} {Min}";
				case Modes.Less:
					return $"{notAfter} {Max}";
				case Modes.Equals:
					return Min;
				case Modes.Interval:
						return $"{between} {Min} {to} {Max}";
				default:
					return emptyValueText;
			}
		}
	}
}
