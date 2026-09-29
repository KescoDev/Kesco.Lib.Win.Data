using System;
using System.Resources;
using System.Xml;

using Kesco.Lib.Win.Data.DALC.Documents.Search.Patterns;

namespace Kesco.Lib.Win.Data.DALC.Documents.Search.Message.FromTo
{
	/// <summary>
	/// Поиск по сотрудникам, отправившим и получившим сообщениям.
	/// </summary>
	[Option("Message.FromTo.Employees", typeof(FromTo_Employees), typeof(FromTo), 1)]
	public class FromTo_Employees : EmployeeTwoValueListOption
	{
		protected FromTo_Employees(XmlElement el) : base(el)
		{
			htmlPrefix = Resources.GetString("htmlPrefix");
			htmlPrefix2 = Resources.GetString("htmlPrefix2");
			Mode = Modes.OR;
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

		public string GetSubSQL(bool throwOnError)
		{
			try
			{
				string sqlCondition = GetSQLCondition("TV.КодСотрудникаОтправителя=@VAL");
				string sqlConditionFor2 = GetSQLConditionFor2("TV.КодСотрудникаПолучателя=@VAL");

				if (sqlCondition.Length > 0 && sqlConditionFor2.Length > 0)
				{
					return 
						$"{sqlConditionFor2}{Environment.NewLine}" +
						$"AND{Environment.NewLine}" +
						$"{sqlConditionFor2}";
				}
				else
				{
					return $"{sqlCondition}{sqlConditionFor2}";
				}
			}
			catch (Exception ex)
			{
				if (throwOnError)
					throw ex;
				return null;
			}
		}

		public override string GetSubText()
		{
			return base.GetSubText();
		}
	}
}